# MC_LyricsEditor

A plugin for [JRiver Media Center](https://jriver.com) with tools for editing the lyrics stored in music files.

## Install

1. Close Media Center.
2. Run `LyricsEditorSetup.exe`. To get it, open the newest 2.15 release on the [releases page](https://github.com/DTM-Slopworks/MC_Lyrics_Editor/releases) and download it from **Assets**.
3. Open Media Center and go to **Options > Services > Interface Plug-ins > Manage Interface Plug-ins**. Select **Lyrics Editor** and turn on **Show in MC?**. Media Center can leave new plugins hidden until you do this.
4. Open **Lyrics Editor** under **Services & Plug-ins**.

Run the setup again after upgrading to a new major version of Media Center, because each version keeps its own list of plugins.

## Where it keeps your data

- Settings: `HKEY_CURRENT_USER\Software\J. River\Media Jukebox\Plugins\Interface\Lyrics Editor\Options`
- Lyrics sites and always-capitalized words: `%AppData%\Lyrics Editor`

## Build

Open `MC_Lyrics_Editor.sln` in Visual Studio with the .NET Framework 4.8 targeting pack and build **Release**. Then compile `Installer\LyricsEditor.iss` with [Inno Setup](https://jrsoftware.org/isinfo.php) 6.3 or later. Media Center doesn't need to be installed.

Every merge into `version-2` builds the installer, tests it and drafts a release with the notes in `Installer/release-notes.md`. Publish the draft on the releases page, without making it the latest release, because that is version 3. Releases of the same version are numbered 2.15, 2.15.1, 2.15.2 and so on. To start a new version, change `AssemblyVersion` in `MC_Lyrics_Editor_Project/Properties/AssemblyInfo.cs`.
