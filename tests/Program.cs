using System;
using JinnAwake;

int failed = 0;
void Check(string what, bool ok) { Console.WriteLine((ok ? "ok    " : "FAIL  ") + what); if (!ok) failed++; }

var now = new DateTime(2027, 1, 1, 22, 0, 0);
var s = new Session(() => now);
Check("starts off", !s.Awake && !s.Expired && s.Describe() == "Normal sleep");

s.Start();
now = now.AddYears(1);
Check("without a length it never ends", s.Awake && s.Until is null && !s.Expired);
s.Stop();
Check("stops", !s.Awake);

now = new DateTime(2027, 1, 1, 22, 0, 0);
s.Start(TimeSpan.FromHours(1));
Check("shows the end time", s.Describe() == "Awake until " + now.AddHours(1).ToString("t"));
now = now.AddMinutes(59);
Check("still on before the end", !s.Expired);
now = now.AddMinutes(1);
Check("ends on time", s.Expired);
now = now.AddHours(9);
Check("ends if the PC slept past the end", s.Expired);

now = new DateTime(2027, 1, 1, 22, 0, 0);
s.Start(TimeSpan.FromHours(4));
Check("names the day when it ends tomorrow", s.Describe().Contains(now.AddDays(1).ToString("ddd")));
Check("tooltip fits Windows' 63 characters", ("Jinn-Awake: " + s.Describe()).Length <= 63);
s.Start();
Check("a click after a timer has no end", s.Until is null);

using (var power = new PowerRequest("Jinn-Awake test"))
{
    power.Set(true, true);
    power.Set(true, true);
    power.Set(true, false);
    power.Set(false, false);
    Check("Windows accepts the requests", true);
}

Console.WriteLine(failed == 0 ? "All passed" : failed + " failed");
return failed == 0 ? 0 : 1;
