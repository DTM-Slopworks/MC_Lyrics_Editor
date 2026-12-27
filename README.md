# MC_LyricsEditor

A plugin for [JRiver Media Center](https://jriver.com) with tools for editing the lyrics stored in music files.

## Install

1. Close Media Center.
2. Run `LyricsEditorSetup.exe`. To get it, open the latest successful run of **Build installer** on the repository's Actions tab and download `LyricsEditorSetup`.
3. Open Media Center and go to **Options > Services > Interface Plug-ins > Manage Interface Plug-ins**. Select **Lyrics Editor** and turn on **Show in MC?**. Media Center can leave new plugins hidden until you do this.
4. Open **Lyrics Editor** under **Services & Plug-ins**.

Run the setup again after upgrading to a new major version of Media Center, because each version keeps its own list of plugins.

## Where it keeps your data

- Settings: `HKEY_CURRENT_USER\Software\J. River\Media Jukebox\Plugins\Interface\Lyrics Editor\Options`
- Lyrics sites and always-capitalized words: `%AppData%\Lyrics Editor`

## Build

Open `MC_Lyrics_Editor.sln` in Visual Studio with the .NET Framework 4.8 targeting pack and build **Release**. Then compile `Installer\LyricsEditor.iss` with [Inno Setup](https://jrsoftware.org/isinfo.php) 6.3 or later. Media Center doesn't need to be installed.
