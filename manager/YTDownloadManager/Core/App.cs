using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YTDM
{
    // The running manager: queue, local API, tray icon and its window. Closes itself when it's no
    // longer needed (nothing downloading, no browser talking to it for a few minutes), unless it is set
    // to start with Windows.
    sealed class App : ApplicationContext
    {
        public static App Current { get; private set; }

        public static string Version => Assembly.GetExecutingAssembly().GetName().Version.ToString(3);

        public static readonly string ShowEvent = @"Local\YTDownloadManager.Show" + Paths.InstanceSuffix;
        public static readonly string SetupEvent = @"Local\YTDownloadManager.Setup" + Paths.InstanceSuffix;
        public static readonly string ExitEvent = @"Local\YTDownloadManager.Exit" + Paths.InstanceSuffix;

        public readonly JobManager Jobs = new JobManager();
        public readonly ApiServer Api = new ApiServer();
        readonly Control ui = new Control();
        readonly NotifyIcon tray = new NotifyIcon();
        ToolStripMenuItem keepItem, updateItem;
        Action balloonClick;
        readonly System.Windows.Forms.Timer idleTimer = new System.Windows.Forms.Timer { Interval = 15000 };
        readonly DateTime started = DateTime.UtcNow;
        readonly SemaphoreSlim pairLock = new SemaphoreSlim(1, 1);
        readonly List<EventWaitHandle> events = new List<EventWaitHandle>();
        HomeForm home;
        Form pairPrompt;
        DateTime lastFolderWarning = DateTime.MinValue;
        bool exiting, apiStarted;
        long restedAt; // the working set right after the last Rest, 0 while the app is in use
        (string state, DateTime at, string folder) folderCache;

        public App(bool background)
        {
            Current = this;
            ui.CreateControl();
            _ = ui.Handle;

            Files.DeleteDir(System.IO.Path.Combine(Paths.Data, "work", "tmp")); // left by tools that were stopped last time
            Components.Detect();
            Jobs.Load();
            Jobs.Changed += () => Post(UpdateTray);
            StartApi();
            BuildTray();
            WatchEvents();
            if (!background) ShowHome();
            if (!Components.Ready) PrepareComponents();

            idleTimer.Tick += (s, e) =>
            {
                CheckIdle();
                AppUpdate.Tick();
                AutoUpdate();
                if (!Jobs.Busy) PieceBuffers.Release();
                Rest();
            };
            idleTimer.Start();
            AppUpdate.Watch();
            AppUpdate.Soon(TimeSpan.FromMinutes(10), true); // on the first tick: at login the network can need a moment
            ScheduleUpdateCheck();
            AppUpdate.Changed += () => Post(UpdateChanged);
            UpdateChanged();
            SayUpdated();
        }

        // ---------- app updates ----------

        // A newer version: an item at the top of the tray menu, a line in the window, and once per version
        // a notification that updates when clicked.
        void UpdateChanged()
        {
            if (exiting) return;
            var v = AppUpdate.Available;
            updateItem.Text = v == null ? "" : S.T("UpdMenu", v);
            updateItem.Visible = v != null;
            updateItem.Enabled = !AppUpdate.Busy;
            home?.RefreshState();
            if (v != null && !AppUpdate.Busy && Settings.Current.Update.Notified != v)
            {
                Settings.Current.Update.Notified = v;
                Settings.Current.Save();
                Balloon(S.T("UpdTitle"), S.T("UpdText", v), ToolTipIcon.Info, () => InstallUpdate(true));
            }
        }

        // A newer version installs itself as soon as nothing downloads (the installer keeps the settings and the
        // queue and starts the new version in the tray). A failed attempt is tried again after an hour.
        // "autoUpdate": false in settings.json leaves it to the notification.
        long autoTried;
        void AutoUpdate()
        {
            if (exiting || !Settings.Current.AutoUpdate || AppUpdate.Available == null || AppUpdate.Busy || Jobs.Busy) return;
            if (Time.Now - autoTried < 3600L * 1000) return;
            autoTried = Time.Now;
            Log.Info("app update: installing " + AppUpdate.Available + " on its own");
            InstallUpdate(false);
        }

        public void InstallUpdate(bool open)
        {
            if (open) ShowHome();
            _ = AppUpdate.Install(open || (home != null && home.Visible));
        }

        // The first start of a new version says so once (not after a fresh install).
        void SayUpdated()
        {
            var last = Settings.Current.RanVersion;
            if (last == Version) return;
            Settings.Current.RanVersion = Version;
            Settings.Current.Save();
            if (!string.IsNullOrEmpty(last) && AppUpdate.Newer(Version, last)) Balloon(S.T("UpdDoneTitle"), S.T("UpdDoneText", Version), ToolTipIcon.Info, null);
        }

        void Balloon(string title, string text, ToolTipIcon icon, Action click)
        {
            balloonClick = click;
            tray.ShowBalloonTip(10000, title, text, icon);
        }

        // Tools the app needs but doesn't have (only when it wasn't installed with the setup program)
        // are fetched on their own. Downloads wait in the queue meanwhile.
        public bool Preparing { get; private set; }
        public bool PrepareFailed { get; private set; }
        public double PrepareProgress { get; private set; }

        public void PrepareComponents()
        {
            if (Preparing) return;
            var missing = Components.Missing();
            if (missing.Count == 0) return;
            Preparing = true;
            PrepareFailed = false;
            PrepareProgress = 0;
            home?.RefreshState();
            Task.Run(async () =>
            {
                try
                {
                    double shown = 0;
                    for (int i = 0; i < missing.Count; i++)
                    {
                        int k = i;
                        await Components.Install(missing[i], (got, total) =>
                        {
                            PrepareProgress = (k + (total > 0 ? Math.Min(1, (double)got / total) : 0)) / missing.Count;
                            if (PrepareProgress - shown < 0.01) return;
                            shown = PrepareProgress;
                            home?.RefreshState();
                        }, CancellationToken.None);
                    }
                    Log.Info("components ready");
                }
                catch (Exception e)
                {
                    Log.Error("preparing components", e);
                    PrepareFailed = true;
                }
                finally
                {
                    Preparing = false;
                    Components.Detect();
                    Post(() =>
                    {
                        home?.RefreshState();
                        Jobs.Pump();
                    });
                }
            });
        }

        public void StartApi()
        {
            if (apiStarted) return;
            apiStarted = true;
            if (!Api.Start(Settings.Current.Port))
            {
                MessageBox.Show(S.T("ApiFail"), S.T("AppName"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (Api.Port != Settings.Current.Port)
            {
                Settings.Current.Port = Api.Port;
                Settings.Current.Save();
            }
            Jobs.Pump();
        }

        public void Post(Action a)
        {
            try { if (!ui.IsDisposed) ui.BeginInvoke(a); } catch { }
        }

        Task<T> OnUi<T>(Func<T> f)
        {
            var tcs = new TaskCompletionSource<T>();
            Post(() =>
            {
                try { tcs.TrySetResult(f()); }
                catch (Exception e) { tcs.TrySetException(e); }
            });
            return tcs.Task;
        }

        // ---------- tray ----------

        void BuildTray()
        {
            tray.ContextMenuStrip = BuildMenu();
            tray.Icon = Ui.AppIcon(SystemInformation.SmallIconSize.Width);
            tray.DoubleClick += (s, e) => ShowHome();
            tray.BalloonTipClicked += (s, e) => balloonClick?.Invoke();
            UpdateTray();
            tray.Visible = true;
        }

        ContextMenuStrip BuildMenu()
        {
            var menu = Ui.Menu();
            menu.Opening += (s, e) => AppUpdate.Soon(TimeSpan.FromMinutes(1));
            updateItem = new ToolStripMenuItem("") { Visible = false, Font = Ui.BodyBold };
            updateItem.Click += (s, e) => InstallUpdate(true);
            menu.Items.Add(updateItem);
            menu.Items.Add(S.T("MnOpen"), null, (s, e) => ShowHome());
            menu.Items.Add(S.T("MnOpenFolder"), null, (s, e) => OpenFolder());
            menu.Items.Add(S.T("MnChangeFolder"), null, async (s, e) => await ChooseFolder());
            keepItem = new ToolStripMenuItem(S.T("HomeStartup")) { Checked = Settings.Current.KeepRunning };
            keepItem.Click += (s, e) => SetKeepRunning(!Settings.Current.KeepRunning);
            menu.Items.Add(keepItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(S.T("MnExit"), null, (s, e) => ExitApp(true));
            return menu;
        }

        // Another language for the app: the tray menu and the window are built again in it (the window
        // stays where it was).
        public void SetLanguage(string code)
        {
            Settings.Current.Lang = code;
            Settings.Current.Save();
            Log.Info("language: " + (code ?? "automatic"));
            Post(() =>
            {
                var old = tray.ContextMenuStrip;
                tray.ContextMenuStrip = BuildMenu();
                old?.Dispose();
                UpdateChanged();
                UpdateTray();
                if (home == null || home.IsDisposed) return;
                var was = home;
                var at = was.Location;
                home = null;
                ShowHome(false, at);
                was.Close();
            });
        }

        void UpdateTray()
        {
            if (exiting) return;
            var n = Jobs.ActiveCount;
            var text = n > 0 ? S.T("TrayActive", n) : S.T("AppName");
            tray.Text = text.Length > 63 ? text.Substring(0, 63) : text;
            home?.RefreshState();
        }

        // Looking for new versions of the app (the window's Advanced card). Turned on, it looks at once.
        public void SetCheckUpdates(bool on)
        {
            Settings.Current.CheckUpdates = on;
            Settings.Current.Save();
            Log.Info("update check " + (on ? "on" : "off"));
            if (on) AppUpdate.Soon(TimeSpan.Zero);
        }

        // The user's own yt-dlp (path), or null for the one that comes with the app. A program that doesn't
        // answer --version with a yt-dlp version (2026.08.19) isn't taken: returns false.
        public async Task<bool> UseYtDlp(string path)
        {
            if (path != null)
            {
                var v = await Components.VersionOf(new Tool { Name = "yt-dlp", Exe = path }, CancellationToken.None);
                if (!System.Text.RegularExpressions.Regex.IsMatch(v ?? "", "^20[0-9]{2}\\.[0-9]{2}\\.[0-9]{2}"))
                {
                    Log.Warn("own yt-dlp refused, it answered " + (string.IsNullOrEmpty(v) ? "nothing" : v));
                    return false;
                }
                Log.Info("own yt-dlp " + v + ": " + path);
            }
            else Log.Info("built-in yt-dlp");
            Settings.Current.YtDlpPath = path;
            Settings.Current.Save();
            Components.Detect();
            Jobs.Pump();
            return true;
        }

        // Downloads at once: more start right away; fewer let the running ones finish.
        public void SetMaxDownloads(int n)
        {
            Settings.Current.MaxDownloads = Math.Max(1, Math.Min(4, n));
            Settings.Current.Save();
            Log.Info("downloads at once: " + Settings.Current.MaxDownloads);
            Jobs.Pump();
        }

        // MB/s for all downloads together; 0: no limit. Applies to running downloads at once.
        public void SetSpeedLimit(double mbps)
        {
            Settings.Current.SpeedLimitMBps = mbps > 0 ? mbps : 0;
            Settings.Current.Save();
            Log.Info("speed limit: " + (mbps > 0 ? mbps.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) + " MB/s" : "none"));
        }

        public void SetKeepRunning(bool on)
        {
            Settings.Current.KeepRunning = on;
            Settings.Current.Save();
            Registration.SetAutostart(Paths.Exe, on);
            if (keepItem != null) keepItem.Checked = on;
            home?.RefreshState();
        }

        // The download folder went away (drive unplugged): say so once in a while, with a way to change it.
        public void FolderProblem(string folder)
        {
            Post(() =>
            {
                if (DateTime.UtcNow - lastFolderWarning < TimeSpan.FromMinutes(10)) return;
                lastFolderWarning = DateTime.UtcNow;
                Balloon(S.T("FolderGoneTitle"), S.T("FolderGoneText", folder), ToolTipIcon.Warning, () => _ = ChooseFolder());
            });
        }

        // ---------- windows ----------

        // `force` pulls the window in front of other apps; only for requests that came from elsewhere
        // (a second start from the Start menu). Otherwise Windows' normal focus rules apply, so a window
        // never jumps in front of something the user is typing into.
        public void ShowHome() => ShowHome(false);

        public void ShowHome(bool force, System.Drawing.Point? at = null)
        {
            AppUpdate.Soon(TimeSpan.FromMinutes(1));
            if (home != null && !home.IsDisposed)
            {
                Raise(home, force);
                return;
            }
            var f = new HomeForm(this);
            f.FormClosed += (s, e) => { if (home == f) home = null; };
            if (at != null)
            {
                f.StartPosition = FormStartPosition.Manual;
                f.Location = at.Value;
            }
            home = f;
            f.Show();
            Raise(f, force);
        }

        static void Raise(Form f, bool force)
        {
            if (force) Ui.Front(f);
            else f.Activate();
        }

        public bool Paired => Settings.Current.Paired;

        // ---------- pairing ----------

        public bool PairBusy => pairLock.CurrentCount == 0;

        public static void OpenUrl(string url)
        {
            try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
            catch (Exception e) { Log.Warn("open url: " + e.Message); }
        }

        // Our own browser extension is connected without asking (see ApiServer.FromOwnExtension).
        public bool AutoPair(string client)
        {
            Log.Info("pairing " + client + ": allowed (own extension)");
            Post(() => home?.RefreshState());
            return true;
        }

        // Anything else that asks for access (the Tampermonkey script): the user decides in a small prompt.
        // program: the program that really sent the request (see LocalPeer), or null when Windows doesn't say.
        public async Task<bool> RequestPairing(string client, string program)
        {
            if (!await pairLock.WaitAsync(0)) return false;
            try
            {
                var tcs = new TaskCompletionSource<bool>();
                Post(() => ShowPairPrompt(client, program, tcs));
                var done = await Task.WhenAny(tcs.Task, Task.Delay(120000));
                bool ok = done == tcs.Task && tcs.Task.Result;
                Post(() =>
                {
                    pairPrompt?.Close();
                    pairPrompt = null;
                    home?.RefreshState();
                });
                Log.Info("pairing " + client + " (" + (program ?? "unknown program") + "): " + (ok ? "allowed" : "not allowed"));
                return ok;
            }
            finally { pairLock.Release(); }
        }

        // Shown on top without taking the keyboard: a key pressed in the browser at that moment can't answer it.
        sealed class QuietForm : Form
        {
            protected override bool ShowWithoutActivation => true;

            // On top from the start (WS_EX_TOPMOST): setting TopMost afterwards would activate it after all.
            protected override CreateParams CreateParams
            {
                get
                {
                    var p = base.CreateParams;
                    p.ExStyle |= 0x8;
                    return p;
                }
            }
        }

        void ShowPairPrompt(string client, string program, TaskCompletionSource<bool> tcs)
        {
            var f = new QuietForm
            {
                Text = S.T("PairTitle"),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                StartPosition = FormStartPosition.CenterScreen,
                ShowInTaskbar = true,
                Icon = Ui.AppIcon(),
                Font = Ui.Body,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
            };
            Ui.Theme(f);
            // Placed with a margin on every side (an auto-sized form ignores its own padding here).
            var flow = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown, AutoSize = true, WrapContents = false,
                Location = new System.Drawing.Point(Ui.S(24), Ui.S(20)), Margin = new Padding(0, 0, Ui.S(24), Ui.S(20)),
            };
            flow.Controls.Add(Ui.Para(S.T("PairAsk", client), Ui.S(380)));
            // The name above is what the request says about itself; this is the program that sent it.
            flow.Controls.Add(Ui.Para(S.T("PairProgram", LocalPeer.Describe(program) ?? S.T("PairProgramUnknown")), Ui.S(380)));
            var buttons = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, WrapContents = false, Size = new System.Drawing.Size(Ui.S(380), Ui.S(40)), Margin = new Padding(0, Ui.S(10), 0, 0) };
            var allow = Ui.Button(S.T("Allow"), (s, e) => { tcs.TrySetResult(true); f.Close(); });
            var deny = Ui.Button(S.T("Deny"), (s, e) => { tcs.TrySetResult(false); f.Close(); }, true);
            allow.Margin = new Padding(Ui.S(8), 0, 0, 0);
            deny.Margin = new Padding(0);
            buttons.Controls.Add(allow);
            buttons.Controls.Add(deny);
            flow.Controls.Add(buttons);
            f.Controls.Add(flow);
            // Enter and Esc both say no. Allow takes a click, and only after a second, so a click meant for
            // something else where the prompt pops up doesn't land on it.
            f.AcceptButton = deny;
            f.CancelButton = deny;
            allow.Enabled = false;
            var wait = new System.Windows.Forms.Timer { Interval = 1000 };
            wait.Tick += (s, e) =>
            {
                wait.Dispose();
                if (!f.IsDisposed) allow.Enabled = true;
            };
            f.FormClosed += (s, e) =>
            {
                wait.Dispose();
                tcs.TrySetResult(false);
            };
            pairPrompt = f;
            f.Show();
            wait.Start();
        }

        // ---------- folder ----------

        public string FolderState()
        {
            var folder = Settings.Current.Folder;
            if (folderCache.folder == folder && DateTime.UtcNow - folderCache.at < TimeSpan.FromSeconds(10)) return folderCache.state;
            var st = Folders.Check(folder, false);
            folderCache = (st, DateTime.UtcNow, folder);
            return st;
        }

        // Native Windows folder picker, in front of the browser. Returns null when canceled or unusable.
        public Task<string> ChooseFolder()
        {
            return OnUi(() =>
            {
                Form owner = null;
                try
                {
                    owner = home;
                    bool temp = owner == null || !owner.Visible;
                    if (temp)
                    {
                        owner = new Form { ShowInTaskbar = false, FormBorderStyle = FormBorderStyle.None, Size = new System.Drawing.Size(1, 1), StartPosition = FormStartPosition.CenterScreen, TopMost = true, Opacity = 0 };
                        owner.Show();
                    }
                    Ui.Front(owner);
                    try
                    {
                        while (true)
                        {
                            var path = FolderPicker.Pick(owner, S.T("PickFolder"), Settings.Current.Folder);
                            if (path == null) return null;
                            if (Folders.Check(path, true) == "ok")
                            {
                                Settings.Current.Folder = path;
                                Settings.Current.Save();
                                folderCache = default;
                                Log.Info("folder: " + path);
                                home?.RefreshState();
                                Jobs.Notify(); // open YouTube tabs show the new folder at once
                                return path;
                            }
                            MessageBox.Show(owner, S.T("FolderBad"), S.T("AppName"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    finally
                    {
                        if (temp) owner.Dispose();
                    }
                }
                catch (Exception e)
                {
                    Log.Error("choose folder", e);
                    return null;
                }
            });
        }

        public bool OpenFolder()
        {
            var folder = Settings.Current.Folder;
            if (Folders.Check(folder, true) != "ok") return false;
            try
            {
                Process.Start(new ProcessStartInfo("explorer.exe", Args.Quote(folder)) { UseShellExecute = true });
                return true;
            }
            catch { return false; }
        }

        public bool Reveal(string file)
        {
            try
            {
                if (file != null && File.Exists(Files.Long(file)))
                {
                    if (file.Length > Files.MaxPath) return OpenFolder(); // Explorer can't point at a file past the limit
                    Process.Start(new ProcessStartInfo("explorer.exe", "/select," + Args.Quote(file)) { UseShellExecute = true });
                    return true;
                }
                return OpenFolder();
            }
            catch { return false; }
        }

        public Dictionary<string, object> Status()
        {
            var folder = Settings.Current.Folder;
            return new Dictionary<string, object>
            {
                ["version"] = Version,
                ["folder"] = folder,
                ["folderName"] = string.IsNullOrEmpty(folder) ? "" : (Path.GetFileName(folder.TrimEnd('\\')) is string n && n.Length > 0 ? n : folder),
                ["folderState"] = FolderState(),
                ["ready"] = Components.Ready,
                ["keepRunning"] = Settings.Current.KeepRunning,
                ["active"] = Jobs.ActiveCount,
                ["sessionWanted"] = Session.Wanted,
            };
        }

        // ---------- lifetime ----------

        void WatchEvents()
        {
            void Watch(string name, Action a)
            {
                try
                {
                    var h = new EventWaitHandle(false, EventResetMode.AutoReset, name);
                    events.Add(h);
                    ThreadPool.RegisterWaitForSingleObject(h, (st, to) => Post(a), null, -1, false);
                }
                catch (Exception e) { Log.Warn("event " + name + ": " + e.Message); }
            }
            Watch(ShowEvent, () => ShowHome(true));
            Watch(SetupEvent, () => ShowHome(true));
            Watch(ExitEvent, () => ExitApp(false));
        }

        void CheckIdle()
        {
            if (exiting || Settings.Current.KeepRunning || Jobs.Busy) return;
            if (home != null || pairPrompt != null) return;
            var idle = TimeSpan.FromMinutes(3);
            if (DateTime.UtcNow - Api.LastActivity < idle || DateTime.UtcNow - started < idle) return;
            Log.Info("idle, closing");
            ExitApp(false);
        }

        // Nothing to do for a minute (no download, no window, no browser asking): the app hands its memory
        // back to Windows, and again whenever what it did since (a tray menu, a playing video's note) grew
        // it by a few MB.
        void Rest()
        {
            if (exiting || Jobs.Busy || home != null || pairPrompt != null || DateTime.UtcNow - Api.LastActivity < TimeSpan.FromMinutes(1))
            {
                restedAt = 0;
                return;
            }
            if (restedAt != 0 && Environment.WorkingSet < restedAt + (4 << 20)) return;
            Mem.Trim();
            restedAt = Environment.WorkingSet;
        }

        void ScheduleUpdateCheck()
        {
            // The yt-dlp copy we installed is refreshed about once a week, only while nothing is downloading.
            if (Components.YtDlp == null || !Components.YtDlp.Managed) return;
            if (Time.Now - Settings.Current.LastUpdateCheck < 7L * 24 * 3600 * 1000) return;
            Task.Run(async () =>
            {
                await Task.Delay(20000);
                if (!Jobs.Busy && !exiting) await Components.UpdateYtDlp(CancellationToken.None);
            });
        }

        public void ExitApp(bool ask)
        {
            if (exiting) return;
            var n = Jobs.ActiveCount;
            if (ask && n > 0 && MessageBox.Show(S.T("ExitAsk", n), S.T("AppName"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            exiting = true;
            idleTimer.Stop();
            AppUpdate.Unwatch();
            tray.Visible = false;
            try { home?.Close(); } catch { }
            Jobs.Shutdown();
            Api.Stop();
            foreach (var h in events) h.Dispose();
            Log.Info("exit");
            ExitThread();
        }

        // Last words on a crash: keep the queue on disk so it continues next time.
        public void Emergency()
        {
            try { Jobs.Save(); } catch { }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                tray.Dispose();
                idleTimer.Dispose();
                ui.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
