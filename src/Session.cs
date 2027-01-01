using System;

namespace JinnAwake;

/// <summary>Whether the PC is being kept awake, and until when.</summary>
internal sealed class Session
{
    private readonly Func<DateTime> _now;

    public Session(Func<DateTime> now) => _now = now;

    public bool Awake { get; private set; }
    /// <summary>When a timed session ends, in local time. Null means until it is turned off.</summary>
    public DateTime? Until { get; private set; }

    public void Start(TimeSpan? length = null)
    {
        Awake = true;
        Until = length is { } l ? _now() + l : null;
    }

    public void Stop()
    {
        Awake = false;
        Until = null;
    }

    /// <summary>A timed session has run out. Also true if it ran out while the PC was asleep.</summary>
    public bool Expired => Awake && Until <= _now();

    public string Describe()
    {
        if (!Awake) return "Normal sleep";
        if (Until is not { } end) return "Awake until you turn it off";
        return "Awake until " + (end.Date == _now().Date ? end.ToString("t") : end.ToString("ddd ") + end.ToString("t"));
    }
}
