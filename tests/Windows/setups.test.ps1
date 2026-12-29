# Installs, updates, swaps, repairs and uninstalls with the exe and the MSI, next to stand-in Media Centers.
# "Before" leaves the MSI installed for installed.test.js, and "After" goes on from there.
# build.yml makes the setups. This changes the registry for the whole PC, so use a test PC.
param([ValidateSet('Before', 'After')] $Part)
$ErrorActionPreference = 'Stop'
$exe = 'Installer\Output\LyricsEditorSetup.exe'
$msi = 'Installer\Output\LyricsEditorSetup.msi'
$version2 = 'version2\Installer\Output\LyricsEditorSetup.exe'
$folder = "$env:ProgramFiles\DTM Slopworks\Plugins\Lyrics Editor"
$uninstall = 'Software\Microsoft\Windows\CurrentVersion\Uninstall'
$old = 'Software\J. River\Media Jukebox\Plugins\Interface\Lyrics Editor'
$plugin = 'Plugins\Interface\Lyrics Editor'
$machine = @{}
foreach ($view in 'Registry64', 'Registry32') { $machine[$view] = [Microsoft.Win32.RegistryKey]::OpenBaseKey('LocalMachine', $view) }
New-Item setup-logs -ItemType Directory -Force | Out-Null
$log = @(Get-ChildItem setup-logs).Count

function Run($program, $arguments, $logOption) {
  $script:log++
  "$program $arguments"
  $run = Start-Process $program "$arguments $logOption`"$PWD\setup-logs\$script:log.log`"" -Wait -PassThru
  if ($run.ExitCode) { Get-Content "setup-logs\$script:log.log" -Tail 60; throw "Exit code $($run.ExitCode)" }
}
function Install($setup) {
  if ($setup -like '*.msi') { Run msiexec "/i `"$PWD\$setup`" /qn /norestart" '/l*v ' }
  else { Run $setup '/VERYSILENT /SUPPRESSMSGBOXES' '/LOG=' }
}
function Installed {
  $key = $machine.Registry64.OpenSubKey($uninstall)
  $key.GetSubKeyNames() | Where-Object { $key.OpenSubKey($_).GetValue('DisplayName') -like 'Lyrics Editor*' }
}

function Check($kind, $centers = (35, 36)) {
  $entries = @(Installed)
  if ($entries.Count -ne 1) { throw "Not one entry in the list of installed apps: $entries" }
  if (($entries[0] -like '*_is1') -ne ($kind -eq 'exe')) { throw "Not installed by the ${kind}: $entries" }
  if ((Test-Path "$folder\unins000.exe") -ne ($kind -eq 'exe')) { throw "The exe's uninstaller is wrong for the $kind" }
  foreach ($view in $machine.Keys) {
    foreach ($version in $centers) {
      $key = $machine[$view].OpenSubKey("Software\J. River\Media Center $version\$plugin")
      if (-not $key -or $key.GetValue('ProdID') -ne 'LyricsEditor_MCPlugin.CSLyricsEditor' -or $key.GetValue('Version') -notlike '3.*' -or
        $key.GetValue('IVersion') -ne 1 -or $key.GetValue('PluginMode') -ne 1 -or $key.GetValue('URL') -ne '') { throw "Not registered with Media Center $version in $view" }
    }
    $class = $machine[$view].OpenSubKey('Software\Classes\CLSID\{EF4F7E27-9226-4D41-8A05-D790315F7B30}\InprocServer32')
    if ($class.GetValue('Class') -ne 'LyricsEditor.LyricsEditorControl' -or @($class.GetSubKeyNames()).Count -ne 1 -or $class.GetSubKeyNames() -notlike '3.*') { throw "Registered wrongly in ${view}: $($class.GetSubKeyNames())" }
    foreach ($key in $class, $class.OpenSubKey($class.GetSubKeyNames()[0])) {
      if (-not (Test-Path ([Uri]$key.GetValue('CodeBase')).LocalPath)) { throw "$($key.GetValue('CodeBase')) is missing" }
      # Says so when the name doesn't match the file
      if ($key.GetValue('Assembly') -ne [Reflection.AssemblyName]::GetAssemblyName("$folder\LyricsEditor.dll").FullName) { throw "Wrong assembly: $($key.GetValue('Assembly'))" }
    }
  }
  if ($machine.Registry32.OpenSubKey($old).GetValue('ProdID') -ne 'LyricsEditor_MCPlugin.CSLyricsEditor') { throw 'Not registered with old Media Centers' }
  $wanted = Get-ChildItem src\Plugin\ui -File | ForEach-Object Name
  $files = Get-ChildItem $folder -Recurse -File | ForEach-Object Name
  if (Compare-Object $wanted (Get-ChildItem "$folder\ui" | ForEach-Object Name)) { throw "Pages are missing or left over: $files" }
  if (@($files -eq 'WebView2Loader.dll').Count -ne 2 -or $files -notcontains 'LyricsEditor.Core.dll') { throw "Files are missing: $files" }
  if ($files -match 'NetSpell|StarRating|MC_Lyrics|\.dic' -or (Test-Path "$folder\Dictionary")) { throw "Files of version 2 are left: $files" }
  "ok    installed by the $kind"
}

