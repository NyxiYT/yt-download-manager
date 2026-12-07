using System;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Win32;

namespace YTDM
{
    // Helps add the browser extension: browsers only allow an unpacked extension to be added by hand,
    // so this opens the right extensions page and puts the folder path on the clipboard.
    static class ExtensionHelp
    {
        public static bool Available => Directory.Exists(Paths.ExtensionDir) && File.Exists(Path.Combine(Paths.ExtensionDir, "manifest.json"));

        // The version of the extension copy next to the app. A browser that loaded it from there reloads it
        // by itself when this is newer than the version it runs (see the extension's service worker).
        static (DateTime at, string v) version;
        public static string Version
        {
            get
            {
                try
                {
                    var f = Path.Combine(Paths.ExtensionDir, "manifest.json");
                    var at = File.GetLastWriteTimeUtc(f);
                    if (at != version.at) version = (at, File.Exists(f) ? Json.ParseObj(File.ReadAllText(f)).Str("version") : null);
                    return version.v;
                }
                catch { return null; }
            }
        }

        public static void CopyPath()
        {
            try { Clipboard.SetText(Paths.ExtensionDir); }
            catch (Exception e) { Log.Warn("clipboard: " + e.Message); }
        }

        // The browsers the extension supports, in the order tried when the default browser isn't one of them.
        internal sealed class Browser
        {
            public string Exe, Proc, Page;
            public string[] Paths;
        }

        static string Pf => Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
        static string Pf86 => Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
        static string Local => Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

        internal static readonly Browser[] Supported =
        {
            new Browser { Exe = "chrome.exe", Proc = "chrome", Page = "chrome://extensions",
                Paths = new[] { Path.Combine(Pf, @"Google\Chrome\Application\chrome.exe"), Path.Combine(Pf86, @"Google\Chrome\Application\chrome.exe"), Path.Combine(Local, @"Google\Chrome\Application\chrome.exe") } },
            new Browser { Exe = "msedge.exe", Proc = "msedge", Page = "edge://extensions",
                Paths = new[] { Path.Combine(Pf86, @"Microsoft\Edge\Application\msedge.exe"), Path.Combine(Pf, @"Microsoft\Edge\Application\msedge.exe") } },
            new Browser { Exe = "brave.exe", Proc = "brave", Page = "brave://extensions",
                Paths = new[] { Path.Combine(Pf, @"BraveSoftware\Brave-Browser\Application\brave.exe"), Path.Combine(Pf86, @"BraveSoftware\Brave-Browser\Application\brave.exe"), Path.Combine(Local, @"BraveSoftware\Brave-Browser\Application\brave.exe") } },
            new Browser { Exe = "vivaldi.exe", Proc = "vivaldi", Page = "vivaldi://extensions",
                Paths = new[] { Path.Combine(Local, @"Vivaldi\Application\vivaldi.exe"), Path.Combine(Pf, @"Vivaldi\Application\vivaldi.exe") } },
            // Opera (and Opera GX) start through launcher.exe; the browser itself runs as opera.exe.
            new Browser { Exe = "launcher.exe", Proc = "opera", Page = "opera://extensions",
                Paths = new[] { Path.Combine(Local, @"Programs\Opera\launcher.exe"), Path.Combine(Local, @"Programs\Opera GX\launcher.exe"), Path.Combine(Pf, @"Opera\launcher.exe") } },
        };

        // The default browser when the extension supports it, else the first supported browser installed.
        internal static (Browser b, string exe) Pick(string defaultExe, Func<string, bool> exists)
        {
            var name = Path.GetFileName(defaultExe ?? "").ToLowerInvariant();
            if (name == "opera.exe") name = "launcher.exe";
            foreach (var b in Supported)
                if (b.Exe == name && exists(defaultExe)) return (b, defaultExe);
            foreach (var b in Supported)
                foreach (var p in b.Paths)
                    if (exists(p)) return (b, p);
            return (null, null);
        }

        // Opens the browser's extensions page in a new tab of its open window, or in the window it opens if it
        // isn't running. Browsers refuse chrome://, edge:// and the like from the command line (they open a new
        // window with an empty tab instead), so this does what a person would: focus the window, open a tab,
        // type the address. Nothing is typed unless the browser's window is the one in front.
        public static void OpenExtensionsPage()
        {
            var (b, exe) = Pick(DefaultBrowserExe(), File.Exists);
            if (b == null) { Log.Warn("open extensions page: no supported browser found"); return; }
            new System.Threading.Thread(() =>
            {
                try { OpenIn(b, exe); }
                catch (Exception e) { Log.Warn("open extensions page: " + e.Message); }
            }) { IsBackground = true, Name = "extensions page" }.Start();
        }

