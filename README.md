# Lyrics Editor

A plugin for [JRiver Media Center](https://jriver.com) for cleaning up, finding and writing the lyrics stored in music files.

This is version 3, a rewrite. Version 2 is the [2.15 release](https://github.com/DTM-Slopworks/MC_Lyrics_Editor/releases/tag/v2.15).

## Install

1. Close Media Center.
2. Run `LyricsEditorSetup.msi`. It needs 64-bit Windows. To get it, open the [latest release](https://github.com/DTM-Slopworks/MC_Lyrics_Editor/releases/latest) and download it from **Assets**. It updates an earlier version, also one that came as an `.exe`, and keeps your settings.
3. Open Media Center. If the plugin is new to it, go to **Options > Services > Interface Plug-ins > Manage Interface Plug-ins**, select **Lyrics Editor** and turn on **Show in MC?**.
4. Open **Lyrics Editor** under **Services & Plug-ins**.

Run the setup again after upgrading to a new major version of Media Center, because each version keeps its own list of plugins. It then asks what to do: choose **Repair**. To go back to version 2, uninstall version 3 first.

## What it uses

- **Edge WebView2** for the interface and for lyrics sites. Windows 11 includes it, and the setup installs it where it's missing.
- **LRCLIB**, a free lyrics database. When you look a track up, its artist, name, album and length are sent to `lrclib.net`. Nothing is sent until you ask, unless you turn on automatic lookup in Options.
- **Windows' own spelling checker**, with the languages installed in Windows Settings.

## Where it keeps your data

- Settings: `%AppData%\Lyrics Editor\settings.json`. The first start copies version 2's settings, and leaves the originals alone.
- The browser's data, and `log.txt` if something went wrong: `%LocalAppData%\Lyrics Editor`

## How it fits together

| Folder | What it is |
| --- | --- |
| `src/Core` | Text tools, settings, saving, lyrics lookup, and the skin's colors and pictures. Runs anywhere. |
| `src/Plugin` | What Media Center loads: a .NET Framework 4.8 control that hosts the interface and talks to Media Center and Windows. |
| `src/Plugin/ui` | The interface, in plain HTML, CSS and JavaScript. There is no build step. |
| `tests/DevHost` | Runs the interface in an ordinary browser with a make-believe library, on any system. |
| `tests/Windows` | A native stand-in for Media Center that loads the installed plugin. |

The interface asks for things by name, and `HostApi.cs` lists everything it can ask for.

Media Center gives plugins its skin's colors, but not the pictures. `SkinFiles.cs` reads those from the skin's folder, and `skin.js` draws with them. Options has the choice, under Colors and status: "Use skin assets" or "Use skin colors". To see a skin in DevHost, set `SKINS` to a copy of Media Center's `Skins\Standard View` folder and open the page with `?skin=` and its name.

## Build and test

With the .NET 10 SDK:

```
dotnet build src/Plugin -c Release
dotnet test tests/Core.Tests
dotnet run --project tests/DevHost
```

The last one serves the interface at `http://localhost:5080/`. To make the setup, run `dotnet build Installer -c Release` on Windows. It gets [WiX](https://docs.firegiant.com/wix/) by itself.

The interface's own tests need Node.js: run `npm ci` and `npx playwright install chromium` in `tests`, build `tests/DevHost`, then run `node --test "ui/*.test.js"`.

Every merge into `master` builds the setup, tests it and publishes it as a release. Releases of the same version are numbered 3.1, 3.1.1, 3.1.2 and so on. To start a new version, change `Version` in `Directory.Build.props`, such as to `3.2.0`.
