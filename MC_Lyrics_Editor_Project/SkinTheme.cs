using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MediaCenter;

namespace MC_Lyrics_Editor
{
    /*
     * The colors Lyrics Editor draws with, taken from Media Center's current skin.
     *
     * Media Center can't reliably skin .NET controls. J. River's advice is to ask for the skin's
     * colors with GetSkinInfo and use those, so every control is given its colors explicitly.
     * See https://yabb.jriver.com/interact/index.php/topic,39913.0.html
     */
    public class SkinTheme
    {
        public Color Back, Text, Surface, Button, Border, Muted, Accent, AccentText;
        public bool IsDark { get { return Back.GetBrightness() < 0.5f; } }

        private static readonly Color DefaultBack = Color.FromArgb(19, 18, 26);
        private static readonly Color DefaultText = Color.FromArgb(213, 213, 220);
        private static readonly Color DefaultAccent = Color.FromArgb(47, 69, 216);

        //hostBack and hostText are the colors Media Center gave the plugin's window
        public static SkinTheme Read(IMJAutomation mediaCenter, Color hostBack, Color hostText)
        {
            Color? back = SkinColor(mediaCenter, "Tree", "BackColor");
            Color? text = SkinColor(mediaCenter, "Tree", "TextColor");

            //Skins can leave colors out, and unknown ones have come back as black, so only use a readable pair
            if (back == null || text == null || Contrast(back.Value, text.Value) < 3)
            {
                bool useHost = Contrast(hostBack, hostText) >= 3;
                back = useHost ? hostBack : DefaultBack;
                text = useHost ? hostText : DefaultText;
            }

            SkinTheme theme = new SkinTheme();
            theme.Back = back.Value;
            theme.Text = text.Value;
            theme.Surface = Mix(theme.Back, theme.Text, 0.05);
            theme.Button = Mix(theme.Back, theme.Text, 0.12);
            theme.Border = Mix(theme.Back, theme.Text, 0.25);
            theme.Muted = Mix(theme.Back, theme.Text, 0.65);

            Color? accent = SkinColor(mediaCenter, "List", "SelectedBackColor");
            theme.Accent = accent != null && Contrast(accent.Value, theme.Surface) >= 1.4 ? accent.Value : DefaultAccent;
            theme.AccentText = Contrast(theme.Accent, Color.White) >= 3 ? Color.White : Color.Black;
            return theme;
        }

        //A color the user or an old setting chose, unless it can't be read on this skin
        public Color Readable(Color color)
        {
            return Contrast(color, Surface) >= 2 ? color : Text;
        }

        private static Color? SkinColor(IMJAutomation mediaCenter, string item, string attribute)
        {
            int color = mediaCenter.GetSkinInfo(item, attribute);
            if (color == -1)
                return null;
            return Color.FromArgb(color & 255, (color >> 8) & 255, (color >> 16) & 255);
        }

        public static Color Mix(Color from, Color to, double amount)
        {
            return Color.FromArgb(
                (int)(from.R + (to.R - from.R) * amount),
                (int)(from.G + (to.G - from.G) * amount),
                (int)(from.B + (to.B - from.B) * amount));
        }

        //WCAG contrast ratio, from 1 (the same) to 21 (black on white)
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

    //Draws toolbars and menus in the skin's colors
    public class SkinRenderer : ToolStripProfessionalRenderer
    {
        private readonly SkinTheme theme;

        public SkinRenderer(SkinTheme theme) : base(new Colors(theme))
        {
            this.theme = theme;
            RoundedEdges = false;
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            if (e.ToolStrip is ToolStripDropDown)
                base.OnRenderToolStripBorder(e);
        }

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            using (Brush brush = new SolidBrush(e.ToolStrip.BackColor))
                e.Graphics.FillRectangle(brush, e.AffectedBounds);
        }

        protected override void OnRenderButtonBackground(ToolStripItemRenderEventArgs e) { DrawButton(e); }
        protected override void OnRenderSplitButtonBackground(ToolStripItemRenderEventArgs e)
        {
            DrawButton(e);
            ToolStripSplitButton button = (ToolStripSplitButton)e.Item;
            DrawArrow(new ToolStripArrowRenderEventArgs(e.Graphics, button, button.DropDownButtonBounds, theme.Text, ArrowDirection.Down));
        }

        private void DrawButton(ToolStripItemRenderEventArgs e)
        {
            Rectangle bounds = new Rectangle(0, 0, e.Item.Width - 1, e.Item.Height - 1);
            Color fill = theme.Button;
            if (!e.Item.Enabled)
                fill = theme.Surface;
            else if (e.Item.Pressed || e.Item.Selected)
                fill = theme.Border;
            using (Brush brush = new SolidBrush(fill))
                e.Graphics.FillRectangle(brush, bounds);
            using (Pen pen = new Pen(e.Item.Enabled ? theme.Border : theme.Button))
                e.Graphics.DrawRectangle(pen, bounds);
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            Color color = e.Item.Enabled ? theme.Text : SkinTheme.Mix(theme.Back, theme.Text, 0.4);
            TextRenderer.DrawText(e.Graphics, e.Text, e.TextFont, e.TextRectangle, color, e.TextFormat);
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            e.ArrowColor = e.Item.Enabled ? theme.Text : theme.Border;
            base.OnRenderArrow(e);
        }

        private class Colors : ProfessionalColorTable
        {
            private readonly SkinTheme theme;
            public Colors(SkinTheme theme) { this.theme = theme; UseSystemColors = false; }

            public override Color ToolStripDropDownBackground { get { return theme.Surface; } }
            public override Color ImageMarginGradientBegin { get { return theme.Surface; } }
            public override Color ImageMarginGradientMiddle { get { return theme.Surface; } }
            public override Color ImageMarginGradientEnd { get { return theme.Surface; } }
            public override Color MenuBorder { get { return theme.Border; } }
            public override Color MenuItemBorder { get { return theme.Border; } }
            public override Color MenuItemSelected { get { return theme.Border; } }
            public override Color SeparatorDark { get { return theme.Border; } }
            public override Color SeparatorLight { get { return theme.Surface; } }
        }
    }
}