        static void OpenIn(Browser b, string exe)
        {
            var hwnd = BrowserWindow(b.Proc);
            var fresh = hwnd == IntPtr.Zero;
            if (fresh)
            {
                Process.Start(new ProcessStartInfo(exe) { UseShellExecute = false });
                for (var i = 0; i < 60 && hwnd == IntPtr.Zero; i++) { System.Threading.Thread.Sleep(250); hwnd = BrowserWindow(b.Proc); }
                if (hwnd == IntPtr.Zero) { Log.Warn("open extensions page: " + b.Proc + " opened no window"); return; }
                System.Threading.Thread.Sleep(1200); // the new window's address bar takes keys a moment after it shows
            }
            if (Native.IsIconic(hwnd)) Native.ShowWindow(hwnd, 9 /* SW_RESTORE */);
            Native.SetForegroundWindow(hwnd);
            System.Threading.Thread.Sleep(200);
            if (!InFront(b.Proc)) { Log.Warn("open extensions page: " + b.Proc + " did not come to the front"); return; }
            if (!fresh) { Input.Chord(0x11 /* Ctrl */, 0x54 /* T */); System.Threading.Thread.Sleep(350); }
            Input.Chord(0x11, 0x4C /* L */);
            System.Threading.Thread.Sleep(120);
            if (!InFront(b.Proc)) return;
            Input.Text(b.Page);
            Input.Chord(0x0D /* Enter */);
        }

        // The browser's visible top-level window, if it is running.
        static IntPtr BrowserWindow(string proc)
        {
            var found = IntPtr.Zero;
            foreach (var p in Process.GetProcessesByName(proc))
            {
                try { if (found == IntPtr.Zero && p.MainWindowHandle != IntPtr.Zero && Native.IsWindowVisible(p.MainWindowHandle)) found = p.MainWindowHandle; }
                catch { }
                finally { p.Dispose(); }
            }
            return found;
        }

        static bool InFront(string proc)
        {
            Native.GetWindowThreadProcessId(Native.GetForegroundWindow(), out var pid);
            try { using (var p = Process.GetProcessById((int)pid)) return string.Equals(p.ProcessName, proc, StringComparison.OrdinalIgnoreCase); }
            catch { return false; }
        }

        // Keyboard input through SendInput: key chords by virtual key, text as Unicode (any keyboard layout).
        static class Input
        {
            public static void Chord(params ushort[] vks)
            {
                var list = new System.Collections.Generic.List<Native.INPUT>();
                foreach (var vk in vks) list.Add(Native.Key(vk, 0, 0));
                for (var i = vks.Length - 1; i >= 0; i--) list.Add(Native.Key(vks[i], 0, 2 /* KEYUP */));
                Native.Send(list.ToArray());
            }

            public static void Text(string s)
            {
                var list = new System.Collections.Generic.List<Native.INPUT>();
                foreach (var c in s) { list.Add(Native.Key(0, c, 4 /* UNICODE */)); list.Add(Native.Key(0, c, 4 | 2)); }
                Native.Send(list.ToArray());
            }
        }

        static class Native
        {
            [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
            public struct KEYBDINPUT { public ushort wVk, wScan; public uint dwFlags, time; public IntPtr dwExtraInfo; }
            // INPUT's union is as large as MOUSEINPUT; the padding keeps the size SendInput checks.
            [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
            public struct INPUT { public uint type; public KEYBDINPUT ki; public long pad; }

            public static INPUT Key(ushort vk, ushort scan, uint flags) => new INPUT { type = 1, ki = new KEYBDINPUT { wVk = vk, wScan = scan, dwFlags = flags } };
            public static void Send(INPUT[] inputs) => SendInput((uint)inputs.Length, inputs, System.Runtime.InteropServices.Marshal.SizeOf(typeof(INPUT)));

            [System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true)] static extern uint SendInput(uint n, INPUT[] inputs, int size);
            [System.Runtime.InteropServices.DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
            [System.Runtime.InteropServices.DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
            [System.Runtime.InteropServices.DllImport("user32.dll")] public static extern bool IsIconic(IntPtr h);
            [System.Runtime.InteropServices.DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
            [System.Runtime.InteropServices.DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int cmd);
            [System.Runtime.InteropServices.DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
        }

        static string DefaultBrowserExe()
        {
            try
            {
                string progId;
                using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\Shell\Associations\UrlAssociations\https\UserChoice"))
                    progId = k?.GetValue("ProgId") as string;
                if (string.IsNullOrEmpty(progId)) return null;
                using (var k = Registry.ClassesRoot.OpenSubKey(progId + @"\shell\open\command"))
                {
                    var cmd = k?.GetValue("") as string ?? "";
                    var m = Regex.Match(cmd, "^\\s*\"([^\"]+)\"|^\\s*(\\S+)");
                    return m.Success ? (m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value) : null;
                }
            }
            catch { return null; }
        }
    }
}
