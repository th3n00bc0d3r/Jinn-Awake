using System;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace JinnAwake;

internal static class Program
{
    private const string Instance = "JinnAwake.SingleInstance"; // the installer uses the same name

    [STAThread]
    private static void Main(string[] args)
    {
        if (args.Contains("--quit"))
        {
            if (EventWaitHandle.TryOpenExisting(Instance + ".Quit", out var running)) running.Set();
            return;
        }

        using var single = new Mutex(true, Instance, out bool first);
        using var hint = new EventWaitHandle(false, EventResetMode.AutoReset, Instance + ".Show");
        if (!first) { hint.Set(); return; }
        using var quit = new EventWaitHandle(false, EventResetMode.AutoReset, Instance + ".Quit");

        // Before TrayApp, so that events from Windows arrive on this thread.
        SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
        var ui = SynchronizationContext.Current;
        using var app = new TrayApp();
        ThreadPool.RegisterWaitForSingleObject(hint, (_, _) => ui.Post(_ => app.ShowHint(), null), null, -1, false);
        ThreadPool.RegisterWaitForSingleObject(quit, (_, _) => ui.Post(_ => app.ExitThread(), null), null, -1, true);
        Application.Run(app);
    }
}
