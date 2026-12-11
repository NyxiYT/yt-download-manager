using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

namespace YTDM
{
    static class Ui
    {
        // Light or dark like Windows' own apps (Settings > Personalization > Colors > app mode).
        // YTDM_THEME=light or dark overrides it.
        public static readonly bool Dark = ReadDark();

        // The colours of the website's design (DESIGN.md): Leader ground, Ink text, one Record blue accent.
        public static readonly Color Back = Dark ? Color.FromArgb(0x0F, 0x13, 0x1B) : Color.FromArgb(0xFA, 0xFA, 0xF8);
        public static readonly Color Accent = Color.FromArgb(0x2F, 0x6B, 0xF0);      // fills: the primary button, a switch that is on, progress
        public static readonly Color AccentHover = Color.FromArgb(0x24, 0x57, 0xCC);
        public static readonly Color AccentText = Color.White;                         // on Accent: 4.69:1
        public static readonly Color AccentInk = Dark ? Color.FromArgb(0x7F, 0xA6, 0xFF) : Color.FromArgb(0x25, 0x58, 0xD6); // Accent as text or a check mark
        public static readonly Color Text = Dark ? Color.FromArgb(0xE9, 0xED, 0xF5) : Color.FromArgb(0x12, 0x18, 0x26);
        public static readonly Color Text2 = Dark ? Color.FromArgb(0x9A, 0xA3, 0xB5) : Color.FromArgb(0x55, 0x60, 0x70);
        public static readonly Color Border = Dark ? Color.FromArgb(0x2B, 0x30, 0x3A) : Color.FromArgb(0xE2, 0xE4, 0xE8); // Ink at 10%
        public static readonly Color Card = Dark ? Color.FromArgb(0x16, 0x1B, 0x25) : Color.White;
        public static readonly Color Ok = Dark ? Color.FromArgb(0x4C, 0xC3, 0x8A) : Color.FromArgb(0x17, 0x8A, 0x4C); // the "Connected" dot
        public static readonly Color Bad = Dark ? Color.FromArgb(0xFF, 0x99, 0xA4) : Color.FromArgb(0xC4, 0x2B, 0x1C); // real failures only
        public static readonly Color Warn = Dark ? Color.FromArgb(0xF5, 0xB0, 0x41) : Color.FromArgb(0x9D, 0x5D, 0x00);
        // Fields and secondary buttons in dark mode, and the edge of a field.
        public static readonly Color Field = Dark ? Color.FromArgb(0x0F, 0x13, 0x1B) : Color.White;
        public static readonly Color FieldHover = Dark ? Color.FromArgb(0x23, 0x2B, 0x3A) : Color.FromArgb(0xF4, 0xF5, 0xF7);
        public static readonly Color FieldEdge = Dark ? Color.FromArgb(0x3A, 0x43, 0x56) : Color.FromArgb(0xCD, 0xD2, 0xDA);
        static readonly Color ButtonBack = Color.FromArgb(0x23, 0x2B, 0x3A);
        static readonly Color ButtonHover = Color.FromArgb(0x2C, 0x35, 0x46);

        static bool ReadDark()
        {
            var over = (Environment.GetEnvironmentVariable("YTDM_THEME") ?? "").Trim().ToLowerInvariant();
            if (over == "dark" || over == "light") return over == "dark";
            try
            {
                using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                    return k?.GetValue("AppsUseLightTheme") is int v && v == 0;
            }
            catch { return false; }
        }

        [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int attr, ref int value, int size);

        // A window in the theme: its colors, and in dark mode a dark title bar.
        public static void Theme(Form f)
        {
            f.BackColor = Back;
            f.ForeColor = Text;
            if (!Dark) return;
            f.HandleCreated += (s, e) =>
            {
                int on = 1;
                if (DwmSetWindowAttribute(f.Handle, 20, ref on, 4) != 0) DwmSetWindowAttribute(f.Handle, 19, ref on, 4); // 19: Windows 10 before 20H1
            };
        }

