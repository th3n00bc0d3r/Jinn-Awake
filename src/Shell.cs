using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

namespace JinnAwake;

/// <summary>The Windows taskbar, theme and registry settings.</summary>
internal static class Shell
{
    private const string Run = @"Software\Microsoft\Windows\CurrentVersion\Run", RunName = "JinnAwake";
    private const string Settings = @"Software\Jinn Widgets\Jinn-Awake";

    public static bool StartWithWindows
    {
        get { using var key = Registry.CurrentUser.OpenSubKey(Run); return key?.GetValue(RunName) is not null; }
        set
        {
            using var key = Registry.CurrentUser.CreateSubKey(Run);
            if (value) key.SetValue(RunName, $"\"{Application.ExecutablePath}\"");
            else key.DeleteValue(RunName, throwOnMissingValue: false);
        }
    }

    public static bool KeepScreenOn
    {
        get { using var key = Registry.CurrentUser.OpenSubKey(Settings); return key?.GetValue("KeepScreenOn") is not 0; }
        set { using var key = Registry.CurrentUser.CreateSubKey(Settings); key.SetValue("KeepScreenOn", value ? 1 : 0); }
    }

    /// <summary>True only the first time it is asked.</summary>
    public static bool TakeFirstRun()
    {
        using var key = Registry.CurrentUser.CreateSubKey(Settings);
        if (key.GetValue("Welcomed") is not null) return false;
        key.SetValue("Welcomed", 1);
        return true;
    }

    private static bool LightTaskbar
    {
        get
        {
            using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            return key?.GetValue("SystemUsesLightTheme") is 1;
        }
    }

    /// <summary>The icon in the size and colour the taskbar needs right now.</summary>
    public static Icon TrayIcon(bool awake)
    {
        uint dpi = GetDpiForWindow(FindWindow("Shell_TrayWnd", null));
        using Bitmap bitmap = EyeArt.Tray((int)(16 * (dpi == 0 ? 96 : dpi) / 96), awake, LightTaskbar);
        IntPtr handle = bitmap.GetHicon();
        try { using var borrowed = Icon.FromHandle(handle); return (Icon)borrowed.Clone(); }
        finally { DestroyIcon(handle); }
    }

    /// <summary>Lets the menu be dark when Windows is. There is no documented way, so failing is fine.</summary>
    public static void AllowDarkMenu()
    {
        try { SetPreferredAppMode(1); }
        catch (Exception e) when (e is EntryPointNotFoundException or DllNotFoundException) { }
    }

    /// <summary>
    /// Windows 11 hides new icons behind the ^ arrow. This puts ours next to the clock, unless the user
    /// already chose. Returns false while Windows has not registered the icon yet.
    /// </summary>
    public static bool ShowByClock()
    {
        using var root = Registry.CurrentUser.OpenSubKey(@"Control Panel\NotifyIconSettings");
        if (root is null) return true; // not Windows 11
        foreach (string name in root.GetSubKeyNames())
        {
            using var entry = root.OpenSubKey(name, writable: true);
            if (!string.Equals(entry?.GetValue("ExecutablePath") as string, Application.ExecutablePath, StringComparison.OrdinalIgnoreCase)) continue;
            if (entry!.GetValue("IsPromoted") is null) entry.SetValue("IsPromoted", 1, RegistryValueKind.DWord);
            return true;
        }
        return false;
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern IntPtr FindWindow(string name, string? title);
    [DllImport("user32.dll")] private static extern uint GetDpiForWindow(IntPtr window);
    [DllImport("user32.dll")] private static extern bool DestroyIcon(IntPtr icon);
    [DllImport("uxtheme.dll", EntryPoint = "#135")] private static extern int SetPreferredAppMode(int mode);
}
