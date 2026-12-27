; Installs Lyrics Editor and tells Windows and every installed version of Media Center about it.
; Build the solution in Release first, then compile this with Inno Setup 6.3 or later.

#define AppName "Lyrics Editor"
#define BuildDir "..\Build Files"
#define AppVersion GetVersionNumbersString(BuildDir + "\MC_Lyrics_Editor.dll")
#define PluginDll "MC_Lyrics_Editor.dll"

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

[Files]
Source: "{#BuildDir}\MC_Lyrics_Editor.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#BuildDir}\NetSpell.SpellChecker.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#BuildDir}\StarRating.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#BuildDir}\Dictionary\*.dic"; DestDir: "{app}\Dictionary"; Flags: ignoreversion

[Code]
const
  { Must match the ProgId in MainInterface.cs }
  PluginProgId = 'LyricsEditor_MCPlugin.CSLyricsEditor';
  JRiverKey = 'Software\JRiver';

function InitializeSetup(): Boolean;
begin
  Result := IsDotNetInstalled(net48, 0);
  if not Result then
    SuppressibleMsgBox('{#AppName} needs .NET Framework 4.8. Install it from Microsoft, then run this setup again.',
      mbCriticalError, MB_OK, IDOK);
end;

{ Registers or unregisters the DLL with .NET, for either 32-bit or 64-bit programs }
function RunRegAsm(Is64: Boolean; Options: String): Boolean;
var
  RegAsm: String;
  ResultCode: Integer;
begin
  if Is64 then
    RegAsm := ExpandConstant('{dotnet4064}\RegAsm.exe')
  else
    RegAsm := ExpandConstant('{dotnet4032}\RegAsm.exe');

  Result := Exec(RegAsm, '"' + ExpandConstant('{app}\{#PluginDll}') + '" ' + Options, '',
    SW_HIDE, ewWaitUntilTerminated, ResultCode) and (ResultCode = 0);
end;

{ Adds or removes the plugin for each Media Center version found, and returns how many there were }
function UpdateMediaCenters(RootKey: Integer; Install: Boolean): Integer;
var
  Names: TArrayOfString;
  Key: String;
  I: Integer;
begin
  Result := 0;
  if not RegGetSubkeyNames(RootKey, JRiverKey, Names) then
    Exit;

  for I := 0 to GetArrayLength(Names) - 1 do
    if Pos('Media Center ', Names[I]) = 1 then
    begin
      Key := JRiverKey + '\' + Names[I] + '\Plugins\Interface\{#AppName}';
      if Install then
      begin
        if RegWriteDWordValue(RootKey, Key, 'IVersion', 1) and
           RegWriteDWordValue(RootKey, Key, 'PluginMode', 1) and
           RegWriteStringValue(RootKey, Key, 'ProdID', PluginProgId) and
           RegWriteStringValue(RootKey, Key, 'Company', 'DTM Slopworks') and
           RegWriteStringValue(RootKey, Key, 'Version', '{#AppVersion}') and
           RegWriteStringValue(RootKey, Key, 'URL', '') and
           RegWriteStringValue(RootKey, Key, 'Copyright', 'DTM Slopworks') then
          Result := Result + 1;
      end
      else
        RegDeleteKeyIncludingSubkeys(RootKey, Key);
    end;
end;

procedure CurStepChanged(CurStep: TSetupStep);
var
  Registered: Boolean;
  Found: Integer;
begin
  if CurStep <> ssPostInstall then
    Exit;

  Registered := RunRegAsm(False, '/codebase /silent');
  Found := UpdateMediaCenters(HKLM32, True);
  if IsWin64 then
  begin
    Registered := RunRegAsm(True, '/codebase /silent') and Registered;
    Found := Found + UpdateMediaCenters(HKLM64, True);
  end;

  if not Registered then
    SuppressibleMsgBox('Windows could not register the plugin, so Media Center will not be able to load it.',
      mbError, MB_OK, IDOK)
  else if Found = 0 then
    SuppressibleMsgBox('No installed Media Center was found. Install Media Center, then run this setup again.',
      mbError, MB_OK, IDOK);
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
begin
  if CurUninstallStep <> usUninstall then
    Exit;

  RunRegAsm(False, '/unregister /silent');
  UpdateMediaCenters(HKLM32, False);
  if IsWin64 then
  begin
    RunRegAsm(True, '/unregister /silent');
    UpdateMediaCenters(HKLM64, False);
  end;
end;
