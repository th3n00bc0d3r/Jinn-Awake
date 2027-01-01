using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Win32;

namespace JinnAwake;

/// <summary>The icon by the clock. A left click turns staying awake on or off, a right click opens the menu.</summary>
internal sealed class TrayApp : ApplicationContext
{
    private static readonly (string Text, int Minutes)[] Lengths =
        [("15 minutes", 15), ("30 minutes", 30), ("1 hour", 60), ("2 hours", 120), ("4 hours", 240), ("8 hours", 480)];

    private readonly Session _session = new(() => DateTime.Now);
    private readonly PowerRequest _power = new("Jinn-Awake is on");
    private readonly NotifyIcon _tray = new();
    private readonly Timer _end = new(), _promote = new() { Interval = 1000 };
    private int _promoteTries;

    public TrayApp()
    {
        Shell.AllowDarkMenu();
        var menu = new ContextMenu();
        menu.Popup += (_, _) => Fill(menu);
        _tray.ContextMenu = menu;
        _tray.MouseClick += (_, e) => { if (e.Button == MouseButtons.Left) Toggle(); };
        _end.Tick += (_, _) => { if (_session.Expired) _session.Stop(); Apply(); };
        _promote.Tick += (_, _) => { if (++_promoteTries >= 10 || Shell.ShowByClock()) _promote.Stop(); };
        SystemEvents.UserPreferenceChanged += OnLookChanged;
        SystemEvents.DisplaySettingsChanged += OnLookChanged;

        Apply();
        _tray.Visible = true;
        _promote.Start();
        if (Shell.TakeFirstRun()) ShowHint();
    }

    public void ShowHint() => _tray.ShowBalloonTip(6000, "Jinn-Awake is by the clock",
        "Click the eye to keep this PC awake. Click it again to go back to normal.", ToolTipIcon.None);

    private void Toggle()
    {
        if (_session.Awake) _session.Stop(); else _session.Start();
        Apply();
    }

    private void Start(TimeSpan? length)
    {
        _session.Start(length);
        Apply();
    }

    /// <summary>Makes Windows, the icon and the timer match the session.</summary>
    private void Apply()
    {
        try { _power.Set(_session.Awake, _session.Awake && Shell.KeepScreenOn); }
        catch (Win32Exception e)
        {
            _session.Stop();
            try { _power.Set(false, false); } catch (Win32Exception) { }
            _tray.ShowBalloonTip(6000, "Windows refused to stay awake", e.Message, ToolTipIcon.Warning);
        }

        // Look again at least once a minute: the clock can be changed, and timers stand still during sleep.
        _end.Stop();
        if (_session.Until is { } until)
        {
            _end.Interval = (int)Math.Min(60_000, Math.Max(50, (until - DateTime.Now).TotalMilliseconds + 20));
            _end.Start();
        }
        Draw();
    }

    private void Draw()
    {
        Icon? old = _tray.Icon;
        _tray.Icon = Shell.TrayIcon(_session.Awake);
        _tray.Text = "Jinn-Awake: " + _session.Describe();
        old?.Dispose();
    }

    private void OnLookChanged(object? sender, EventArgs e) => Draw();

    private void Fill(Menu menu)
    {
        foreach (MenuItem old in menu.MenuItems) old.Dispose();
        menu.MenuItems.Clear();
        menu.MenuItems.Add(new MenuItem(_session.Describe()) { Enabled = false });
        menu.MenuItems.Add("-");
        menu.MenuItems.Add(new MenuItem("Keep awake", (_, _) => Toggle()) { Checked = _session.Awake });
        var timed = new MenuItem("Keep awake for");
        foreach ((string text, int minutes) in Lengths)
            timed.MenuItems.Add(text, (_, _) => Start(TimeSpan.FromMinutes(minutes)));
        menu.MenuItems.Add(timed);
        menu.MenuItems.Add("-");
        bool screen = Shell.KeepScreenOn, startup = Shell.StartWithWindows;
        menu.MenuItems.Add(new MenuItem("Keep the screen on too", (_, _) => { Shell.KeepScreenOn = !screen; Apply(); }) { Checked = screen });
        menu.MenuItems.Add(new MenuItem("Start with Windows", (_, _) => Shell.StartWithWindows = !startup) { Checked = startup });
        menu.MenuItems.Add("-");
        menu.MenuItems.Add("Quit", (_, _) => ExitThread());
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            SystemEvents.UserPreferenceChanged -= OnLookChanged;
            SystemEvents.DisplaySettingsChanged -= OnLookChanged;
            _end.Dispose();
            _promote.Dispose();
            _tray.Dispose();
            _power.Dispose();
        }
        base.Dispose(disposing);
    }
}