        public static CheckBox CheckBox(string text)
        {
            var c = new CheckBox { Text = text, AutoSize = true, ForeColor = Text, UseMnemonic = false };
            if (Dark)
            {
                c.FlatStyle = FlatStyle.Flat;
                c.FlatAppearance.BorderColor = Text2;
                c.FlatAppearance.CheckedBackColor = Back;
                c.FlatAppearance.MouseOverBackColor = ButtonHover;
            }
            return c;
        }

        public static readonly Font Body = new Font("Segoe UI", 9.75f);
        public static readonly Font BodyBold = new Font("Segoe UI Semibold", 9.75f);
        public static readonly Font Small = new Font("Segoe UI", 9f);
        public static readonly Font Title = new Font("Segoe UI Semibold", 15f);

        static float scale;
        public static float Scale
        {
            get
            {
                if (scale == 0)
                {
                    using (var g = Graphics.FromHwnd(IntPtr.Zero)) scale = g.DpiX / 96f;
                }
                return scale;
            }
        }

        public static int S(int px) => (int)Math.Round(px * Scale);

        static Icon appIcon;
        public static Icon AppIcon(int size = 0)
        {
            try
            {
                using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("app.ico"))
                {
                    if (s == null) return SystemIcons.Application;
                    return size > 0 ? new Icon(s, size, size) : (appIcon ?? (appIcon = new Icon(s)));
                }
            }
            catch { return SystemIcons.Application; }
        }

        public static Bitmap AppBitmap(int size)
        {
            using (var ic = AppIcon(size)) return ic.ToBitmap();
        }

