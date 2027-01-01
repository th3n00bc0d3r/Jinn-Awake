# Jinn-Awake

Keep your Windows PC awake with one click. A tiny, open source app that sits by the clock, inspired by
Amphetamine for the Mac. Part of **Jinn Widgets**.

![The closed eye means normal sleep, the open amber eye means staying awake](docs/click.png)

- **Click the eye** to keep the PC and its screen awake. **Click it again** to go back to normal.
- Or keep awake for a set time, from 15 minutes to 8 hours. It then turns itself off.
- One 30 KB exe. Nothing else to install, no network use, no administrator rights.

## Install

1. Download `JinnAwake-Setup-x.y.z.exe` from [Releases](https://github.com/th3n00bc0d3r/Jinn-Awake/releases/latest).
2. Run it. It installs for you only, so no administrator password is needed. The files are not signed, so Windows may show "Windows protected your PC". If you trust it, choose **More info**, then **Run anyway**.

To use it without installing, get `JinnAwake.exe` from the same page instead.

Needs 64-bit Windows 11, or Windows 10 version 1903 or newer.

## Use

![The right-click menu](docs/menu.png)

| To | Do this |
|---|---|
| Stay awake, or go back to normal | Click the eye by the clock |
| See when it ends | Point at the eye |
| Stay awake for a set time | Right-click, **Keep awake for** |
| Let the screen turn off while the PC stays awake | Right-click, untick **Keep the screen on too** |
| Open it when you sign in | Right-click, **Start with Windows** |

If you cannot see the eye, look behind the **^** arrow and drag it next to the clock.

## How it works

Jinn-Awake asks Windows to stay awake with a [power request](https://learn.microsoft.com/windows/win32/api/winbase/nf-winbase-powersetrequest),
the documented way. It does not fake key presses or change your power settings, and Windows drops the
request if the app closes for any reason. To see it, run `powercfg /requests` in an administrator terminal
while the eye is open.

It always starts with the eye closed, so a restart never leaves your PC awake by accident.

## Limits

- It stops *automatic* sleep. Choosing Sleep, pressing the power button or closing a laptop lid still works as usual.
- A screen saver, or a lock set by your organisation, may still start.
- On battery, laptops with Modern Standby can still sleep once the screen is off. Keep the screen on there.

## Build

Run `build.ps1`. It needs Windows, the [.NET SDK](https://dotnet.microsoft.com/download) 8 or newer, and [Inno Setup 6](https://jrsoftware.org/isinfo.php).
It tests the app, then puts the exe and the installer in `dist`. `tools/make-icon.ps1` redraws the icon.

## License

[MIT](LICENSE). Not affiliated with Amphetamine or its developer.