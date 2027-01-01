# Checks an installed copy of Lyrics Editor without Media Center, using a stand-in for it.
# Run in Windows PowerShell (not PowerShell 7), 64-bit or 32-bit, after running LyricsEditorSetup.exe.
# It overwrites the current user's Lyrics Editor sites and settings, so use a test PC.
$ErrorActionPreference = 'Stop'
$script:failed = 0
function Check($name, $actual, $expected) {
    if ($actual -ceq $expected) { Write-Host "ok    $name" }
    else { $script:failed++; Write-Host "FAIL  $name`n      expected: $($expected | ConvertTo-Json)`n      actual:   $($actual | ConvertTo-Json)" }
}

Add-Type -ReferencedAssemblies System.Windows.Forms -TypeDefinition @'
using System.Collections.Generic;
public class FakeFile {
    public Dictionary<string,string> Fields = new Dictionary<string,string>();
    public FakeFile(string name, string lyrics) { Artist = "Wyld Stallyns"; Album = "Demo"; Name = name; Lyrics = lyrics; Filename = @"C:\Music\" + name + ".mp3"; }
    public string Artist { get; set; } public string Album { get; set; } public string Name { get; set; } public string Lyrics { get; set; }
    public int Rating { get; set; } public int Bitrate { get { return 320; } }
    public string Filename { get; set; } public string Filetype { get { return "mp3"; } }
    public string Get(string f, bool formatted) { string v; return Fields.TryGetValue(f, out v) ? v : ""; }
    public void Set(string f, string v) { Fields[f] = v; }
    public string GetAvailableFilename() { return Filename; }
    public string GetFormattedDuration() { return "3:00"; }
    public string GetFormattedFileSize() { return "3 MB"; }
}
public class FakeFiles {
    public static Dictionary<string,FakeFile> Library = new Dictionary<string,FakeFile>();
    public List<FakeFile> List = new List<FakeFile>();
    public int Position { get; set; }
    public int GetNumberFiles() { return List.Count; }
    public FakeFile GetFile(int i) { return List[i]; }
    public void AddFile(string f) { List.Add(Library[f]); }
    public void AddFile(string f, int i) { List.Insert(i, Library[f]); }
    public void RemoveAllFiles() { List.Clear(); }
    public void Filter(string s) { }
}
public class FakePlaylist { public string Name { get { return "Party"; } } public FakeFiles Files; public FakeFiles GetFiles() { return Files; } }
public class FakePlaylists { public FakePlaylist P; public int GetNumberPlaylists() { return 1; } public FakePlaylist GetPlaylist(int i) { return P; } }
public class FakeField { public string N; public string GetName(bool d) { return N; } }
public class FakeFields {
    public List<FakeField> L = new List<FakeField> { new FakeField { N = "Artist" } };
    public int GetNumberFields() { return L.Count; } public FakeField GetField(int i) { return L[i]; }
    public FakeField CreateFieldSimple(string n, string d, int a, int b) { FakeField f = new FakeField { N = n }; L.Add(f); return f; }
}
public class FakePlayback { public int State { get; set; } public int Position { get; set; } public void Play() { State = 2; } public void Pause() { State = 1; } }
public class FakeMediaCenter {
    public FakeFiles Now = new FakeFiles(); public FakePlaylists Lists = new FakePlaylists(); public FakeFields F = new FakeFields(); public FakePlayback PB = new FakePlayback();
    public FakeMediaCenter() {
        foreach (FakeFile f in new[] { new FakeFile("One", "HELLO"), new FakeFile("Two", "") }) { FakeFiles.Library[f.Filename] = f; Now.AddFile(f.Filename); }
        Lists.P = new FakePlaylist { Files = Now };
    }
    public int Skinning = 1;
    public void EnableSkinning(int i) { Skinning = i; }
    // Colors are blue-green-red, as Media Center returns them
    // A missing color is black here, as it has been in Media Center
    public Dictionary<string,string> Skin = new Dictionary<string,string>();
    public int GetSkinInfo(string item, string attribute) {
        string color;
        if (attribute.EndsWith("Color") && Skin.TryGetValue(item + attribute.Substring(0, attribute.Length - 5), out color)) {
            if (color == "") return 0;
            int rgb = System.Convert.ToInt32(color, 16);
            return (rgb & 255) << 16 | (rgb & 0xFF00) | rgb >> 16;
        }
        return -1;
    }
    public FakeFiles CreateFiles() { return new FakeFiles(); }
    public FakeFiles GetCurPlaylist() { return Now; }
    public FakeFields GetFields() { return F; }
    public FakePlayback GetPlayback() { return PB; }
    public FakePlaylists GetPlaylists() { return Lists; }
}
'@

Write-Host "Running as $([IntPtr]::Size * 8)-bit"
$sites = "$env:APPDATA\Lyrics Editor\search.txt"
$options = 'Software\J. River\Media Jukebox\Plugins\Interface\Lyrics Editor\Options'
Remove-Item "$env:APPDATA\Lyrics Editor" -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item "HKCU:\$options" -Recurse -Force -ErrorAction SilentlyContinue

# Load it the way Media Center does: by ProgID, through COM, then call Init
$plugin = New-Object -ComObject 'LyricsEditor_MCPlugin.CSLyricsEditor'
$type = $plugin.GetType()
$private = [Reflection.BindingFlags]'Instance,NonPublic,Public'
function Call($name, [object[]]$arguments) { , $type.GetMethod($name, $private).Invoke($plugin, $arguments) }
function Get-Field($name) { , $type.GetField($name, $private).GetValue($plugin) }
function Set-Field($name, $value) { $type.GetField($name, $private).SetValue($plugin, $value) }

$mc = New-Object FakeMediaCenter
# The track list can only select a track once it is in a window, so host the plugin before Init
$form = New-Object Windows.Forms.Form
# Media Center gives the plugin's window black and gray, whatever the skin's own colors are
$form.BackColor = [Drawing.Color]::Black
$form.ForeColor = [Drawing.Color]::Gray
$form.Controls.Add($plugin)
$form.Show()
$skins = Import-Csv "$PSScriptRoot\skins.csv"
function Set-Skin($name) {
    $mc.Skin.Clear()
    ($skins | Where-Object Skin -eq $name).PSObject.Properties | Where-Object Name -ne 'Skin' | ForEach-Object { $mc.Skin[$_.Name] = $_.Value }
}
Set-Skin 'Black And Blue Too'
$plugin.Init($mc)
[Windows.Forms.Application]::DoEvents()

Check 'loads after Init' $plugin.Enabled $true
Check 'leaves Media Center skinning off' $mc.Skinning 0
Check 'lists the tracks' (Get-Field 'lstvFileList').Items.Count 2
Check 'data folder is created' (Test-Path "$env:APPDATA\Lyrics Editor") $true
Check 'spell check is available' (Get-Field 'SpellCheckingDictionary').DictionaryFolder.EndsWith('\Dictionary\') $true
$speller = Get-Field 'SpellChecker'
Check 'dictionary knows a real word' $speller.TestWord('excellent') $true
Check 'dictionary rejects a wrong word' $speller.TestWord('excellnt') $false

# Edit a track
$list = Get-Field 'lstvFileList'
$list.Items[0].Selected = $true
(Get-Field 'txtLyricsEditor').Text = 'Be excellent'
$list.Items[1].Selected = $true
[Windows.Forms.Application]::DoEvents()
Check 'lyrics are saved on changing track' ($mc.Now.List | Where-Object Lyrics -eq 'Be excellent' | Measure-Object).Count 1

# Track fields are saved without pressing Enter
$list.Items[0].Selected = $true
$edited = $mc.Now.List | Where-Object Name -eq (Get-Field 'txtName').Text
(Get-Field 'txtArtist').Text = 'Bill & Ted'
(Get-Field 'txtAlbum').Text = 'Bogus Journey'
$list.Items[1].Selected = $true
[Windows.Forms.Application]::DoEvents()
Check 'artist and album are saved on changing track' "$($edited.Artist)|$($edited.Album)" 'Bill & Ted|Bogus Journey'
(Get-Field 'txtArtist').Text = 'Not this'
$other = $mc.Now.List | Where-Object Name -eq (Get-Field 'txtName').Text
Call 'btnPrevNoSave_Click' @($null, $null) | Out-Null
[Windows.Forms.Application]::DoEvents()
Check 'moving without saving keeps the old artist' $other.Artist 'Wyld Stallyns'
(Get-Field 'txtAlbum').Text = 'Saved again'
$edited = $mc.Now.List | Where-Object Name -eq (Get-Field 'txtName').Text
$list.Items[1].Selected = $true
[Windows.Forms.Application]::DoEvents()
Check 'the next move saves again' $edited.Album 'Saved again'

# Layout and colors
function Get-Controls($parent) { foreach ($c in $parent.Controls) { $c; Get-Controls $c } }
function Test-Fit($width, $height) {
    $plugin.Size = New-Object Drawing.Size $width, $height
    [Windows.Forms.Application]::DoEvents()
    $buttons = 'btnCopyArtist', 'btnCopyName', 'btnCopyAlbum', 'btnPreview', 'btnReturn', 'btnPrevious', 'btnNext', 'btnPrevNoSave', 'btnNextNoSave', 'btnSearch', 'btnOptions'
    $wrong = foreach ($c in Get-Controls $plugin) {
        if (-not $c.Visible) { continue }
        if ($c.Name -in $buttons) {
            $text = [Windows.Forms.TextRenderer]::MeasureText($c.Text, $c.Font)
            if (-not $c.Text -or $text.Width -gt $c.Width -or $text.Height -gt $c.Height) { "$($c.Name) is cut off" }
        }
        if ($c -is [Windows.Forms.GroupBox] -or $c.Name -eq 'pnlMain') {
            $inside = @($c.Controls | Where-Object Visible)
            foreach ($one in $inside) {
                if (-not $c.ClientRectangle.Contains($one.Bounds)) { "$($one.Name) is outside $($c.Name)" }
                foreach ($two in $inside) {
                    $over = [Drawing.Rectangle]::Intersect($one.Bounds, $two.Bounds)
                    if ($one.Name -lt $two.Name -and $over.Width -gt 2 -and $over.Height -gt 2) { "$($one.Name) is over $($two.Name)" }
                }
            }
        }
        if ($c -is [Windows.Forms.ToolStrip] -and $c -isnot [Windows.Forms.StatusStrip]) {
            foreach ($i in $c.Items) { if ($i.Available -and $i -isnot [Windows.Forms.ToolStripSeparator] -and ($i.Placement -ne 'Main' -or -not $i.Image -or $i.DisplayStyle -ne 'Image')) { "$($i.Name) isn't an icon in the toolbar" } }
        }
    }
    Check "the layout fits at ${width}x$height" ($wrong -join ', ') ''
}
function Save-Window($window, $name) {
    New-Item screenshots -ItemType Directory -Force | Out-Null
    [Windows.Forms.Application]::DoEvents()
    $picture = New-Object Drawing.Bitmap $window.Width, $window.Height
    $window.DrawToBitmap($picture, (New-Object Drawing.Rectangle 0, 0, $window.Width, $window.Height))
    $picture.Save("$pwd\screenshots\window $name-$([IntPtr]::Size * 8)bit.png")
}
function Save-Picture($name) {
    New-Item screenshots -ItemType Directory -Force | Out-Null
    $picture = New-Object Drawing.Bitmap $plugin.Width, $plugin.Height
    $plugin.DrawToBitmap($picture, (New-Object Drawing.Rectangle 0, 0, $plugin.Width, $plugin.Height))
    $picture.Save("$pwd\screenshots\$name-$([IntPtr]::Size * 8)bit.png")
}
foreach ($n in 1..40) {
    $f = New-Object FakeFile "Track $n with quite a long name to see where it ends", $(if ($n % 3) { "Be excellent to each other`r`nParty on, dudes" } else { '' })
    [FakeFiles]::Library[$f.Filename] = $f
    $mc.Now.AddFile($f.Filename)
}
Set-Field '_custom1' 'Album Artist'
Set-Field '_custom2' 'Composer'
Set-Field '_useColors' $true
Set-Field '_colorLegend' $true
Set-Field '_hasLyricsColor' ([Drawing.Color]::LimeGreen)
Set-Field '_noLyricsColor' ([Drawing.Color]::OrangeRed)
Call 'btnRefresh_Click' @($null, $null) | Out-Null
Call 'ShowOptions' @() | Out-Null
$list.Items[5].Selected = $true
$hasLyrics = $list.Items[5].ForeColor.ToArgb()
(Get-Field 'txtLyricsEditor').Text = ''
Call 'btnSave_Click' @($null, $null) | Out-Null
Check 'Save updates the color in the list' ($list.Items[5].SubItems[0].ForeColor.ToArgb() -ne $hasLyrics) $true
Check 'uses the skin colors' $list.BackColor.Name 'ff22222d'
function Get-Places { ('tlsTools', 'tlsLyricEdit', 'btnPrevNoSave', 'grpFileList', 'grpNavigation', 'grpSearch', 'grpCustom', 'grpMisc', 'pnlMain', 'statusBar' | ForEach-Object { $b = (Get-Field $_).Bounds; "$_ $($b.X),$($b.Y)" + $(if ($_ -in 'pnlMain', 'statusBar') { ",$($b.Width),$($b.Height)" }) }) -join ' ' }
Test-Fit 760 570
Check 'everything is where it was in 2.14' (Get-Places) 'tlsTools 3,41 tlsLyricEdit 3,16 btnPrevNoSave 132,15 grpFileList 9,66 grpNavigation 9,461 grpSearch 556,3 grpCustom 556,264 grpMisc 556,492 pnlMain 0,0,760,548 statusBar 0,548,760,22'
Check 'the list says how many files it has' (Get-Field 'grpFileList').Text 'File List (42 files)'
Save-Picture 'dark-small'
Test-Fit 1624 950
Save-Picture 'dark-large'
# Fonts as big as 125% and 150% display scaling make them
foreach ($percent in 125, 150) {
    $plugin.Font = New-Object Drawing.Font 'Microsoft Sans Serif', (8.25 * $percent / 100)
    Call 'ScaleLayout' @() | Out-Null
    Call 'ShowOptions' @() | Out-Null
    Test-Fit (760 * $percent / 100) (570 * $percent / 100)
    Save-Picture "dark-$percent-percent-small"
    Test-Fit 2030 1188
    Save-Picture "dark-$percent-percent"
}
$plugin.Font = New-Object Drawing.Font 'Microsoft Sans Serif', 8.25
Call 'ScaleLayout' @() | Out-Null
Call 'ShowOptions' @() | Out-Null
Test-Fit 1000 570

# The plugin's other windows, opened on a dark skin and then switched to a light one
function New-Window($name, [object[]]$arguments) {
    $types = [Type[]]@($arguments | ForEach-Object { $_.GetType() })
    , $type.Assembly.GetType("MC_Lyrics_Editor.$name").GetConstructor($types).Invoke($arguments)
}
$raw = $plugin.PSObject.BaseObject
Call 'btnOptions_Click' @($null, $null) | Out-Null
$options_ = Get-Field 'optionsForm'
$site = New-Window 'NewSearchProvider' @($raw)
$word = New-Window 'AddCapWord' @($raw)
$browser = New-Window 'LyricsBrowser' @($raw, (, $plugin.SearchProviders)[0])
$site.Show(); $word.Show(); $browser.Show()
$plugin.SpellCheck("Be excellnt to each other`r`nParty on, dudes")
$spelling = $speller.SuggestionForm
Check 'spelling window opens' $spelling.Visible $true
$pages = 'ColorStatus', 'AutoCorrect', 'Tools', 'SearchProviders', 'Misc'
function Test-Windows($look, $back) {
    $wrong = foreach ($w in $options_, $site, $word, $browser, $spelling) {
        if ($w.BackColor.Name -ne $back) { $w.Name }
        foreach ($c in Get-Controls $w) {
            if ($c -is [Windows.Forms.WebBrowser]) { continue }
            if ($themeType::Contrast($c.BackColor, $w.BackColor) -gt 1.5) { "$($w.Name) $($c.Name)" }
            if ($c.Tag -ne 'color sample' -and $themeType::Contrast($c.ForeColor, $c.BackColor) -lt 4) { "$($w.Name) $($c.Name) text" }
        }
    }
    Check "windows use the $look skin" ($wrong -join ', ') ''
    foreach ($page in $pages) {
        $options_.GetType().GetMethod("btn${page}_Click", $private).Invoke($options_, @($null, $null)) | Out-Null
        Save-Window $options_ "$look options $page"
    }
    Save-Window $site "$look site"; Save-Window $word "$look word"; Save-Window $spelling "$look spelling"; Save-Window $browser "$look browser"
}
$themeType = $type.Assembly.GetType('MC_Lyrics_Editor.SkinTheme')
Test-Windows 'dark' (Get-Field 'theme').Back.Name

# Switching skins while the plugin is open
Set-Skin 'PixOS'
$end = (Get-Date).AddSeconds(5)
while ($list.BackColor.Name -ne 'ffffffff' -and (Get-Date) -lt $end) { [Windows.Forms.Application]::DoEvents(); Start-Sleep -Milliseconds 50 }
Check 'follows a skin switched while open' "$($list.BackColor.Name) $((Get-Field 'txtLyricsEditor').BackColor.Name)" 'ffffffff ffffffff'
Test-Windows 'light' (Get-Field 'theme').Back.Name
foreach ($w in $options_, $site, $word, $browser) { $w.Close() }
$spelling.Hide()

# Colors from the skins that come with Media Center 35 and some that can be added to it
$bad = foreach ($skin in $skins) {
    Set-Skin $skin.Skin
    Call 'ApplyTheme' @() | Out-Null
    $t = Get-Field 'theme'
    if ($themeType::Contrast($t.Text, $t.Surface) -lt 4.5) { "$($skin.Skin): text" }
    if ($themeType::Contrast($t.Muted, $t.Back) -lt 2.5) { "$($skin.Skin): captions" }
    if ($themeType::Contrast($t.AccentText, $t.Accent) -lt 2.9) { "$($skin.Skin): selected text" }
    if ($t.Accent.Name -in 'ffff00ff', $t.Surface.Name) { "$($skin.Skin): selected row" }
    if ($t.Surface.Name -ne "ff$($skin.ListBack)") { "$($skin.Skin): background" }
    Save-Picture "skin $($skin.Skin)"
}
Check 'every skin can be read' ($bad -join ', ') ''
$mc.Skin.Clear()
Call 'ApplyTheme' @() | Out-Null
Check 'has colors without a skin' $list.BackColor.ToArgb() ([Drawing.Color]::Black.ToArgb())
Set-Field '_custom1' ''
Set-Field '_custom2' ''

# Settings (#1)
$registry = [Activator]::CreateInstance($type.Assembly.GetType('Utility.ModifyRegistry.ModifyRegistry'))
$registry.SubKey = $options
$machine = [Microsoft.Win32.RegistryKey]::OpenBaseKey('LocalMachine', 'Registry32').CreateSubKey($options)
$machine.SetValue('OLDSETTING', 'from 2.14')
Check 'old machine-wide settings are read' $registry.Read('OldSetting') 'from 2.14'
Check 'setting is written' $registry.Write('OldSetting', 'new') $true
Check 'setting goes to the current user' (Get-ItemProperty "HKCU:\$options").OLDSETTING 'new'
Check 'new setting wins' $registry.Read('OldSetting') 'new'
Check 'machine-wide setting is untouched' $machine.GetValue('OLDSETTING') 'from 2.14'
$machine.DeleteValue('OLDSETTING')

# Sites that are there from the start
$siteType = $type.Assembly.GetType('DTM.Utilities.SearchProvider.SearchProvider')
Check 'starts with Google' (($plugin.SearchProviders | ForEach-Object Name) -join ', ') 'Google'
Check 'starts with Google chosen' (Get-Field 'btnSearch').Text 'Search Google'
$ownBrowser = $type.GetMethod('NeedsOwnBrowser')
Check 'Google opens in the normal browser' $ownBrowser.Invoke($null, @('https://www.google.com/search?q=a')) $true
Check 'other sites open in the lyrics browser' $ownBrowser.Invoke($null, @('https://example.com/google.com/')) $false
# An update from 2.15, which saved an empty list, and one with a Google that the user made
Remove-ItemProperty "HKCU:\$options" DefaultSitesAdded -ErrorAction SilentlyContinue
Set-Content $sites @('Mine', 'https://mine.example/[Name]', 'False')
Call 'GetSearchProviders' @() | Out-Null
Call 'AddDefaultSite' @($registry) | Out-Null
Check 'an update keeps the sites that were added' (($plugin.SearchProviders | ForEach-Object Name) -join ', ') 'Google, Mine'
Remove-ItemProperty "HKCU:\$options" DefaultSitesAdded -ErrorAction SilentlyContinue
Set-Content $sites @('google', 'https://mine.example/[Name]', 'False')
Call 'GetSearchProviders' @() | Out-Null
Call 'AddDefaultSite' @($registry) | Out-Null
Check 'an update leaves a Google that is there alone' (($plugin.SearchProviders | ForEach-Object SearchURL) -join ' ') 'https://mine.example/[Name]'
Set-Field '_searchProviders' ([Array]::CreateInstance($siteType, 0))
Call 'SaveSearchProvidersOptions' @() | Out-Null
Call 'GetSearchProviders' @() | Out-Null
Call 'AddDefaultSite' @($registry) | Out-Null
Check 'deleted sites stay deleted' (Get-Field '_searchProviders').Count 0

# Saved sites (#3) and https (#7)
foreach ($s in @('Genius', 'https://genius.com/search?q=[Artist]', $false), @('Other', 'http://example.com/[Name]', $true)) {
    Check "adds site $($s[0])" $plugin.AddNewSearchProvider([Activator]::CreateInstance($siteType, [object[]]$s)) $true
}
Call 'SaveSearchProvidersOptions' @() | Out-Null
Check 'old 3-line file format is kept' (Get-Content $sites).Count 6
Set-Field '_searchProviders' ([Array]::CreateInstance($siteType, 0))
Call 'GetSearchProviders' @() | Out-Null
$loaded = $plugin.SearchProviders
Check 'sites survive a restart' (($loaded | ForEach-Object { "$($_.Name)|$($_.SearchURL)|$($_.StripSpaces)" }) -join "`n") "Genius|https://genius.com/search?q=[Artist]|False`nOther|http://example.com/[Name]|True"
$prefix = $siteType.GetMethod('AddUrlPrefix')
Check 'https is left alone' $prefix.Invoke($null, @('https://genius.com')) 'https://genius.com'
Check 'http is left alone' $prefix.Invoke($null, @('HTTP://a.com')) 'HTTP://a.com'
Check 'missing prefix becomes https' $prefix.Invoke($null, @('genius.com/a')) 'https://genius.com/a'

# Adding a site through its window
$window = $type.Assembly.GetType('MC_Lyrics_Editor.NewSearchProvider').GetConstructor(@($type)).Invoke(@($plugin.PSObject.BaseObject))
$window.Show()
$window.txtName.Text = 'Typed'; $window.txtURL.Text = 'typed.com/[Name]'; $window.chkRemoveSpaces.Checked = $true
Check 'remove spaces box is inside the window' ($window.chkRemoveSpaces.Bottom -lt $window.ClientSize.Height) $true
$window.GetType().GetMethod('btnOK_Click', $private).Invoke($window, @($null, $null)) | Out-Null
$typed = $plugin.SearchProviders | Where-Object Name -eq 'Typed'
Check 'window saves the address and the box' "$($typed.SearchURL)|$($typed.StripSpaces)" 'https://typed.com/[Name]|True'

# The same window at 100% and 150% display scaling, without and with its help
foreach ($percent in 100, 150) {
    $window = $type.Assembly.GetType('MC_Lyrics_Editor.NewSearchProvider').GetConstructor(@($type)).Invoke(@($plugin.PSObject.BaseObject))
    $before = $window.ClientSize.Width
    if ($percent -ne 100) { $window.Font = New-Object Drawing.Font $window.Font.FontFamily, ($window.Font.Size * $percent / 100) }
    Check "site window grows at $percent%" ($window.ClientSize.Width -ge $before * $percent / 100 * 0.9) $true
    $window.Show()
    foreach ($help in 'without help', 'with help', 'without help again') {
        [Windows.Forms.Application]::DoEvents()
        $shown = @($window.Controls | Where-Object Visible)
        $wrong = for ($i = 0; $i -lt $shown.Count; $i++) {
            if (-not $window.ClientRectangle.Contains($shown[$i].Bounds)) { "$($shown[$i].Name) is outside" }
            for ($j = $i + 1; $j -lt $shown.Count; $j++) {
                $over = [Drawing.Rectangle]::Intersect($shown[$i].Bounds, $shown[$j].Bounds)
                if ($over.Width -gt 2 -and $over.Height -gt 2 -and -not ($shown[$i] -is [Windows.Forms.Label] -and $shown[$j] -is [Windows.Forms.Label])) { "$($shown[$i].Name) is over $($shown[$j].Name)" }
            }
        }
        Check "nothing overlaps in the site window at $percent% $help" ($wrong -join ', ') ''
        Save-Window $window "site $percent percent $help"
        $window.GetType().GetMethod('btnHelp_Click', $private).Invoke($window, @($null, $null)) | Out-Null
    }
    # The last click turned the help on, and the choice is remembered
    $window.GetType().GetMethod('btnHelp_Click', $private).Invoke($window, @($null, $null)) | Out-Null
    $window.Close()
}

# Strip Brackets (#4)
foreach ($f in '_brackets', '_braces', '_parenthesis') { Set-Field $f $true }
Check 'keeps text between brackets' (Call 'DoStripBracketedText' @('[Bill] party on [Ted] dude')) ' party on  dude'
Check 'keeps text between braces' (Call 'DoStripBracketedText' @('{a} b {c}')) ' b '
Check 'keeps text between parentheses' (Call 'DoStripBracketedText' @('(a) b (c)')) ' b '
Check 'removes bracket-only lines' (Call 'DoStripBracketedText' @("[Verse]`r`nla la`r`n`r`n[Chorus] [x2]`r`nda da`r`n[End]")) "la la`r`n`r`nda da"
Check 'removes bracket-only lines with mixed line breaks' (Call 'DoStripBracketedText' @("[Verse]`nla`r`n[x2]`rda`n[End]")) "la`rda"
Check 'removes nested brackets' (Call 'DoStripBracketedText' @('a [b [c] d]')) 'a '

# Sentence case (#5)
$japanese = -join [char[]](0x3053, 0x3093, 0x306B, 0x3061, 0x306F)
Check 'sentence case leaves Japanese alone' (Call 'ToSentenceCase' @($japanese)) $japanese
Check 'sentence case leaves digits alone' (Call 'ToSentenceCase' @('99')) '99'
Check 'sentence case still works' (Call 'ToSentenceCase' @("HELLO THERE`r`nBE EXCELLENT. PARTY ON")) "Hello there`r`nBe excellent. Party on"
Check 'sentence case handles curly quotes' (Call 'ToSentenceCase' @("a`n$([char]0x201C)b")) "A`n$([char]0x201C)B"

# Line breaks (#6)
Check 'fixes every kind of line break' (Call 'FixLineFeeds' @("a`nb`rc`r`nd`n`ne")) "a`r`nb`r`nc`r`nd`r`n`r`ne"

# Tracks whose line breaks aren't the kind that Windows' text boxes show
$editor = Get-Field 'txtLyricsEditor'
function Open-Track($lyrics) {
    $list.Items[1].Selected = $true
    $name = (Get-Field 'txtName').Text
    $script:track = $mc.Now.List | Where-Object Name -eq $name
    $list.Items[0].Selected = $true
    $track.Lyrics = $lyrics
    $track.Fields.Remove('LTEStatus') | Out-Null
    $list.Items[1].Selected = $true
    [Windows.Forms.Application]::DoEvents()
}
function Leave-Track { $list.Items[0].Selected = $true; [Windows.Forms.Application]::DoEvents() }
Set-Field '_saveStatus' $true
Set-Field '_statusFieldExists' $true
foreach ($case in @('LF', "a`nb`n`nc"), @('CR', "a`rb`r`rc"), @('CRLF', "a`r`nb`r`n`r`nc"), @('mixed', "a`nb`r`n`rc")) {
    $kind, $lyrics = $case
    Open-Track $lyrics
    Check "shows $kind line breaks" $editor.Text "a`r`nb`r`n`r`nc"
    Check "shows $kind lyrics on 4 lines" $editor.GetLineFromCharIndex($editor.TextLength) 3
    Leave-Track
    Check "looking at $kind lyrics doesn't change them" $track.Lyrics $lyrics
    Check "looking at $kind lyrics doesn't mark them as updated" $track.Get('LTEStatus', $true) ''
}
$lf = "a`nb`n`nc"
Open-Track $lf
$artist = $track.Artist
(Get-Field 'txtArtist').Text = 'Rufus'
Leave-Track
Check 'changing the artist is saved' $track.Artist 'Rufus'
Check 'changing the artist leaves the lyrics alone' $track.Lyrics $lf
$track.Artist = $artist
Open-Track $lf
$editor.Text += '!'
Leave-Track
Check 'edited lyrics are saved' $track.Lyrics "a`r`nb`r`n`r`nc!"
Open-Track $lf
Call 'btnFixLineFeeds_Click' @($null, $null) | Out-Null
Leave-Track
Check 'the Line breaks button still fixes the file' $track.Lyrics "a`r`nb`r`n`r`nc"
Open-Track $lf
Leave-Track
Check 'the button only fixes the track it was used on' $track.Lyrics $lf
Open-Track $lf
Call 'btnFixLineFeeds_Click' @($null, $null) | Out-Null
Call 'btnReloadLyrics_Click' @($null, $null) | Out-Null
Check 'reloading shows line breaks' $editor.Text "a`r`nb`r`n`r`nc"
Leave-Track
Check 'reloading takes back the fix' $track.Lyrics $lf

$form.Close()
if ($script:failed) { Write-Host "$script:failed failed"; exit 1 }
Write-Host 'All passed'
