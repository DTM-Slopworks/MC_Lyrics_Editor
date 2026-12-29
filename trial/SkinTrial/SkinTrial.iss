; Installs the skin trial as a plugin of its own, next to Lyrics Editor and without touching it.
; Expects the plugin in build\x64 and build\x86.

#define AppName "Lyrics Editor Skin Trial"
#define PluginProgId "LyricsEditorSkinTrial.Panel"

[Setup]
AppId={{0E9A5C1B-6E0D-4F0B-8D0B-3C1D0A7F5E22}
AppName={#AppName}
AppVersion=0.1
AppPublisher=DTM Slopworks
DefaultDirName={autopf}\DTM Slopworks\Plugins\{#AppName}
DisableDirPage=yes
DisableProgramGroupPage=yes
PrivilegesRequired=admin
ArchitecturesInstallIn64BitMode=x64compatible
OutputBaseFilename=SkinTrialSetup
OutputDir=build
Compression=lzma2

[Messages]
FinishedLabel=Open Media Center and go to Options > Services > Interface Plug-ins > Manage Interface Plug-ins, then turn on "Show in MC?" for [name]. It will appear under Services and Plug-ins.
FinishedLabelNoIcons=Open Media Center and go to Options > Services > Interface Plug-ins > Manage Interface Plug-ins, then turn on "Show in MC?" for [name]. It will appear under Services and Plug-ins.

[Files]
Source: "build\x64\SkinTrial.dll"; DestDir: "{app}\x64"; Flags: ignoreversion regserver 64bit; Check: IsWin64
Source: "build\x86\SkinTrial.dll"; DestDir: "{app}\x86"; Flags: ignoreversion regserver 32bit

[UninstallDelete]
Type: filesandordirs; Name: "{localappdata}\{#AppName}"

[Code]
const
  { With the dot and space }
  JRiverKey = 'Software\J. River';
  UninstallKey = 'Software\Microsoft\Windows\CurrentVersion\Uninstall';

{ Adds names like 'Media Center 35' found under a registry key, ignoring endings such as ' (64-bit)' }
procedure FindVersions(RootKey: Integer; Key: String; Versions: TStringList);
var
  Names: TArrayOfString;
  Version: String;
  I, Last: Integer;
begin
  if not RegGetSubkeyNames(RootKey, Key, Names) then
    Exit;
  for I := 0 to GetArrayLength(Names) - 1 do
    if Pos('Media Center ', Names[I]) = 1 then
    begin
      Last := Length('Media Center ');
      while (Last < Length(Names[I])) and (Names[I][Last + 1] >= '0') and (Names[I][Last + 1] <= '9') do
        Last := Last + 1;
      Version := Copy(Names[I], 1, Last);
      if (Last > Length('Media Center ')) and (Versions.IndexOf(Version) < 0) then
        Versions.Add(Version);
    end;
end;

function AddPlugin(RootKey: Integer; Version: String): Boolean;
var
  Key: String;
begin
  Key := JRiverKey + '\' + Version + '\Plugins\Interface\{#AppName}';
  Result :=
    RegWriteDWordValue(RootKey, Key, 'IVersion', 1) and
    RegWriteDWordValue(RootKey, Key, 'PluginMode', 1) and
    RegWriteStringValue(RootKey, Key, 'ProdID', '{#PluginProgId}') and
    RegWriteStringValue(RootKey, Key, 'Company', 'DTM Slopworks') and
    RegWriteStringValue(RootKey, Key, 'Version', '0.1') and
    RegWriteStringValue(RootKey, Key, 'URL', '') and
    RegWriteStringValue(RootKey, Key, 'Copyright', 'DTM Slopworks');
end;

procedure CurStepChanged(CurStep: TSetupStep);
var
  Versions: TStringList;
  Added: Boolean;
  I: Integer;
begin
  if CurStep <> ssPostInstall then
    Exit;
  Versions := TStringList.Create;
  try
    FindVersions(HKLM32, JRiverKey, Versions);
    FindVersions(HKLM32, UninstallKey, Versions);
    if IsWin64 then
    begin
      FindVersions(HKLM64, JRiverKey, Versions);
      FindVersions(HKLM64, UninstallKey, Versions);
    end;
    Added := Versions.Count > 0;
    for I := 0 to Versions.Count - 1 do
    begin
      Added := AddPlugin(HKLM32, Versions[I]) and Added;
      if IsWin64 then
        Added := AddPlugin(HKLM64, Versions[I]) and Added;
    end;
  finally
    Versions.Free;
  end;
  if not Added then
    SuppressibleMsgBox('The trial could not be added to Media Center. Is Media Center installed?', mbError, MB_OK, IDOK);
end;

procedure RemovePlugin(RootKey: Integer);
var
  Names: TArrayOfString;
  Key: String;
  I: Integer;
begin
  if RegGetSubkeyNames(RootKey, JRiverKey, Names) then
    for I := 0 to GetArrayLength(Names) - 1 do
    begin
      Key := JRiverKey + '\' + Names[I];
      if RegDeleteKeyIncludingSubkeys(RootKey, Key + '\Plugins\Interface\{#AppName}') then
      begin
        { Tidy up keys that only this setup needed }
        RegDeleteKeyIfEmpty(RootKey, Key + '\Plugins\Interface');
        RegDeleteKeyIfEmpty(RootKey, Key + '\Plugins');
        RegDeleteKeyIfEmpty(RootKey, Key);
      end;
    end;
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
begin
  if CurUninstallStep <> usUninstall then
    Exit;
  RemovePlugin(HKLM32);
  if IsWin64 then
    RemovePlugin(HKLM64);
end;
