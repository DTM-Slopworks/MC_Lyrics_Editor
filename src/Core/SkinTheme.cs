using System;
using System.Drawing;
using System.Linq;

namespace LyricsEditor
{
    /// <summary>
    /// The colors the interface uses, worked out from Media Center's current skin. Skins
    /// leave some colors out, so anything that couldn't be read is replaced. Media Center doesn't
    /// give plugins a skin's pictures, so SkinFiles reads those from its folder.
    /// </summary>
    public class SkinTheme
    {
        private static readonly string[] Attributes = { "BackColor", "TextColor", "SelectedBackColor", "SelectedTextColor" };

        private Color surface, text, accent, accentText;
        private int[] skin;

        public bool Dark { get { return Contrast(surface, Color.White) > Contrast(surface, Color.Black); } }
        public string Surface { get { return Hex(surface); } }
        public string Back { get { return Hex(Shade(0.05)); } }
        public string Button { get { return Hex(Shade(0.11)); } }
        public string Border { get { return Hex(Mix(surface, text, 0.22)); } }
        public string Text { get { return Hex(text); } }
        public string Muted { get { return Hex(Mix(surface, text, 0.75)); } }
        public string Accent { get { return Hex(accent); } }
        public string AccentText { get { return Hex(accentText); } }
        public string Warning { get { return Hex(Legible(Color.FromArgb(229, 72, 77), surface, 3.5)); } }

        public static SkinTheme Read(ILibrary library)
        {
            int[] skin = ReadSkin(library);
            SkinTheme theme = new SkinTheme { skin = skin };

            //The plugin sits where Media Center shows its lists, so the list's colors come first
            if (!theme.UsePage(ToColor(skin[0]), ToColor(skin[1])) && !theme.UsePage(ToColor(skin[4]), ToColor(skin[5])))
                theme.UsePage(Color.FromArgb(19, 18, 26), Color.FromArgb(213, 213, 220));

            if (!theme.UseSelection(ToColor(skin[2]), ToColor(skin[3])) && !theme.UseSelection(ToColor(skin[6]), ToColor(skin[7])))
                theme.MakeSelection(ToColor(skin[3]), ToColor(skin[7]));
            return theme;
        }

        /// <summary>Whether the skin is still the one these colors came from.</summary>
        public bool IsCurrent(ILibrary library)
        {
            return ReadSkin(library).SequenceEqual(skin);
        }

        private static int[] ReadSkin(ILibrary library)
        {
            return new[] { "List", "Tree" }.SelectMany(item => Attributes.Select(a => library.GetSkinColor(item, a))).ToArray();
        }

        private bool UsePage(Color? back, Color? front)
        {
            //Colors a skin leaves out come back as -1 or black, so a pair is only used if it can be read
            if (back == null || front == null || Contrast(back.Value, front.Value) < 2.5)
                return false;
            surface = back.Value;
            text = Legible(front.Value, surface, 5.5);
            return true;
        }

        private bool UseSelection(Color? back, Color? front)
        {
            if (back == null || front == null || Contrast(back.Value, front.Value) < 2.2)
                return false;

            //Black on a light skin is a missing color, and a near-white row on a dark one is never what the skin shows
            double difference = Contrast(back.Value, surface);
            if (difference < 1.05 || (Dark && difference > 8) || (!Dark && back.Value.ToArgb() == Color.Black.ToArgb()))
                return false;

            accent = back.Value;
            accentText = Legible(front.Value, accent, 3);
            return true;
        }

        //Skins that draw the selected row with a picture don't say what color it is, so tint the page
        //with the more colorful of the selected text colors
        private void MakeSelection(Color? listText, Color? treeText)
        {
            Color tint = new[] { text, listText ?? text, treeText ?? text }.OrderByDescending(Colorfulness).First();
            accent = Mix(surface, tint, 0.4);
            accentText = Legible(text, accent, 4.5);
        }

        //A shade of the page that text can still be read on. On a medium-colored page, that means moving away from the text.
        private Color Shade(double amount)
        {
            Color shade = Mix(surface, text, amount);
            return Contrast(shade, text) >= 4.5 ? shade : Mix(surface, Dark ? Color.Black : Color.White, amount);
        }

        private static int Colorfulness(Color c)
        {
            return Math.Max(c.R, Math.Max(c.G, c.B)) - Math.Min(c.R, Math.Min(c.G, c.B));
        }

        //Moves a color toward black or white until it can be read
        private static Color Legible(Color color, Color back, double contrast)
        {
            Color end = Contrast(Color.White, back) > Contrast(Color.Black, back) ? Color.White : Color.Black;
            for (int step = 0; step < 10; step++)
            {
                Color candidate = Mix(color, end, step / 10.0);
                if (Contrast(candidate, back) >= contrast)
                    return candidate;
            }
            return end;
        }

        //Media Center gives colors as blue, green, red
        private static Color? ToColor(int color)
        {
            if (color == -1)
                return null;
            Color result = Color.FromArgb(color & 255, (color >> 8) & 255, (color >> 16) & 255);
            //Skins use magenta for a color that is never seen, because a picture covers it
            return result == Color.FromArgb(255, 0, 255) ? (Color?)null : result;
        }

        private static Color Mix(Color from, Color to, double amount)
        {
            return Color.FromArgb(
                (int)(from.R + (to.R - from.R) * amount),
                (int)(from.G + (to.G - from.G) * amount),
                (int)(from.B + (to.B - from.B) * amount));
        }

        private static string Hex(Color c)
        {
            return string.Format("#{0:x2}{1:x2}{2:x2}", c.R, c.G, c.B);
        }

        /// <summary>WCAG contrast ratio, from 1 (the same) to 21 (black on white).</summary>
        public static double Contrast(Color a, Color b)
        {
            double first = Luminance(a), second = Luminance(b);
            return (Math.Max(first, second) + 0.05) / (Math.Min(first, second) + 0.05);
        }

        private static double Luminance(Color c)
        {
            return 0.2126 * Linear(c.R) + 0.7152 * Linear(c.G) + 0.0722 * Linear(c.B);
        }

        private static double Linear(byte channel)
        {
            double value = channel / 255.0;
            return value <= 0.03928 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
        }
    }
}
