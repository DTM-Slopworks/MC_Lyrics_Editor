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
     * The pictures a skin uses for buttons and backgrounds aren't available this way.
     * See https://yabb.jriver.com/interact/index.php/topic,39913.0.html
     */
    public class SkinTheme
    {
        public Color Back, Text, Surface, Button, Border, Muted, Accent, AccentText;
        public bool IsDark { get { return Contrast(Surface, Color.White) > Contrast(Surface, Color.Black); } }

        private static readonly Color DefaultBack = Color.FromArgb(19, 18, 26);
        private static readonly Color DefaultText = Color.FromArgb(213, 213, 220);

        //Skins use this for a color that is never seen, because a picture covers it
        private static readonly Color Placeholder = Color.FromArgb(255, 0, 255);

        //The skin's own values, to tell when the skin has changed
        private int[] skinColors;

        //hostBack and hostText are the colors Media Center gave the plugin's window
        public static SkinTheme Read(IMJAutomation mediaCenter, Color hostBack, Color hostText)
        {
            int[] skin = ReadSkin(mediaCenter);
            SkinTheme theme = new SkinTheme();
            theme.skinColors = skin;

            //The plugin sits where Media Center shows its lists, so the list's colors come first
            if (!theme.UsePage(ToColor(skin[0]), ToColor(skin[1])) &&
                !theme.UsePage(ToColor(skin[4]), ToColor(skin[5])) &&
                !theme.UsePage(hostBack, hostText))
                theme.UsePage(DefaultBack, DefaultText);

            theme.Back = Mix(theme.Surface, theme.Text, 0.06);
            theme.Button = Mix(theme.Surface, theme.Text, 0.12);
            theme.Border = Mix(theme.Surface, theme.Text, 0.25);
            theme.Muted = Mix(theme.Surface, theme.Text, 0.75);

            if (!theme.UseSelection(ToColor(skin[2]), ToColor(skin[3])) &&
                !theme.UseSelection(ToColor(skin[6]), ToColor(skin[7])))
                theme.MakeSelection(ToColor(skin[3]), ToColor(skin[7]));
            return theme;
        }

        public bool IsCurrent(IMJAutomation mediaCenter)
        {
            int[] now = ReadSkin(mediaCenter);
            for (int i = 0; i < now.Length; i++)
                if (now[i] != skinColors[i])
                    return false;
            return true;
        }

        private static int[] ReadSkin(IMJAutomation mediaCenter)
        {
            string[] attributes = { "BackColor", "TextColor", "SelectedBackColor", "SelectedTextColor" };
            int[] colors = new int[8];
            for (int i = 0; i < 4; i++)
            {
                colors[i] = mediaCenter.GetSkinInfo("List", attributes[i]);
                colors[i + 4] = mediaCenter.GetSkinInfo("Tree", attributes[i]);
            }
            return colors;
        }

        //Colors a skin leaves out come back as -1 or black, so a pair is only used if it can be read
        private bool UsePage(Color? back, Color? text)
        {
            if (back == null || text == null || Contrast(back.Value, text.Value) < 2.5)
                return false;
            Surface = back.Value;
            Text = Legible(text.Value, Surface, 5.5);
            return true;
        }

        private bool UseSelection(Color? back, Color? text)
        {
            if (back == null || text == null || Contrast(back.Value, text.Value) < 2.2)
                return false;

            //Black on a light skin is a missing color, and a near-white row on a dark one is never what the skin shows
            double difference = Contrast(back.Value, Surface);
            if (difference < 1.05 || (IsDark && difference > 8) || (!IsDark && back.Value.ToArgb() == Color.Black.ToArgb()))
                return false;

            Accent = back.Value;
            AccentText = Legible(text.Value, Accent, 3);
            return true;
        }

        //Skins that draw the selected row with a picture don't say what color it is, so tint the page
        //with the more colorful of the selected text colors
        private void MakeSelection(Color? listText, Color? treeText)
        {
            Color tint = Text;
            foreach (Color? color in new Color?[] { listText, treeText })
                if (color != null && Colorfulness(color.Value) > Colorfulness(tint))
                    tint = color.Value;
            Accent = Mix(Surface, tint, 0.4);
            AccentText = Legible(Text, Accent, 4.5);
        }

        private static int Colorfulness(Color c)
        {
            return Math.Max(c.R, Math.Max(c.G, c.B)) - Math.Min(c.R, Math.Min(c.G, c.B));
        }

        //Moves a color toward black or white until it can be read
        private static Color Legible(Color color, Color back, double contrast)
        {
            Color end = Contrast(Color.White, back) > Contrast(Color.Black, back) ? Color.White : Color.Black;
            for (double amount = 0; amount < 1; amount += 0.1)
            {
                Color candidate = Mix(color, end, amount);
                if (Contrast(candidate, back) >= contrast)
                    return candidate;
            }
            return end;
        }

        //A color the user or an old setting chose, unless it can't be read on this skin
        public Color Readable(Color color)
        {
            return Contrast(color, Surface) >= 2 ? color : Text;
        }

        //Marks a misspelled word
        public Color Warning { get { return Legible(Color.Red, IsDark ? Button : Surface, 3); } }

        //Media Center gives colors as blue, green, red
        private static Color? ToColor(int color)
        {
            if (color == -1)
                return null;
            Color result = Color.FromArgb(color & 255, (color >> 8) & 255, (color >> 16) & 255);
            return result == Placeholder ? (Color?)null : result;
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

    //A drop-down list whose border and arrow follow its colors. Windows draws them white on dark ones.
    public class SkinComboBox : ComboBox
    {
        private const int WM_PAINT = 0x000F;
        private const int WM_PRINTCLIENT = 0x0318;

        public Color BorderColor = SystemColors.ControlDark;

        public SkinComboBox()
        {
            FlatStyle = FlatStyle.Flat;
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg == WM_PAINT)
                using (Graphics graphics = Graphics.FromHwnd(Handle))
                    DrawFrame(graphics);
            else if (m.Msg == WM_PRINTCLIENT)
                using (Graphics graphics = Graphics.FromHdc(m.WParam))
                    DrawFrame(graphics);
        }

        private void DrawFrame(Graphics graphics)
        {
            //Windows draws a switched-off list light gray, whatever its colors are
            if (!Enabled)
            {
                graphics.Clear(BackColor);
                TextRenderer.DrawText(graphics, Text, Font, new Rectangle(1, 0, Width, Height),
                    SkinTheme.Mix(BackColor, ForeColor, 0.4), TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }

            int arrowWidth = SystemInformation.VerticalScrollBarWidth + 2;
            Rectangle arrow = new Rectangle(Width - arrowWidth, 0, arrowWidth, Height);
            using (Brush brush = new SolidBrush(BackColor))
                graphics.FillRectangle(brush, arrow);

            int size = Math.Max(3, Height / 7);
            int x = arrow.X + arrow.Width / 2, y = (Height - size) / 2;
            using (Brush brush = new SolidBrush(Enabled ? ForeColor : BorderColor))
                graphics.FillPolygon(brush, new Point[] { new Point(x - size, y), new Point(x + size, y), new Point(x, y + size) });
            using (Pen pen = new Pen(BorderColor))
                graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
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
        protected override void OnRenderDropDownButtonBackground(ToolStripItemRenderEventArgs e) { DrawButton(e); }
        protected override void OnRenderSplitButtonBackground(ToolStripItemRenderEventArgs e)
        {
            DrawButton(e);
            ToolStripSplitButton button = (ToolStripSplitButton)e.Item;
            DrawArrow(new ToolStripArrowRenderEventArgs(e.Graphics, button, button.DropDownButtonBounds, theme.Text, ArrowDirection.Down));
        }

        private void DrawButton(ToolStripItemRenderEventArgs e)
        {
            Rectangle bounds = new Rectangle(0, 0, e.Item.Width - 1, e.Item.Height - 1);
            bool primary = "primary".Equals(e.Item.Tag);
            Color fill = primary ? theme.Accent : theme.Button;
            if (!e.Item.Enabled)
                fill = theme.Surface;
            else if (e.Item.Pressed || e.Item.Selected)
                fill = SkinTheme.Mix(fill, theme.Text, 0.15);
            using (Brush brush = new SolidBrush(fill))
                e.Graphics.FillRectangle(brush, bounds);
            using (Pen pen = new Pen(e.Item.Enabled ? theme.Border : theme.Button))
                e.Graphics.DrawRectangle(pen, bounds);
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            Color enabled = "primary".Equals(e.Item.Tag) ? theme.AccentText : theme.Text;
            Color color = e.Item.Enabled ? enabled : SkinTheme.Mix(theme.Back, theme.Text, 0.4);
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
