# Lyrics Editor

A plugin for [JRiver Media Center](https://jriver.com) for finding, cleaning up and writing the lyrics of your music, one track at a time or a whole playlist at once.

![Lyrics Editor with a track open](docs/editor.png)

[Install](#install) · [Your first track](#your-first-track) · [Find lyrics](#find-lyrics) · [Clean up lyrics](#clean-up-lyrics) · [Many tracks at once](#work-on-many-tracks-at-once) · [Problems](#if-something-isnt-right) · [For developers](#for-developers)

**Where it came from:** I cobbled this plugin together quite some time ago. It was fairly popular for a while, but suffered from lack of upkeep and eventually couldn't even be installed on modern versions of Windows or JRMC. The [2.15 release](https://github.com/DTM-Slopworks/MC_Lyrics_Editor/releases/tag/v2.15) is that original version, with a few targeted fixes by Claude Code to get it running again.

Version 3, described here, is a ground-up rewrite by AI, with a new interface, better skin support, a cleaner architecture, and up-to-date libraries and lyrics sources. I don't expect to develop it much further, but I wanted to offer a version that wasn't stuck in the past.

## Install

You need 64-bit Windows and JRiver Media Center. It has been tested in Media Center 35 (64-bit). The setup adds it to every version of Media Center it finds, but others haven't been tried.

1. Close Media Center.
2. Run `LyricsEditorSetup.msi`. To get it, open the [latest release](https://github.com/DTM-Slopworks/MC_Lyrics_Editor/releases/latest) and download it from **Assets**. It updates an earlier version, also one that came as an `.exe`, and keeps your settings.

   Windows may warn about an unknown publisher, because the setup isn't signed. If it says "Windows protected your PC", choose **More info > Run anyway**.
3. Open Media Center. If the plugin is new to it, go to **Options > Services > Interface Plug-ins > Manage Interface Plug-ins**, select **Lyrics Editor** and turn on **Show in MC?**.
4. Open **Lyrics Editor** under **Services & Plug-ins**.

### Updating and going back

To update, close Media Center and run the newer setup over the old one.

Run the setup again after upgrading to a new major version of Media Center, because each version keeps its own list of plugins. It then asks what to do: choose **Repair**. To go back to version 2, uninstall version 3 first.

### Uninstalling

Close Media Center, then uninstall **Lyrics Editor** from the list of installed apps in Windows Settings. Lyrics you've saved stay in your music library. Your settings stay too, so delete the folders under [Where it keeps your data](#where-it-keeps-your-data) if you don't want them.

## Your first track

1. Choose a playlist at the top left. **Playing Now** is there too.
2. Click a track in the list. A filled dot means it has lyrics, and an empty one means it doesn't.
3. Type or paste lyrics, or press **Find lyrics** on the right.
4. Press **Auto correct** to tidy them up.
5. Press **Next**. It saves the track and opens the next one.

**Changes are saved when you move to another track or leave Lyrics Editor**, not only when you press **Save** or Ctrl+S. If you'd rather be asked first, turn on **Options > Fields and files > Ask before saving when I change track**. To drop your changes instead, open the menu beside **Next** and choose **Next without saving**, or press **Reload from file** to stay on the track. **Options** is the gear in the lower right corner.

## Find lyrics

![Search results beside the lyrics of the open track](docs/find-lyrics.png)

**Find lyrics** looks the track up on LRCLIB, a free lyrics database. Results of the same length as your track come first, because they are most likely the same recording. Then choose:

- **Use these lyrics** for plain text.
- **Use with times** for synced lyrics, with a time on each line.
- **Mark as instrumental**, if LRCLIB says it has no words.

The lyrics go into the editor, and you still have to save them. If nothing turns up, change the artist or name above the results and press **Search**.

### Search a lyrics site

Choose a site under **Lyrics site** and press **Search site**. It opens beside your lyrics. Select the lyrics on the page and press **Use selected text**.

Genius and Google are there to start with. To add another:

1. Search for any song on that site, and copy the address of the results.
2. Press **Add a site…**, give it a name and paste the address.
3. In the address, select the artist and press **Artist**. Then select the song's name and press **Name**.

## Clean up lyrics

**Auto correct** does several jobs at once. To start with, it fixes line breaks, removes extra spaces and blank lines, writes everything in sentence case and checks the spelling. Choose what it does under **Options > Auto correct**.

The other buttons do one job each. Point at a button to see its name. Most work on the selected text, or on all of it if nothing is selected. Ctrl+Z takes back a change to the text.

| Button | What it does |
| --- | --- |
| Always capitalize | Remembers how the selected words are written, such as a name, for Sentence case to use |
| Capitals | Sentence case, Title Case, ALL CAPITALIZED or all lowercase |
| Spacing | Removes extra spaces and blank lines, with or without keeping the gaps between stanzas |
| Instrumental | Replaces the lyrics with `[Instrumental]`, or your own text |
| Header / footer | Adds your own text before or after the lyrics |
| Brackets | Removes text in brackets, such as `[Chorus]`, along with the brackets |
| Quotes | Turns curly quotes into straight ones |
| Line breaks | Repairs line breaks that don't suit Windows, when you save |
| Timestamps | Turns synced lyrics into plain ones |
| Indent − and + | Moves lines left or right |
| Spelling | Goes through the mistakes one at a time |

**Sentence case** keeps the capitals of names if the lyrics already have them. If the lyrics are ALL CAPS, Title Case or all lowercase, it looks names up in a built-in list and in Windows' spelling checker. If it still gets one wrong, select it, press **Always capitalize** and write it the way you want. To add many at once, use **Options > Tools > Import from a text file**.

A button with an arrow beside it has a menu, and repeats your last choice when you press the button itself.

## Work on many tracks at once

The **Batch** menu above the track list works on **every track shown in the list**, so narrow the list down first with the filter box, or with **Without lyrics** or **With lyrics**.

- **Auto correct all** cleans up every track, without the spelling check.
- **Find missing lyrics** looks up the tracks that have none. It saves lyrics only when the recording matches, so it can leave some empty.
- **Set all to "[Instrumental]"** replaces all their lyrics.
- **Clear all lyrics** removes them.

These save right away, but each asks first. To put the lyrics back, press **Undo all** in the message that follows, or choose **Batch > Undo all** later. **Do it before you refresh, switch playlists, change Options or close Media Center**, because loading the list again ends the undo. Only the last change can be undone, so try a short playlist first.

## More things it can do

- **Listen while you edit.** **Preview track** plays the open track, and **Resume Playing Now** goes back to what was playing.
- **Fix the track's details.** Edit the name, artist, album and rating on the right. You can add up to six more Media Center fields under **Options > Fields and files**.
- **Look tracks up by itself.** Turn on **Options > Finding lyrics > Look up tracks without lyrics as soon as I open them**.
- **Color the circles in the track list**, under **Options > Colors and status**, to see at a glance which tracks have lyrics, which don't, and which you've edited in Lyrics Editor. What the colors mean is shown under the list.
- **Keep track of what you've done.** Under **Options > Colors and status**, press **Create the field** and turn on **Record when I update lyrics**. You can then hide finished tracks under **Fields and files**.
- **Match Media Center's skin.** It does so by itself. If the skin's pictures don't look right, choose **Use skin colors** under **Options > Colors and status**.

## If something isn't right

- **It isn't in Media Center.** Turn on **Show in MC?**, as in step 3 of [Install](#install). If it isn't listed there, close Media Center, run the setup again and choose **Repair**.
- **A track you're looking for isn't in the list.** Clear the filter box, choose **All tracks**, and press **Refresh** if the playlist has changed.
- **Something failed.** [Open an issue](https://github.com/DTM-Slopworks/MC_Lyrics_Editor/issues) and attach `log.txt`, from the folder below.

## What it uses, and what it sends

- **Edge WebView2** for the interface and for lyrics sites. Windows 11 includes it, and the setup installs it where it's missing.
- **LRCLIB**, a free lyrics database. When you look a track up, its artist, name, album and length are sent to `lrclib.net`. Nothing is sent until you ask, unless you turn on automatic lookup in Options.
- **The lyrics site you choose**, when you press **Search site**. Its address usually includes the artist and name.
- **Windows' own spelling checker**, with the languages installed in Windows Settings.

## Where it keeps your data

- Settings: `%AppData%\Lyrics Editor\settings.json`. The first start copies version 2's settings, and leaves the originals alone.
- The browser's data, and `log.txt` if something went wrong: `%LocalAppData%\Lyrics Editor`

## License

Lyrics Editor is under the [MIT License](LICENSE.txt). It comes with parts made by others, under the licenses in [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt).

The MIT License doesn't cover other people's work in version 2.15 and earlier, which is still in this repository's history and in the 2.15 release: the NetSpell spelling checker and its dictionary, the Cambia Research snippets, the star rating control, the registry helper (`ModifyRegistry.cs`) and the toolbar icons. NetSpell, the dictionary and the snippets have their own licenses. No license was found for the star rating control or the registry helper, and it isn't known where the icons came from. None of it is in version 3.

## For developers

### How it fits together

| Folder | What it is |
| --- | --- |
| `src/Core` | Text tools, settings, saving, lyrics lookup, and the skin's colors and pictures. Runs anywhere. |
| `src/Plugin` | What Media Center loads: a .NET Framework 4.8 control that hosts the interface and talks to Media Center and Windows. |
| `src/Plugin/ui` | The interface, in plain HTML, CSS and JavaScript. There is no build step. |
| `tests/DevHost` | Runs the interface in an ordinary browser with a make-believe library, on any system. |
| `tests/Windows` | A native stand-in for Media Center that loads the installed plugin. |

The interface asks for things by name, and `HostApi.cs` lists everything it can ask for.

Media Center gives plugins its skin's colors, but not the pictures. `SkinFiles.cs` reads those from the skin's folder, and `skin.js` draws with them. Options has the choice, under Colors and status: "Use skin assets" or "Use skin colors". To see a skin in DevHost, set `SKINS` to a copy of Media Center's `Skins\Standard View` folder and open the page with `?skin=` and its name.

### Build and test

With the .NET 10 SDK:

```
dotnet build src/Plugin -c Release
dotnet test tests/Core.Tests
dotnet run --project tests/DevHost
```

The last one serves the interface at `http://localhost:5080/`. To make the setup, run `dotnet build Installer -c Release` on Windows. It gets [WiX](https://docs.firegiant.com/wix/) by itself.

The interface's own tests need Node.js: run `npm ci` and `npx playwright install chromium` in `tests`, build `tests/DevHost`, then run `node --test "ui/*.test.js"`.

Every merge into `main` builds the setup, tests it and publishes it as a release, unless it only changes this README or `docs`. Releases of the same version are numbered 3.1, 3.1.1, 3.1.2 and so on. To start a new version, change `Version` in `Directory.Build.props`, such as to `3.2.0`.

Every push is also scanned for passwords, keys and private words (`tools/checks`). The private words, such as real names or computer names, are in the repository secret `PRIVATE_WORDS`, one per line.
