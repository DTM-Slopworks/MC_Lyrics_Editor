; Installs Lyrics Editor and tells Windows and every installed version of Media Center about it.
; Build src\Plugin in Release first, then compile this with Inno Setup 6.3 or later.
; The MSI, LyricsEditor.wxs, does the same. Each of them replaces what the other installed.

#define AppName "Lyrics Editor"
#define BuildDir "..\src\Plugin\bin\Release"
#define PluginDll "LyricsEditor.dll"
#define AppVersion GetVersionNumbersString(BuildDir + "\" + PluginDll)
; What versions 2.14 and 2.15 were called
#define OldPluginDll "MC_Lyrics_Editor.dll"
#define WebView2Key "Software\Microsoft\EdgeUpdate\Clients\{F3017226-FE2A-4295-8BDF-00C3A9A7E4C5}"

[Setup]
AppId={{DA9D8A31-8DFA-4963-B487-E7444CDB8B87}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher=DTM Slopworks
DefaultDirName={autopf}\DTM Slopworks\Plugins\{#AppName}
DisableProgramGroupPage=yes
PrivilegesRequired=admin
ArchitecturesInstallIn64BitMode=x64compatible
OutputBaseFilename=LyricsEditorSetup
Compression=lzma2
SolidCompression=yes

[Messages]
; Media Center can leave a new plugin hidden, which looks like a failed install
FinishedLabel=To see [name], open Media Center and go to Options > Services > Interface Plug-ins > Manage Interface Plug-ins, then turn on "Show in MC?" for it. It will appear under Services and Plug-ins.
FinishedLabelNoIcons=To see [name], open Media Center and go to Options > Services > Interface Plug-ins > Manage Interface Plug-ins, then turn on "Show in MC?" for it. It will appear under Services and Plug-ins.

[Files]
Source: "{#BuildDir}\{#PluginDll}"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#BuildDir}\LyricsEditor.Core.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#BuildDir}\Newtonsoft.Json.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#BuildDir}\Microsoft.Web.WebView2.Core.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#BuildDir}\Microsoft.Web.WebView2.WinForms.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#BuildDir}\runtimes\win-x64\native\*.dll"; DestDir: "{app}\runtimes\win-x64\native"; Flags: ignoreversion
Source: "{#BuildDir}\runtimes\win-x86\native\*.dll"; DestDir: "{app}\runtimes\win-x86\native"; Flags: ignoreversion
Source: "{#BuildDir}\ui\*"; DestDir: "{app}\ui"; Flags: ignoreversion

[InstallDelete]
; Files that only version 2 used
Type: files; Name: "{app}\{#OldPluginDll}"
Type: files; Name: "{app}\NetSpell.SpellChecker.dll"
Type: files; Name: "{app}\StarRating.dll"
Type: files; Name: "{app}\Dictionary\en-US.dic"
Type: dirifempty; Name: "{app}\Dictionary"
; Pages from an earlier version 3
Type: files; Name: "{app}\ui\*"

[Code]
const
  { Must match the ProgId in LyricsEditorControl.cs }
  PluginProgId = 'LyricsEditor_MCPlugin.CSLyricsEditor';
  { With the dot and space. The J. River forum shows this as 'JRiver', which is not the real key. }
  JRiverKey = 'Software\J. River';
  OldProduct = 'Media Jukebox';
  UninstallKey = 'Software\Microsoft\Windows\CurrentVersion\Uninstall';

function InitializeSetup(): Boolean;
begin
  Result := IsDotNetInstalled(net48, 0);
  if not Result then
    SuppressibleMsgBox('{#AppName} needs .NET Framework 4.8. Install it from Microsoft, then run this setup again.',
      mbCriticalError, MB_OK, IDOK);
end;

{ Registers or unregisters the DLL with .NET, for either 32-bit or 64-bit programs }
function RunRegAsm(Is64: Boolean; Dll, Options: String): Boolean;
var
  RegAsm: String;
  ResultCode: Integer;
begin
  if Is64 then
    RegAsm := ExpandConstant('{dotnet4064}\RegAsm.exe')
  else
    RegAsm := ExpandConstant('{dotnet4032}\RegAsm.exe');

  Result := Exec(RegAsm, '"' + ExpandConstant('{app}\') + Dll + '" ' + Options, '',
    SW_HIDE, ewWaitUntilTerminated, ResultCode) and (ResultCode = 0);
end;

{ Windows picks the highest version it knows of a plugin, so an earlier one has to be unregistered while its file is still there }
procedure UnregisterInstalled(Dll: String);
begin
  if not FileExists(ExpandConstant('{app}\') + Dll) then
    Exit;
  RunRegAsm(False, Dll, '/unregister /silent');
  if IsWin64 then
    RunRegAsm(True, Dll, '/unregister /silent');
end;

{ Two setups can't own the same files, so this one takes the place of the MSI. Media Center's entries stay. }
function RemoveMsi(): Boolean;
var
  Product: String;
  ResultCode: Integer;
begin
  Result := True;
  { LyricsEditor.wxs writes this }
  if not IsWin64 or not RegQueryStringValue(HKLM64, 'Software\DTM Slopworks\{#AppName}', 'MsiProduct', Product) then
    Exit;
  Result := Exec(ExpandConstant('{sys}\msiexec.exe'), '/x ' + Product + ' /qn /norestart KEEPPLUGIN=1', '',
    SW_HIDE, ewWaitUntilTerminated, ResultCode);
  Log('Removing the MSI: ' + IntToStr(ResultCode));
  { 3010 is a success that needs a restart, and 1605 means that it was not installed after all }
  Result := Result and ((ResultCode = 0) or (ResultCode = 3010) or (ResultCode = 1605));
end;

function HasWebView2(): Boolean;
var
  Version: String;
begin
  { See https://learn.microsoft.com/microsoft-edge/webview2/concepts/distribution#detect-if-a-webview2-runtime-is-already-installed }
  Result :=
    (RegQueryStringValue(HKLM32, '{#WebView2Key}', 'pv', Version) or RegQueryStringValue(HKCU, '{#WebView2Key}', 'pv', Version)) and
    (Version <> '') and (Version <> '0.0.0.0');
end;

{ Windows 11 comes with WebView2, and most Windows 10 PCs have it }
procedure InstallWebView2();
var
  ResultCode: Integer;
begin
  if HasWebView2() then
    Exit;
  try
    WizardForm.PreparingLabel.Caption := 'Installing Microsoft Edge WebView2...';
    DownloadTemporaryFile('https://go.microsoft.com/fwlink/p/?LinkId=2124703', 'WebView2Setup.exe', '', nil);
    Exec(ExpandConstant('{tmp}\WebView2Setup.exe'), '/silent /install', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
  except
    Log('WebView2: ' + GetExceptionMessage);
  end;
  if not HasWebView2() then
    SuppressibleMsgBox('Microsoft Edge WebView2 could not be installed. {#AppName} will show where to download it.', mbInformation, MB_OK, IDOK);
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
begin
  if not RemoveMsi() then
  begin
    Result := 'The {#AppName} that was installed from an MSI could not be removed. Uninstall it in Windows Settings, then run this setup again.';
    Exit;
  end;
  UnregisterInstalled('{#OldPluginDll}');
  UnregisterInstalled('{#PluginDll}');
  InstallWebView2();
  Result := '';
end;

{ Adds names like 'Media Center 36' found under a registry key, ignoring endings such as ' (64-bit)' }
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

{ Product is the name of J. River's registry key, such as 'Media Center 35' or the older 'Media Jukebox' }
function AddPlugin(RootKey: Integer; Product: String): Boolean;
var
  Key: String;
begin
  Key := JRiverKey + '\' + Product + '\Plugins\Interface\{#AppName}';
  Log('Adding the plugin to ' + Key);
  Result :=
    RegWriteDWordValue(RootKey, Key, 'IVersion', 1) and
    RegWriteDWordValue(RootKey, Key, 'PluginMode', 1) and
    RegWriteStringValue(RootKey, Key, 'ProdID', PluginProgId) and
    RegWriteStringValue(RootKey, Key, 'Company', 'DTM Slopworks') and
    RegWriteStringValue(RootKey, Key, 'Version', '{#AppVersion}') and
    RegWriteStringValue(RootKey, Key, 'URL', '') and
    RegWriteStringValue(RootKey, Key, 'Copyright', 'DTM Slopworks');
end;

{ Adds the plugin to each installed Media Center, and returns how many there were, or -1 on failure }
function AddToMediaCenters(): Integer;
var
  Versions: TStringList;
  UsesOldKey: Boolean;
  I: Integer;
begin
  Versions := TStringList.Create;
  try
    FindVersions(HKLM32, JRiverKey, Versions);
    FindVersions(HKLM32, UninstallKey, Versions);
    if IsWin64 then
    begin
      FindVersions(HKLM64, JRiverKey, Versions);
      FindVersions(HKLM64, UninstallKey, Versions);
    end;

    { The first Media Centers were 32-bit and kept their plugins under 'Media Jukebox', without a version }
    UsesOldKey := RegKeyExists(HKLM32, JRiverKey + '\' + OldProduct);
    for I := 0 to Versions.Count - 1 do
      if StrToIntDef(Copy(Versions[I], Length('Media Center ') + 1, 9), 0) < 16 then
        UsesOldKey := True;

    Result := Versions.Count;
    if UsesOldKey then
    begin
      Result := Result + 1;
      if not AddPlugin(HKLM32, OldProduct) then
        Result := -1;
    end;

    { Both places, because a version can be installed as 32-bit or 64-bit }
    for I := 0 to Versions.Count - 1 do
    begin
      if not AddPlugin(HKLM32, Versions[I]) then
        Result := -1;
      if IsWin64 then
        if not AddPlugin(HKLM64, Versions[I]) then
          Result := -1;
    end;
  finally
    Versions.Free;
  end;
end;

procedure RemoveFromMediaCenters(RootKey: Integer);
var
  Versions: TStringList;
  Key: String;
  I: Integer;
begin
  Versions := TStringList.Create;
  try
    FindVersions(RootKey, JRiverKey, Versions);
    for I := 0 to Versions.Count - 1 do
    begin
      Key := JRiverKey + '\' + Versions[I];
      RegDeleteKeyIncludingSubkeys(RootKey, Key + '\Plugins\Interface\{#AppName}');
      { Tidy up keys that only this setup needed }
      RegDeleteKeyIfEmpty(RootKey, Key + '\Plugins\Interface');
      RegDeleteKeyIfEmpty(RootKey, Key + '\Plugins');
      RegDeleteKeyIfEmpty(RootKey, Key);
    end;
  finally
    Versions.Free;
  end;
end;

{ Leaves the Options key below it alone, because that holds settings saved by version 2.14 and earlier }
procedure RemoveFromOldKey();
var
  Key: String;
begin
  Key := JRiverKey + '\' + OldProduct + '\Plugins\Interface\{#AppName}';
  RegDeleteValue(HKLM32, Key, 'IVersion');
  RegDeleteValue(HKLM32, Key, 'PluginMode');
  RegDeleteValue(HKLM32, Key, 'ProdID');
  RegDeleteValue(HKLM32, Key, 'Company');
  RegDeleteValue(HKLM32, Key, 'Version');
  RegDeleteValue(HKLM32, Key, 'URL');
  RegDeleteValue(HKLM32, Key, 'Copyright');
  RegDeleteKeyIfEmpty(HKLM32, Key);
end;

procedure CurStepChanged(CurStep: TSetupStep);
var
  Registered: Boolean;
  Found: Integer;
begin
  if CurStep <> ssPostInstall then
    Exit;

  Registered := RunRegAsm(False, '{#PluginDll}', '/codebase /silent');
  if IsWin64 then
    Registered := RunRegAsm(True, '{#PluginDll}', '/codebase /silent') and Registered;
  Found := AddToMediaCenters();

  if not Registered then
    SuppressibleMsgBox('Windows could not register the plugin, so Media Center will not be able to load it.',
      mbError, MB_OK, IDOK)
  else if Found = 0 then
    SuppressibleMsgBox('No installed JRiver Media Center was found. Install Media Center, then run this setup again.',
      mbError, MB_OK, IDOK)
  else if Found < 0 then
    SuppressibleMsgBox('The plugin could not be added to Media Center''s list of plugins.',
      mbError, MB_OK, IDOK);
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
begin
  if CurUninstallStep <> usUninstall then
    Exit;

  RunRegAsm(False, '{#PluginDll}', '/unregister /silent');
  RemoveFromMediaCenters(HKLM32);
  RemoveFromOldKey();
  if IsWin64 then
  begin
    RunRegAsm(True, '{#PluginDll}', '/unregister /silent');
    RemoveFromMediaCenters(HKLM64);
  end;
end;