# A value that Media Center could keep with the plugin, which an update has to leave alone
$own = "Software\J. River\Media Center 36\$plugin"
function CheckKept {
  if ($machine.Registry64.OpenSubKey($own).GetValue('Shown') -ne 'yes') { throw "Media Center's own value is gone" }
  "ok    Media Center's own value is kept"
}

function CheckGone($centers = (35, 36)) {
  if (@(Installed).Count) { throw "Still in the list of installed apps: $(Installed)" }
  if (Test-Path $folder) { throw "Files were left behind: $(Get-ChildItem $folder -Recurse)" }
  foreach ($view in $machine.Keys) {
    foreach ($version in $centers) {
      if ($machine[$view].OpenSubKey("Software\J. River\Media Center $version\Plugins")) { throw "Media Center $version entry left in $view" }
    }
    if ($machine[$view].OpenSubKey('Software\Classes\LyricsEditor_MCPlugin.CSLyricsEditor')) { throw "COM entry left in $view" }
    if ($machine[$view].OpenSubKey('Software\Classes\CLSID\{EF4F7E27-9226-4D41-8A05-D790315F7B30}')) { throw "Class left in $view" }
  }
  if ($machine.Registry64.OpenSubKey('Software\DTM Slopworks\Lyrics Editor')) { throw "The MSI's own key was left behind" }
  if (-not $machine.Registry64.OpenSubKey('Software\J. River\Media Center 36')) { throw "Media Center's own key was removed" }
  $key = $machine.Registry32.OpenSubKey($old)
  if ($key.GetValue('ProdID')) { throw 'Old Media Center entry left behind' }
  if ($key.OpenSubKey('Options').GetValue('KEEP') -ne 'yes') { throw 'Old settings were removed' }
  'ok    uninstalling leaves nothing behind'
}

if ($Part -eq 'Before') {
  # 36 is found by its own key, and 35 only by its entry in Windows' list of installed apps
  $machine.Registry64.CreateSubKey('Software\J. River\Media Center 36').SetValue('Installed', 'yes')
  $machine.Registry64.CreateSubKey("$uninstall\Media Center 35 (64-bit)") | Out-Null
  # An old Media Center, with settings saved by Lyrics Editor 2.14
  $machine.Registry32.CreateSubKey("$old\Options").SetValue('KEEP', 'yes')

  Install $version2
  Install $exe
  Check exe
  Install $msi
  Check msi
  Run msiexec "/x `"$PWD\$msi`" /qn /norestart" '/l*v '
  CheckGone

  Install $version2
  Install $msi
  Check msi
  $machine.Registry64.OpenSubKey($own, $true).SetValue('Shown', 'yes')
  Install second.msi
  Check msi
  CheckKept
  Install $exe
  Check exe
  CheckKept
  Install $msi
  Check msi
  CheckKept
}
else {
  # A Media Center that was installed after the plugin
  $machine.Registry64.CreateSubKey('Software\J. River\Media Center 37').SetValue('Installed', 'yes')
  Remove-Item "$folder\ui\main.js"
  # What the Repair button does
  Run msiexec "/i `"$PWD\$msi`" REINSTALL=ALL REINSTALLMODE=ecmus /qn /norestart" '/l*v '
  Check msi (35, 36, 37)
  CheckKept
  Run msiexec "/x `"$PWD\$msi`" /qn /norestart" '/l*v '
  CheckGone (35, 36, 37)

  Install $exe
  Check exe (35, 36, 37)
  Run "$folder\unins000.exe" '/VERYSILENT /SUPPRESSMSGBOXES' '/LOG='
  for ($i = 0; $i -lt 50 -and (Test-Path $folder); $i++) { Start-Sleep -Milliseconds 200 }
  CheckGone (35, 36, 37)
}
