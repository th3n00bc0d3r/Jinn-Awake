using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace JinnAwake;

/// <summary>
/// Asks Windows to stay awake. This is the documented way, the same one video players use: no fake
/// key presses and no changed power settings. Windows drops the request if the app ends for any reason.
/// </summary>
internal sealed class PowerRequest : IDisposable
{
    private const int DisplayRequired = 0, SystemRequired = 1;
    private readonly IntPtr _handle;
    private bool _system, _display;

    public PowerRequest(string reason)
    {
        // The reason is shown by "powercfg /requests".
        var context = new ReasonContext { Version = 0, Flags = 1, Reason = reason };
        _handle = PowerCreateRequest(ref context);
        if (_handle == IntPtr.Zero || _handle == new IntPtr(-1)) throw new Win32Exception();
    }

    public void Set(bool system, bool display)
    {
        Change(SystemRequired, ref _system, system);
        Change(DisplayRequired, ref _display, display);
    }

    private void Change(int type, ref bool current, bool wanted)
    {
        // Windows counts requests, so only send real changes.
        if (current == wanted) return;
        if (!(wanted ? PowerSetRequest(_handle, type) : PowerClearRequest(_handle, type))) throw new Win32Exception();
        current = wanted;
    }

    public void Dispose() => CloseHandle(_handle);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct ReasonContext
    {
        public uint Version, Flags;
        [MarshalAs(UnmanagedType.LPWStr)] public string Reason;
        // The native type is a union whose other member is larger.
        private readonly IntPtr _unused1, _unused2;
    }

    [DllImport("kernel32.dll", SetLastError = true)] private static extern IntPtr PowerCreateRequest(ref ReasonContext context);
    [DllImport("kernel32.dll", SetLastError = true)] private static extern bool PowerSetRequest(IntPtr handle, int type);
    [DllImport("kernel32.dll", SetLastError = true)] private static extern bool PowerClearRequest(IntPtr handle, int type);
    [DllImport("kernel32.dll")] private static extern bool CloseHandle(IntPtr handle);
}
