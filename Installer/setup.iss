; =============================================================================
; Kademeli Eğitim Platformu — Taşınabilir (Gömülü PostgreSQL 18) Kurulum Betiği
; Inno Setup 6 ile derlenir: ISCC.exe Installer\setup.iss
;
; Önemli Özellikler:
; - PrivilegesRequired=lowest: Yönetici izni (UAC) veya Windows servisi kurmaz.
; - Harici PostgreSQL kurucusu çalıştırmaz; Installer\Prerequisites\pgsql\*
;   ikili dosyalarını doğrudan {app}\pgsql altına paketler.
; - Veritabanı dosyaları ilk açılışta otomatik olarak %LocalAppData% altında
;   oluşturulur; şifre sihirbazı veya manuel yapılandırma gerektirmez.
; =============================================================================

#define MyAppName "Kademeli Eğitim Platformu"
#ifndef MyAppVersion
  #define MyAppVersion "1.0.0"
#endif
#define MyAppPublisher "Kademeli Eğitim Platformu Ekibi"
#define MyAppURL "https://github.com/Mehmetaydin-sudo/kademeli-egitim-platformu"
#define MyAppExeName "KademeliEgitimPlatformu.exe"

[Setup]
AppId={{8F5E3A2B-9C41-4D7E-A2B6-7E4C91D50F12}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}
VersionInfoVersion={#MyAppVersion}.0
VersionInfoCompany={#MyAppPublisher}
VersionInfoProductName={#MyAppName}
VersionInfoProductVersion={#MyAppVersion}
VersionInfoDescription={#MyAppName} Taşınabilir Kurulum Paketi
VersionInfoCopyright=Copyright (c) 2026 {#MyAppPublisher}
#ifdef SignToolName
SignTool={#SignToolName}
SignedUninstaller=yes
#endif
; Yönetici izni veya harici Windows servisi gerektirmeden kullanıcı profiline kurulum yapar.
PrivilegesRequired=lowest
DefaultDirName={autopf}\KademeliEgitimPlatformu
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
OutputDir=Output
OutputBaseFilename=KademeliEgitimPlatformu_Setup_v{#MyAppVersion}
Compression=lzma2
SolidCompression=yes
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
WizardStyle=modern
SetupIconFile=..\Assets\app.ico
UninstallDisplayIcon={app}\{#MyAppExeName}
CloseApplications=yes

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
; Uygulama dosyaları (dotnet publish -c Release -r win-x64 --self-contained true -o Installer/publish)
Source: "publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

; Taşınabilir PostgreSQL 18 çalışma zamanı (pgAdmin 4, doc, include ve StackBuilder hariç — ~825 MB tasarruf)
Source: "Prerequisites\pgsql\bin\*"; DestDir: "{app}\pgsql\bin"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "Prerequisites\pgsql\lib\*"; DestDir: "{app}\pgsql\lib"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "Prerequisites\pgsql\share\*"; DestDir: "{app}\pgsql\share"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "Prerequisites\pgsql\server_license.txt"; DestDir: "{app}\pgsql"; Flags: ignoreversion skipifsourcedoesntexist

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent
