# Skin trial

An experiment, not part of Lyrics Editor: can a plugin show the skin's button and background pictures, and not only its colors?

It installs as a plugin of its own called **Lyrics Editor Skin Trial**, and shows the same controls four times:

1. Real Windows controls, left alone.
2. The same, after asking Media Center to skin each one with `SkinWindow`.
3. The same, made after turning on Media Center's skinning with `EnableSkinning`, then also given to `SkinWindow`.
4. Drawn by the plugin, from the skin's own `main.xml` and pictures in Media Center's `Skins\Standard View` folder.

To learn which skin is on, the trial reads `Standard View Skin` from `HKEY_CURRENT_USER\Software\J. River\Media Center 35\Properties`, or the same for another version. [J. River's developer](https://yabb.jriver.com/interact/index.php/topic,53656.0.html) named that setting for Media Center 14. If it isn't there, the trial compares the eight list and tree colors from `GetSkinInfo` with those in every skin, but some skins share all eight. The top line shows what both say.

What it found goes to `%LocalAppData%\Lyrics Editor Skin Trial`: `report.txt`, and pictures from before and after the skinning switch. The report says which program handles each control, which shows whether Media Center took it over.

`PanelTest.cpp` runs the panel without Media Center. `.github/workflows/skin-trial.yml` builds the installer and tests it.
