; Built by build.ps1, which passes Version.
#define App "Jinn-Awake"
#define Exe "JinnAwake.exe"
; The same name as in Program.cs.
#define Instance "JinnAwake.SingleInstance"

[Setup]
AppId={{7E2C4A96-3D18-4B7F-A5E1-90C6D2F48B3A}
AppName={#App}
AppVersion={#Version}
AppPublisher=Jinn Widgets
VersionInfoVersion={#Version}
DefaultDirName={autopf}\Jinn Widgets\Jinn-Awake
; For the current user only, so no administrator password is needed.
PrivilegesRequired=lowest
DisableProgramGroupPage=yes
DisableDirPage=auto
LicenseFile=..\LICENSE
SetupIconFile=..\src\app.ico
UninstallDisplayIcon={app}\{#Exe}
UninstallDisplayName={#App}
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
; 1903, the first with .NET Framework 4.8 included.
MinVersion=10.0.18362
Compression=lzma2
SolidCompression=yes
; The app has no ordinary window, so it is asked to quit in code below.
CloseApplications=no
OutputDir=..\dist
OutputBaseFilename=JinnAwake-Setup-{#Version}

[Tasks]
Name: startup; Description: "Start with Windows"

[Files]
Source: "..\publish\{#Exe}"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\LICENSE"; DestDir: "{app}"; DestName: "LICENSE.txt"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\{#App}"; Filename: "{app}\{#Exe}"

[Registry]
; The same entry as "Start with Windows" in the app.
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "JinnAwake"; ValueData: """{app}\{#Exe}"""; Tasks: startup

[Run]
Filename: "{app}\{#Exe}"; Description: "Open {#App}"; Flags: nowait postinstall skipifsilent

[Code]
const RunKey = 'Software\Microsoft\Windows\CurrentVersion\Run';

function OpenEvent(Access: LongWord; Inherit: BOOL; Name: String): THandle; external 'OpenEventW@kernel32.dll stdcall';
function SetEvent(Event: THandle): BOOL; external 'SetEvent@kernel32.dll stdcall';
function CloseHandle(Handle: THandle): BOOL; external 'CloseHandle@kernel32.dll stdcall';

{ Asks a running copy, from any folder, to quit, and waits up to 10 seconds. }
function AppClosed: Boolean;
var Event: THandle; I: Integer;
begin
  Event := OpenEvent(2, False, '{#Instance}.Quit'); { EVENT_MODIFY_STATE }
  if Event <> 0 then
  begin
    SetEvent(Event);
    CloseHandle(Event);
  end;
  for I := 1 to 40 do
    if CheckForMutexes('{#Instance}') then Sleep(250) else break;
  Result := not CheckForMutexes('{#Instance}');
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
begin
  if AppClosed then Result := ''
  else Result := '{#App} is still running. Right-click its icon by the clock, choose Quit, then try again.';
end;

function InitializeUninstall: Boolean;
begin
  Result := AppClosed;
  if not Result then
    SuppressibleMsgBox('{#App} is still running. Right-click its icon by the clock, choose Quit, then try again.', mbError, MB_OK, IDOK);
end;

procedure CurUninstallStepChanged(Step: TUninstallStep);
var Value: String;
begin
  { "Start with Windows" may have been turned on in the app. Leave it if it belongs to another copy. }
  if (Step = usPostUninstall) and RegQueryStringValue(HKCU, RunKey, 'JinnAwake', Value) and (Pos(Lowercase(ExpandConstant('{app}\')), Lowercase(Value)) > 0) then
    RegDeleteValue(HKCU, RunKey, 'JinnAwake');
end;
