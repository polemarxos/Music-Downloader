; Inno Setup for Music Downloader.
; At the start it asks: install only for me (no administrator, in %LOCALAPPDATA%\Programs, the default)
; or for all users (administrator, in Program Files). Command line: /CURRENTUSER or /ALLUSERS.
; The app updates itself by replacing its files in this folder (it downloads the portable release file
; by its exact name, never the Setup), so in an all-users install the folder is made writable for users.
#ifndef AppVersion
  #define AppVersion "1.0.0"
#endif
#ifndef SourceDir
  #define SourceDir "..\dist\app"
#endif

[Setup]
AppId={{092E6914-52CD-5335-922A-003627604230}
AppName=Music Downloader
AppVersion={#AppVersion}
AppVerName=Music Downloader {#AppVersion}
AppPublisher=polemarxos
AppPublisherURL=https://polemarxos.github.io/app/music-downloader/
AppSupportURL=https://github.com/polemarxos/Music-Downloader/issues
DefaultDirName={autopf}\Music Downloader
DefaultGroupName=Music Downloader
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog commandline
UsePreviousPrivileges=yes
OutputDir=..\dist
OutputBaseFilename=MusicDownloader-Setup-{#AppVersion}
SetupIconFile=..\Music Downloader\icon.ico
UninstallDisplayIcon={app}\MusicDownloader.exe
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
CloseApplications=yes
RestartApplications=no

[Languages]
#if FileExists(CompilerPath + "Languages\Unofficial\Greek.isl")
Name: "greek"; MessagesFile: "compiler:Languages\Unofficial\Greek.isl"
#elif FileExists(CompilerPath + "Languages\Greek.isl")
Name: "greek"; MessagesFile: "compiler:Languages\Greek.isl"
#endif
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Dirs]
; Self-update writes here, also in an all-users install.
Name: "{app}"; Permissions: users-modify

[Files]
Source: "{#SourceDir}\MusicDownloader.exe"; DestDir: "{app}"; Flags: ignoreversion

[UninstallDelete]
; Files the app made itself (update leftovers, downloaded tools, settings, logs)
Type: files; Name: "{app}\MusicDownloader*.old*"
Type: files; Name: "{app}\*.old.exe"
Type: filesandordirs; Name: "{app}\tools"
Type: filesandordirs; Name: "{app}\settings.xml"

[Icons]
Name: "{group}\Music Downloader"; Filename: "{app}\MusicDownloader.exe"
Name: "{group}\{cm:UninstallProgram,Music Downloader}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\Music Downloader"; Filename: "{app}\MusicDownloader.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\MusicDownloader.exe"; Description: "{cm:LaunchProgram,Music Downloader}"; Flags: nowait postinstall skipifsilent shellexec
