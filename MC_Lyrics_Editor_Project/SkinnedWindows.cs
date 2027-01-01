using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace MC_Lyrics_Editor
{
    /*
     * Gives the plugin and its own windows, such as Options, the colors of Media Center's skin.
     *
     * Windows draws check boxes, group boxes and switched-off text in its own colors, so those are
     * drawn here instead. Windows' own dialogs (messages, choosing a color or a file) keep their look.
     */
    public class SkinnedWindows
    {
        //Give a label this tag when its color is one the user chose
        public const string ColorSample = "color sample";

        //Give a toolbar this tag to leave it light, for pictures that can't be seen on a dark skin
        public const string LightToolbar = "light toolbar";

        private readonly List<Control> forms = new List<Control>();
        private SkinTheme theme;

        private Color Faded { get { return SkinTheme.Mix(theme.Back, theme.Text, 0.4); } }
        private Color Input { get { return theme.IsDark ? theme.Button : theme.Surface; } }

        //Colors a window now, and again whenever the skin changes while it exists
        public void Add(Control form)
        {
            if (forms.Contains(form))
                return;

            forms.Add(form);
            form.Disposed += delegate { forms.Remove(form); };
            form.HandleCreated += delegate { ColorTitleBar(form); };
            SetUp(form);
            ColorWindow(form);
        }

        public void Use(SkinTheme newTheme)
        {
            theme = newTheme;
            foreach (Control form in forms)
                ColorWindow(form);
        }

        #region Setting Up

        private void SetUp(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is Button)
                {
                    ((Button)control).FlatStyle = FlatStyle.Flat;
                    control.Paint += Button_Paint;
                }
                else if (control is CheckBox || control is RadioButton)
                    control.Paint += Check_Paint;
                else if (control is GroupBox)
                    control.Paint += GroupBox_Paint;
                else if (control is Label)
                    control.Paint += Label_Paint;
                else if (control is ListBox)
                {
                    ListBox list = (ListBox)control;
                    list.BorderStyle = BorderStyle.FixedSingle;
                    list.DrawMode = DrawMode.OwnerDrawFixed;
                    list.DrawItem += List_DrawItem;
                }
                else if (control is NumericUpDown)
                {
                    ((NumericUpDown)control).BorderStyle = BorderStyle.FixedSingle;
                    //The first control inside is the pair of arrows
                    control.Controls[0].Paint += Arrows_Paint;
                }
                else if (control is TextBoxBase && !(parent is ToolStrip) && !(parent is NumericUpDown))
                    //A rich text box draws even its thin border in Windows' colors
                    ((TextBoxBase)control).BorderStyle = control is RichTextBox ? BorderStyle.None : BorderStyle.FixedSingle;
                else if (control is ToolStrip)
                    foreach (ToolStripItem item in ((ToolStrip)control).Items)
                        if (item is ToolStripTextBox)
                            ((ToolStripTextBox)item).BorderStyle = BorderStyle.FixedSingle;

                if (control is ListBox || control is ListView || control is TextBoxBase)
                    control.HandleCreated += delegate { ColorScrollBars(control); };

                if (!(control is WebBrowser))
                    SetUp(control);
            }
        }

        #endregion

        #region Coloring

        private void ColorWindow(Control form)
        {
            form.BackColor = theme.Back;
            form.ForeColor = theme.Text;
            if (form.IsHandleCreated)
                ColorTitleBar(form);
            ColorControls(form, new SkinRenderer(theme));
            form.Invalidate(true);
        }

        private void ColorControls(Control parent, ToolStripRenderer renderer)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is WebBrowser || LightToolbar.Equals(control.Tag))
                    continue;

                bool input = control is TextBoxBase || control is ComboBox || control is ListBox || control is NumericUpDown;
                control.BackColor = input ? Input : control is Button ? theme.Button : theme.Back;
                if (!ColorSample.Equals(control.Tag))
                    control.ForeColor = theme.Text;

                if (control is Button)
                {
                    FlatButtonAppearance look = ((Button)control).FlatAppearance;
                    look.BorderColor = theme.Border;
                    look.MouseOverBackColor = SkinTheme.Mix(theme.Button, theme.Text, 0.15);
                    look.MouseDownBackColor = SkinTheme.Mix(theme.Button, theme.Text, 0.25);
                }
                else if (control is SkinComboBox)
                    ((SkinComboBox)control).BorderColor = theme.Border;
                else if (control is ToolStrip)
                    ((ToolStrip)control).Renderer = renderer;

                if ((control is ListBox || control is ListView || control is TextBoxBase) && control.IsHandleCreated)
                    ColorScrollBars(control);
                ColorControls(control, renderer);
            }
        }

        private void ColorScrollBars(Control control)
        {
            SetWindowTheme(control.Handle, theme.IsDark ? "DarkMode_Explorer" : "Explorer", null);
        }

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr window, string appName, string idList);

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int size);

        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
        private const int DWMWA_CAPTION_COLOR = 35;
        private const int DWMWA_TEXT_COLOR = 36;

        //Windows 11 can color a title bar, Windows 10 can only make it dark, and older ones ignore this
        private void ColorTitleBar(Control form)
        {
            if (!(form is Form))
                return;

            SetAttribute(form, DWMWA_USE_IMMERSIVE_DARK_MODE, theme.IsDark ? 1 : 0);
            SetAttribute(form, DWMWA_CAPTION_COLOR, ColorTranslator.ToWin32(theme.Back));
            SetAttribute(form, DWMWA_TEXT_COLOR, ColorTranslator.ToWin32(theme.Text));
        }

        private static void SetAttribute(Control form, int attribute, int value)
        {
            DwmSetWindowAttribute(form.Handle, attribute, ref value, sizeof(int));
        }

        #endregion

        #region Drawing

        private void Button_Paint(object sender, PaintEventArgs e)
        {
            Button button = (Button)sender;
            if (button.Enabled)
                return;

            e.Graphics.Clear(SkinTheme.Mix(theme.Back, theme.Text, 0.05));
            using (Pen pen = new Pen(theme.Button))
                e.Graphics.DrawRectangle(pen, 0, 0, button.Width - 1, button.Height - 1);

            //Words can only be wrapped or centered top to bottom, not both
            TextFormatFlags format = TextFormatFlags.HorizontalCenter | TextFormatFlags.WordBreak;
            Rectangle area = button.ClientRectangle;
            int height = TextRenderer.MeasureText(e.Graphics, button.Text, button.Font, area.Size, format).Height;
            area.Y = Math.Max(0, (area.Height - height) / 2);
            TextRenderer.DrawText(e.Graphics, button.Text, button.Font, area, Faded, format);
        }

        private void Label_Paint(object sender, PaintEventArgs e)
        {
            Label label = (Label)sender;
            bool sample = ColorSample.Equals(label.Tag);
            if (label.Enabled && !sample)
                return;

            e.Graphics.Clear(label.BackColor);
            TextRenderer.DrawText(e.Graphics, label.Text, label.Font, label.ClientRectangle,
                label.Enabled ? theme.Readable(label.ForeColor) : Faded, TextFormatFlags.WordBreak);
        }

        private void GroupBox_Paint(object sender, PaintEventArgs e)
        {
            GroupBox box = (GroupBox)sender;
            Size text = TextRenderer.MeasureText(e.Graphics, box.Text, box.Font);
            int top = box.Font.Height / 2;

            e.Graphics.Clear(box.BackColor);
            using (Pen pen = new Pen(theme.Border))
                e.Graphics.DrawRectangle(pen, 0, top, box.Width - 1, box.Height - top - 1);
            TextRenderer.DrawText(e.Graphics, box.Text, box.Font, new Rectangle(6, 0, text.Width, text.Height), theme.Text, box.BackColor);
        }

        private void Check_Paint(object sender, PaintEventArgs e)
        {
            ButtonBase control = (ButtonBase)sender;
            bool round = control is RadioButton;
            bool ticked = round ? ((RadioButton)control).Checked : ((CheckBox)control).Checked;
            int size = control.Font.Height;
            Rectangle box = new Rectangle(0, (control.Height - size) / 2, size - 1, size - 1);
            Color border = !control.Enabled ? theme.Border : control.Focused ? theme.Text : theme.Muted;
            Color fill = control.Enabled ? (ticked && !round ? theme.Accent : Input) : theme.Back;
            Color mark = !control.Enabled ? Faded : round ? theme.Text : theme.AccentText;

            e.Graphics.Clear(control.BackColor);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (Brush brush = new SolidBrush(fill))
            using (Pen pen = new Pen(border))
            {
                if (round)
                {
                    e.Graphics.FillEllipse(brush, box);
                    e.Graphics.DrawEllipse(pen, box);
                }
                else
                {
                    e.Graphics.FillRectangle(brush, box);
                    e.Graphics.SmoothingMode = SmoothingMode.None;
                    e.Graphics.DrawRectangle(pen, box);
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                }
            }

            if (ticked && round)
                using (Brush brush = new SolidBrush(mark))
                    e.Graphics.FillEllipse(brush, RectangleF.Inflate(box, -size * 0.27f, -size * 0.27f));
            else if (ticked)
                using (Pen pen = new Pen(mark, size / 8f))
                    e.Graphics.DrawLines(pen, new PointF[] {
                        new PointF(box.X + size * 0.2f, box.Y + size * 0.48f),
                        new PointF(box.X + size * 0.4f, box.Y + size * 0.68f),
                        new PointF(box.X + size * 0.76f, box.Y + size * 0.26f) });

            Rectangle text = new Rectangle(size + 2, 0, control.Width - size - 2, control.Height);
            TextRenderer.DrawText(e.Graphics, control.Text, control.Font, text, control.Enabled ? theme.Text : Faded,
                TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        private void List_DrawItem(object sender, DrawItemEventArgs e)
        {
            ListBox list = (ListBox)sender;
            bool selected = (e.State & DrawItemState.Selected) != 0;
            using (Brush brush = new SolidBrush(selected ? theme.Accent : list.BackColor))
                e.Graphics.FillRectangle(brush, e.Bounds);
            if (e.Index >= 0)
                TextRenderer.DrawText(e.Graphics, list.GetItemText(list.Items[e.Index]), list.Font, e.Bounds,
                    selected ? theme.AccentText : theme.Text, TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }

        private void Arrows_Paint(object sender, PaintEventArgs e)
        {
            Control arrows = (Control)sender;
            int x = arrows.Width / 2, middle = arrows.Height / 2, size = Math.Max(2, arrows.Height / 7);

            e.Graphics.Clear(theme.Button);
            using (Pen pen = new Pen(theme.Border))
            {
                e.Graphics.DrawLine(pen, 0, 0, 0, arrows.Height);
                e.Graphics.DrawLine(pen, 0, middle, arrows.Width, middle);
            }
            using (Brush brush = new SolidBrush(arrows.Enabled ? theme.Text : Faded))
            {
                int up = (middle - size) / 2, down = middle + (arrows.Height - middle - size) / 2 + 1;
                e.Graphics.FillPolygon(brush, new Point[] { new Point(x - size, up + size), new Point(x + size, up + size), new Point(x, up) });
                e.Graphics.FillPolygon(brush, new Point[] { new Point(x - size, down), new Point(x + size, down), new Point(x, down + size) });
            }
        }

        #endregion
    }
}
