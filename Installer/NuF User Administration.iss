#define MyAppName "NuF User Administration"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "NuF"
#define MyAppExeName "NuF User Administration.exe"
#define PublishDir "..\publish\win-x64"

[Setup]
AppId={{8F9D7F8D-6F3B-4BB7-9A2A-5A4C7E9A6E11}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
OutputDir=..\installer-output
OutputBaseFilename=NuF-User-Administration-Setup
Compression=lzma
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64
UninstallDisplayName={#MyAppName}

[Files]
Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: recursesubdirs ignoreversion

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Start {#MyAppName}"; Flags: nowait postinstall skipifsilent

; Uncomment these entries if the application listens on TCP port 5080
; and should accept connections from other computers on private networks.
;[Run]
;Filename: "netsh.exe"; Parameters: "advfirewall firewall add rule name=\"NuF User Administration API\" dir=in action=allow protocol=TCP localport=5080 profile=private"; Flags: runhidden waituntilterminated
;
;[UninstallRun]
;Filename: "netsh.exe"; Parameters: "advfirewall firewall delete rule name=\"NuF User Administration API\""; Flags: runhidden waituntilterminated