        public static Label Para(string text, int width, Font font = null, Color? color = null)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                MaximumSize = new Size(width, 0),
                Font = font ?? Body,
                ForeColor = color ?? Text,
                Margin = new Padding(0, 0, 0, S(10)),
                UseMnemonic = false,
            };
        }

        public static Button Button(string text, EventHandler click, bool primary = false)
        {
            var b = new Button
            {
                Text = text,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(S(96), S(32)),
                Padding = new Padding(S(10), 0, S(10), 0),
                Font = Body,
                UseVisualStyleBackColor = !primary && !Dark,
                UseMnemonic = false,
                // Flat buttons are drawn by WinForms itself, and screen readers would see a plain pane.
                AccessibleRole = AccessibleRole.PushButton,
            };
            if (primary)
            {
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.BackColor = Accent;
                b.ForeColor = AccentText;
                b.FlatAppearance.MouseOverBackColor = AccentHover;
                b.FlatAppearance.MouseDownBackColor = AccentHover;
                b.EnabledChanged += (s, e) =>
                {
                    b.BackColor = b.Enabled ? Accent : Dark ? Color.FromArgb(0x23, 0x2B, 0x3A) : Color.FromArgb(0xD5, 0xD9, 0xE0);
                    b.ForeColor = b.Enabled ? AccentText : Text2;
                };
            }
            else if (Dark) // the system's buttons are always light
            {
                b.FlatStyle = FlatStyle.Flat;
                b.BackColor = ButtonBack;
                b.ForeColor = Text;
                b.FlatAppearance.BorderColor = FieldEdge;
                b.FlatAppearance.MouseOverBackColor = ButtonHover;
                b.FlatAppearance.MouseDownBackColor = ButtonBack;
            }
            if (click != null) b.Click += click;
            return b;
        }

        // A popup menu in the theme (tray menu, dropdowns).
        public static ContextMenuStrip Menu()
        {
            var m = new ContextMenuStrip { Font = Body, Renderer = new MenuRenderer(), ShowImageMargin = false, ShowCheckMargin = false, Padding = new Padding(S(2), S(4), S(2), S(4)) };
            m.HandleCreated += (s, e) => Draw.RoundWindow(m.Handle);
            m.Opening += (s, e) =>
            {
                // A check margin only when an item is checked (the dropdowns); the tray menu has none.
                m.ShowCheckMargin = false;
                foreach (ToolStripItem i in m.Items) if (i is ToolStripMenuItem t && t.Checked) m.ShowCheckMargin = true;
                foreach (ToolStripItem i in m.Items) if (!(i is ToolStripSeparator)) i.Padding = new Padding(S(4), S(5), S(10), S(5));
            };
            return m;
        }

        public static string FormatBytes(long bytes)
        {
            if (bytes <= 0) return "?";
            string[] u = { "B", "KB", "MB", "GB" };
            double v = bytes;
            int i = 0;
            while (v >= 1000 && i < u.Length - 1) { v /= 1000; i++; }
            return v.ToString(i >= 2 ? "0.#" : "0", CultureInfo.CurrentCulture) + " " + u[i];
        }

        [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
        [DllImport("user32.dll")] static extern void keybd_event(byte vk, byte scan, uint flags, UIntPtr extra);

        // Windows doesn't let a background app take the focus; a tapped Alt key lifts that lock.
        public static void Front(Form f)
        {
            try
            {
                if (f.WindowState == FormWindowState.Minimized) f.WindowState = FormWindowState.Normal;
                keybd_event(0x12, 0, 0, UIntPtr.Zero);
                keybd_event(0x12, 0, 2, UIntPtr.Zero);
                SetForegroundWindow(f.Handle);
                f.Activate();
            }
            catch { }
        }
    }

    static class Draw
    {
        public static GraphicsPath Round(RectangleF r, float radius)
        {
            var p = new GraphicsPath();
            float d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
            if (d <= 0) { p.AddRectangle(r); return p; }
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static Color Mix(Color a, Color b, double t) =>
            Color.FromArgb((int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));

        [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int attr, ref int value, int size);

        // Rounded corners for a popup (Windows 11; older Windows keeps square ones).
        public static void RoundWindow(IntPtr h)
        {
            int round = 2; // DWMWCP_ROUND
            try { DwmSetWindowAttribute(h, 33, ref round, 4); } catch { }
        }
    }

    // A section of the window: a rounded box with a title and one control per row.
    sealed class Card : TableLayoutPanel
    {
        public readonly int Inner;

        public Card(int width, string title = null)
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            ColumnCount = 1;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            MinimumSize = MaximumSize = new Size(width, 0);
            Padding = new Padding(Ui.S(16), Ui.S(10), Ui.S(16), Ui.S(10));
            Margin = new Padding(0, 0, 0, Ui.S(8));
            BackColor = Ui.Card;
            Inner = width - Padding.Horizontal;
            if (title != null)
                Controls.Add(new Label { Text = title, AutoSize = true, Font = Ui.Small, ForeColor = Ui.Text2, Margin = new Padding(0, 0, 0, Ui.S(4)), UseMnemonic = false });
        }

        // A row with text on the left and a control on the right.
        public void Line(string text, Control right, bool divider = false)
        {
            if (divider) Controls.Add(new Panel { Height = 1, Width = Inner, BackColor = Ui.Border, Margin = new Padding(0, Ui.S(6), 0, Ui.S(6)) });
            var row = new TableLayoutPanel { ColumnCount = 2, AutoSize = true, MinimumSize = new Size(Inner, 0), MaximumSize = new Size(Inner, 0), Margin = new Padding(0) };
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            row.Controls.Add(new Label { Text = text, AutoSize = true, MaximumSize = new Size(Inner - right.Width - Ui.S(12), 0), ForeColor = Ui.Text, Anchor = AnchorStyles.Left, Margin = new Padding(0), UseMnemonic = false }, 0, 0);
            right.Anchor = AnchorStyles.Right;
            right.Margin = new Padding(Ui.S(12), Ui.S(2), 0, Ui.S(2));
            row.Controls.Add(right, 1, 0);
            Controls.Add(row);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Ui.Back);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var p = Draw.Round(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), Ui.S(8)))
            using (var b = new SolidBrush(Ui.Card))
            using (var pen = new Pen(Ui.Border))
            {
                g.FillPath(b, p);
                g.DrawPath(pen, p);
            }
        }
    }

    // A status badge ("Connected"): the word in the text colour on a quiet neutral chip; only the dot carries the state.
    sealed class Pill : Control
    {
        Color color = Ui.Text2;

        public Pill()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            Font = Ui.BodyBold;
            AccessibleRole = AccessibleRole.StaticText;
        }

        public void Set(string text, Color c)
        {
            if (Text == text && color == c) return;
            Text = text;
            AccessibleName = text;
            color = c;
            var t = TextRenderer.MeasureText(text, Font, Size.Empty, TextFormatFlags.NoPadding);
            Size = new Size(t.Width + Ui.S(36), Math.Max(t.Height, Ui.S(16)) + Ui.S(10));
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            var back = Parent?.BackColor ?? Ui.Back;
            g.Clear(back);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var p = Draw.Round(new RectangleF(0, 0, Width - 1, Height - 1), Ui.S(6)))
            using (var b = new SolidBrush(Draw.Mix(back, Ui.Text, Ui.Dark ? 0.07 : 0.05)))
                g.FillPath(b, p);
            float d = Ui.S(8), x = Ui.S(12), y = (Height - d) / 2f;
            using (var dot = new SolidBrush(color)) g.FillEllipse(dot, x, y, d, d);
            var r = new Rectangle(Ui.S(26), 0, Width - Ui.S(26), Height);
            TextRenderer.DrawText(g, Text, Font, r, Ui.Text, TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        }
    }

    // An on/off switch like Windows 11's.
    sealed class Toggle : Control
    {
        bool on;
        readonly Tween slide, glow; // knob 0 = off .. 1 = on; hover 0 .. 1
        public event EventHandler CheckedChanged;

        public Toggle(string name)
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.Selectable, true);
            Size = new Size(Ui.S(40), Ui.S(20));
            TabStop = true;
            Cursor = Cursors.Hand;
            AccessibleRole = AccessibleRole.CheckButton;
            AccessibleName = name;
            slide = new Tween(this, 0, 180);
            glow = new Tween(this, 0, 120);
        }

        public bool Checked
        {
            get => on;
            set
            {
                if (on == value) return;
                on = value;
                slide.To(on ? 1 : 0);
                if (IsHandleCreated) AccessibilityNotifyClients(AccessibleEvents.StateChange, -1);
                CheckedChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        // Screen readers hear it as a check box that is checked or not, in the user's language (the state comes
        // from Windows, not from text of ours), and can switch it.
        protected override AccessibleObject CreateAccessibilityInstance() => new Accessible(this);

        sealed class Accessible : ControlAccessibleObject
        {
            readonly Toggle t;

            public Accessible(Toggle t) : base(t) { this.t = t; }

            public override AccessibleRole Role => AccessibleRole.CheckButton;

            public override AccessibleStates State
            {
                get
                {
                    var s = AccessibleStates.Focusable;
                    if (t.on) s |= AccessibleStates.Checked;
                    if (t.Focused) s |= AccessibleStates.Focused;
                    if (!t.Enabled) s |= AccessibleStates.Unavailable;
                    return s;
                }
            }

            public override void DoDefaultAction()
            {
                if (t.Enabled) t.Checked = !t.Checked;
            }
        }

        protected override void OnClick(EventArgs e) { Focus(); Checked = !Checked; base.OnClick(e); }
        protected override void OnKeyDown(KeyEventArgs e) { if (e.KeyCode == Keys.Space) { Checked = !Checked; e.Handled = true; } base.OnKeyDown(e); }
        protected override void OnMouseEnter(EventArgs e) { glow.To(1); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { glow.To(0); base.OnMouseLeave(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

        static float Lerp(float a, float b, float t) => a + (b - a) * t;

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Ui.Back);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float t = slide.Value;
            var r = new RectangleF(1, 1, Width - 3, Height - 3);
            using (var track = Draw.Round(r, r.Height / 2))
            {
                // The outline fades out while the accent fill fades in.
                if (t < 1)
                    using (var pen = new Pen(Color.FromArgb((int)(255 * (1 - t)), Ui.Text2), Math.Max(1, Ui.Scale))) g.DrawPath(pen, track);
                if (t > 0)
                    using (var b = new SolidBrush(Color.FromArgb((int)(255 * t), Draw.Mix(Ui.Accent, Ui.AccentHover, glow.Value)))) g.FillPath(b, track);
            }
            float k = Lerp(r.Height - Ui.S(10), r.Height - Ui.S(8), t);
            float cx = Lerp(r.X + Ui.S(5), r.Right - Ui.S(4) - k, t), cy = r.Y + (r.Height - k) / 2;
            using (var knob = new SolidBrush(Draw.Mix(Ui.Text2, Ui.AccentText, t))) g.FillEllipse(knob, cx, cy, k, k);
            // The focus ring: solid Record blue, like every other control's.
            if (Focused && ShowFocusCues)
                using (var p = Draw.Round(new RectangleF(0.5f, 0.5f, Width - 2, Height - 2), (Height - 2) / 2f))
                using (var pen = new Pen(Ui.Accent, Math.Max(1.5f, 1.5f * Ui.Scale))) g.DrawPath(pen, p);
        }
    }

    // A dropdown in the theme: a rounded box with the choice and a chevron, opening a themed menu.
    sealed class DropDown : Control
    {
        readonly List<KeyValuePair<string, string>> items = new List<KeyValuePair<string, string>>();
        string value;
        bool open;
        readonly Tween glow, flip, ring; // hover; list open (chevron up); accent edge (open or focused)
        public event Action<string> Picked;

        public DropDown(string name, int width)
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.Selectable | ControlStyles.ResizeRedraw, true);
            Font = Ui.Body;
            Size = new Size(width, Ui.S(32));
            TabStop = true;
            Cursor = Cursors.Hand;
            AccessibleRole = AccessibleRole.ComboBox;
            AccessibleName = name;
            glow = new Tween(this, 0, 120);
            flip = new Tween(this, 0, 180);
            ring = new Tween(this, 0, 120);
        }

        public void Add(string key, string text) => items.Add(new KeyValuePair<string, string>(key, text));

        public string Value
        {
            get => value;
            set
            {
                this.value = value;
                AccessibleDescription = Current;
                Invalidate();
            }
        }

        string Current => items.FirstOrDefault(i => i.Key == value).Value ?? "";

        // A press on the box while its list is open closes the list first (the menu does that before the press
        // reaches the box); the click that follows must then not open it again. A quick second press arrives as
        // a double-click, which the menu lets through without closing, so the box closes the list itself.
        int? closedByPress;
        bool swallowClick;
        ContextMenuStrip list;
        protected override void OnMouseDown(MouseEventArgs e)
        {
            swallowClick = closedByPress is int t && unchecked(Environment.TickCount - t) < 250;
            closedByPress = null;
            if (open && list != null) { list.Close(ToolStripDropDownCloseReason.AppClicked); swallowClick = true; }
            base.OnMouseDown(e);
        }
        protected override void OnClick(EventArgs e)
        {
            if (swallowClick) { swallowClick = false; base.OnClick(e); return; }
            Focus(); ShowMenu(); base.OnClick(e);
        }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter || e.KeyCode == Keys.Down || (e.Alt && e.KeyCode == Keys.Down)) { ShowMenu(); e.Handled = true; }
            base.OnKeyDown(e);
        }
        protected override bool IsInputKey(Keys k) => k == Keys.Down || k == Keys.Enter || base.IsInputKey(k);
        protected override void OnMouseEnter(EventArgs e) { glow.To(1); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { glow.To(0); base.OnMouseLeave(e); }
        protected override void OnGotFocus(EventArgs e) { ring.To(1); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { if (!open) ring.To(0); base.OnLostFocus(e); }

        void ShowMenu()
        {
            var menu = list = Ui.Menu();
            menu.Font = Font;
            foreach (var i in items)
            {
                var key = i.Key;
                var item = new ToolStripMenuItem(i.Value) { Checked = key == value };
                item.Click += (s, e) =>
                {
                    if (key == value) return;
                    Value = key;
                    Picked?.Invoke(key);
                };
                menu.Items.Add(item);
            }
            menu.MinimumSize = new Size(Width, 0);
            menu.Closed += (s, e) =>
            {
                if (e.CloseReason == ToolStripDropDownCloseReason.AppClicked && ClientRectangle.Contains(PointToClient(MousePosition)))
                    closedByPress = Environment.TickCount;
                open = false;
                flip.To(0);
                if (!Focused) ring.To(0);
                if (list == menu) list = null;
                BeginInvoke((Action)menu.Dispose);
            };
            open = true;
            flip.To(1);
            ring.To(1);
            // The list fades in over 120 ms.
            long start = System.Diagnostics.Stopwatch.GetTimestamp();
            if (Tween.Animate) menu.Opacity = 0;
            menu.Show(this, new Point(0, Height + Ui.S(4)));
            if (Tween.Animate)
                Tween.Run(() =>
                {
                    if (menu.IsDisposed || !menu.Visible) return false;
                    double t = Math.Min(1, (System.Diagnostics.Stopwatch.GetTimestamp() - start) * 1000.0 / System.Diagnostics.Stopwatch.Frequency / 120);
                    menu.Opacity = 1 - Math.Pow(1 - t, 3);
                    return t < 1;
                });
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Ui.Back);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float lit = Math.Max(glow.Value, flip.Value), r = ring.Value;
            var fill = Draw.Mix(Ui.Field, Ui.FieldHover, lit);
            var edge = Draw.Mix(Draw.Mix(Ui.FieldEdge, Ui.Text2, glow.Value), Ui.Accent, r);
            using (var p = Draw.Round(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), Ui.S(6)))
            using (var b = new SolidBrush(fill))
            using (var pen = new Pen(edge, 1 + (Math.Max(1, Ui.Scale) - 1) * r))
            {
                g.FillPath(b, p);
                g.DrawPath(pen, p);
            }
            int arrowZone = Ui.S(36);
            var text = new Rectangle(Ui.S(12), 0, Width - Ui.S(12) - arrowZone, Height);
            TextRenderer.DrawText(g, Current, Font, text, Ui.Text, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            // The chevron: small, in the secondary text color, well inside the right edge. It folds from pointing
            // down to pointing up while the list opens.
            float cx = Width - Ui.S(18), cy = Height / 2f, w = Ui.S(5), h = Ui.S(3), u = flip.Value;
            float side = cy + (-h / 2 + h * u), tip = cy + (h - 2 * h * u);
            using (var pen = new Pen(Draw.Mix(Ui.Text2, Ui.Text, lit), Math.Max(1.4f, 1.4f * Ui.Scale)) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                g.DrawLines(pen, new[] { new PointF(cx - w, side), new PointF(cx, tip), new PointF(cx + w, side) });
        }
    }

    // Menus (tray and dropdowns) in the window's light or dark colors, with rounded corners on Windows 11.
    sealed class MenuColors : ProfessionalColorTable
    {
        static readonly Color Pop = Ui.Dark ? Color.FromArgb(0x23, 0x2B, 0x3A) : Color.White;
        static readonly Color Hot = Ui.Dark ? Color.FromArgb(0x2C, 0x35, 0x46) : Color.FromArgb(0xEE, 0xF0, 0xF3);
        public override Color ToolStripDropDownBackground => Pop;
        public override Color ImageMarginGradientBegin => Pop;
        public override Color ImageMarginGradientMiddle => Pop;
        public override Color ImageMarginGradientEnd => Pop;
        public override Color MenuBorder => Ui.FieldEdge;
        public override Color MenuItemBorder => Hot;
        public override Color MenuItemSelected => Hot;
        public override Color MenuItemSelectedGradientBegin => Hot;
        public override Color MenuItemSelectedGradientEnd => Hot;
        public override Color SeparatorDark => Ui.Border;
        public override Color SeparatorLight => Ui.Border;
        public override Color CheckBackground => Pop;
        public override Color CheckSelectedBackground => Hot;
        public override Color CheckPressedBackground => Hot;
    }

    sealed class MenuRenderer : ToolStripProfessionalRenderer
    {
        public MenuRenderer() : base(new MenuColors()) { RoundedEdges = false; }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item.Enabled ? Ui.Text : Ui.Text2;
            base.OnRenderItemText(e);
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            e.ArrowColor = Ui.Text2;
            base.OnRenderArrow(e);
        }

        protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = e.ImageRectangle;
            float s = Math.Min(r.Width, r.Height) * 0.5f, x = r.X + (r.Width - s) / 2, y = r.Y + (r.Height - s) / 2;
            using (var pen = new Pen(Ui.AccentInk, Math.Max(1.6f, 1.6f * Ui.Scale)) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                g.DrawLines(pen, new[] { new PointF(x, y + s * 0.55f), new PointF(x + s * 0.38f, y + s * 0.9f), new PointF(x + s, y + s * 0.12f) });
        }
    }

    // Thin rounded progress bar in the accent color.
    sealed class SlimBar : Control
    {
        double value;

        public SlimBar()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            Height = Ui.S(4);
            AccessibleRole = AccessibleRole.ProgressBar;
        }

        public double Value
        {
            get => value;
            set
            {
                var v = Math.Max(0, Math.Min(1, value));
                if (Math.Abs(v - this.value) < 0.002) return;
                var before = Percent;
                this.value = v;
                Invalidate();
                if (IsHandleCreated && Percent != before) AccessibilityNotifyClients(AccessibleEvents.ValueChange, -1);
            }
        }

        int Percent => (int)Math.Round(value * 100);

        // A progress bar to screen readers, its value in percent like Windows' own ("42%").
        protected override AccessibleObject CreateAccessibilityInstance() => new Accessible(this);

        sealed class Accessible : ControlAccessibleObject
        {
            readonly SlimBar b;

            public Accessible(SlimBar b) : base(b) { this.b = b; }

            public override AccessibleRole Role => AccessibleRole.ProgressBar;

            public override string Value
            {
                get => b.Percent.ToString(System.Globalization.CultureInfo.InvariantCulture) + "%";
                set { }
            }

            public override AccessibleStates State => AccessibleStates.ReadOnly | (b.Visible ? AccessibleStates.None : AccessibleStates.Invisible);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Color.White);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float h = Height, r = h / 2;
            void Pill(Brush b, float w)
            {
                if (w < h) w = h;
                using (var p = new GraphicsPath())
                {
                    p.AddArc(0, 0, h, h, 90, 180);
                    p.AddArc(w - h, 0, h, h, 270, 180);
                    p.CloseFigure();
                    g.FillPath(b, p);
                }
            }
            using (var track = new SolidBrush(Ui.Border)) Pill(track, Width - 1);
            if (value > 0) using (var fill = new SolidBrush(Ui.Accent)) Pill(fill, (float)((Width - 1) * value));
        }
    }

    // One value easing toward a target for the controls' small transitions (a knob sliding, colors fading).
    // All of them step on one shared UI-thread timer, which stops when nothing moves. Windows' "Animation
    // effects" off (Settings > Accessibility > Visual effects) makes every change instant.
    sealed class Tween
    {
        static readonly Timer Timer = new Timer { Interval = 15 };
        static readonly List<Func<bool>> Steps = new List<Func<bool>>();

        static Tween()
        {
            Timer.Tick += (s, e) => { Steps.RemoveAll(step => !step()); if (Steps.Count == 0) Timer.Stop(); };
        }

        // Runs step on every frame until it returns false.
        public static void Run(Func<bool> step)
        {
            if (!Steps.Contains(step)) Steps.Add(step);
            Timer.Start();
        }

        public static bool Animate => SystemInformation.UIEffectsEnabled;

        readonly Control owner;
        readonly int ms;
        readonly Func<bool> step;
        float from, to;
        long start;

        public Tween(Control owner, float value, int ms)
        {
            this.owner = owner;
            this.ms = ms;
            Value = from = to = value;
            step = Step;
        }

        public float Value { get; private set; }

        // Instant while the control isn't on screen yet, so a window opens with its controls already in place.
        public void To(float target)
        {
            if (target == to) return;
            from = Value;
            to = target;
            if (!Animate || !owner.IsHandleCreated || !owner.Visible) { Value = to; owner.Invalidate(); return; }
            start = System.Diagnostics.Stopwatch.GetTimestamp();
            Run(step);
        }

        bool Step()
        {
            if (owner.IsDisposed) return false;
            double t = Math.Min(1, (System.Diagnostics.Stopwatch.GetTimestamp() - start) * 1000.0 / System.Diagnostics.Stopwatch.Frequency / ms);
            Value = (float)(from + (to - from) * (1 - Math.Pow(1 - t, 3))); // ease-out cubic
            owner.Invalidate();
            return t < 1;
        }
    }
}
