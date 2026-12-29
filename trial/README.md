# Skin trial

An experiment, not part of Lyrics Editor: can a plugin show the skin's button and background pictures, and not only its colors?

It installs as a plugin of its own called **Lyrics Editor Skin Trial**, and shows the same controls four times:

1. Real Windows controls, left alone.
2. The same, after asking Media Center to skin each one with `SkinWindow`.
3. The same, made after turning on Media Center's skinning with `EnableSkinning`, then also given to `SkinWindow`.
4. Drawn by the plugin, from the skin's own `main.xml` and pictures in Media Center's `Skins\Standard View` folder.

Media Center doesn't say which skin is on, so the trial compares the eight list and tree colors from `GetSkinInfo` with those in every skin. A few skins share all eight, and then it looks for the skin's name in Media Center's registry settings.

What it found goes to `%LocalAppData%\Lyrics Editor Skin Trial`: `report.txt`, and pictures from before and after the skinning switch. The report says which program handles each control, which shows whether Media Center took it over.

`PanelTest.cpp` runs the panel without Media Center. `.github/workflows/skin-trial.yml` builds the installer and tests it.
