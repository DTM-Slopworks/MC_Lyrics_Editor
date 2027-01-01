using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using MediaCenter;

namespace MC_Lyrics_Editor
{
    /*
     * Scales the layout in MainInterface.Designer.cs and colors it to match Media Center's skin.
     */
    public partial class MainInterface
    {
        private SkinTheme theme;
        private readonly SkinnedWindows windows = new SkinnedWindows();
        private Color hostBack;
        private Color hostText;

        #region Layout

        private float scale = 1;

        //Converts a size in the designer, which is at 100% display scaling
        private int Scaled(int pixels)
        {
            return (int)Math.Round(pixels * scale);
        }

        //Windows' display scaling makes the text bigger, and in Media Center nothing else grows with it.
        //The layout was designed for text of 8.25 points, which is 11 pixels at 100%.
        private void ScaleLayout()
        {
            float before = scale;
            using (Graphics graphics = CreateGraphics())
                scale = Font.SizeInPoints / 8.25f * graphics.DpiY / 96;

            SuspendLayout();
            pnlMain.Dock = DockStyle.None;
            pnlMain.Scale(new SizeF(scale / before, scale / before));
            foreach (ToolStrip strip in new ToolStrip[] { tlsTools, tlsLyricEdit })
            {
                strip.Tag = SkinnedWindows.LightToolbar;
                strip.ImageScalingSize = new Size(Scaled(16), Scaled(16));
            }
            tlsTools.Padding = new Padding(0, Scaled(5), 1, 0);
            tlsLyricEdit.Padding = new Padding(Scaled(35), 0, 1, 0);
            btnRefresh.Image = ScaledImage(Properties.Resources.refresh_square24_h);
            btnOptions.Image = ScaledImage(Properties.Resources.window_options_24_h);

            //The two star images must be the same size whenever both are set
            strRating.ImageEmpty = null;
            strRating.ImageChecked = ScaledImage(Properties.Resources.star_on);
            strRating.ImageEmpty = ScaledImage(Properties.Resources.star_off);
            strRating.Size = strRating.GetPreferredSize(Size.Empty);

            //It shrinks to nothing if Windows sizes it while it is empty
            statusBar.Height = Scaled(22);

            pnlMain.Dock = DockStyle.Fill;
            //Windows adds the height of the status bar to this
            AutoScrollMinSize = new Size(Scaled(760), Scaled(548));
            ResumeLayout(true);
        }

        private Image ScaledImage(Image image)
        {
            return new Bitmap(image, Scaled(image.Width), Scaled(image.Height));
        }

        private TextBox[] CustomBoxes()
        {
            return new TextBox[] { txtCustom1, txtCustom2, txtCustom3, txtCustom4, txtCustom5, txtCustom6 };
        }

        private string[] CustomFields()
        {
            return new string[] { _custom1, _custom2, _custom3, _custom4, _custom5, _custom6 };
        }

        #endregion

        #region Colors

        private void ApplyTheme()
        {
            theme = SkinTheme.Read(mediaCenterReference, hostBack, hostText);
            windows.Use(theme);
            windows.Add(this);

            lstvFileList.BackColor = theme.Surface;
            txtLyricsEditor.BackColor = theme.Surface;
            ShowLegendColors();
            SkinRenderer renderer = new SkinRenderer(theme);
            ctxtLyricsEdit.Renderer = renderer;
            ctxtChooseSearch.Renderer = renderer;
        }

        //Gives one of the plugin's own windows the skin's colors
        public void SkinWindow(Form form)
        {
            windows.Add(form);
        }

        private void ShowLegendColors()
        {
            lblHasLyrics.ForeColor = _useColors ? theme.Readable(_hasLyricsColor) : theme.Muted;
            lblNoLyrics.ForeColor = _useColors ? theme.Readable(_noLyricsColor) : theme.Muted;
            lblLyricsUpdated.ForeColor = theme.Readable(_updatedLyricsColor);
        }

        #endregion

        #region File List Drawing

        //Windows draws the headings and the selected row in its own colors, so they are drawn here
        private void SetUpFileList()
        {
            lstvFileList.BorderStyle = BorderStyle.FixedSingle;
            lstvFileList.OwnerDraw = true;
            lstvFileList.DrawColumnHeader += new DrawListViewColumnHeaderEventHandler(lstvFileList_DrawColumnHeader);
            lstvFileList.DrawItem += delegate { };
            lstvFileList.DrawSubItem += new DrawListViewSubItemEventHandler(lstvFileList_DrawSubItem);
            lstvFileList.ClientSizeChanged += delegate { FillLastColumn(); };
            typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(lstvFileList, true, null);
        }

        //Gives the right-hand column whatever width the other one leaves
        private void FillLastColumn()
        {
            if (lstvFileList.Columns.Count != 2)
                return;

            ColumnHeader first = lstvFileList.Columns[0].DisplayIndex == 0 ? lstvFileList.Columns[0] : lstvFileList.Columns[1];
            ColumnHeader last = first == lstvFileList.Columns[0] ? lstvFileList.Columns[1] : lstvFileList.Columns[0];
            int width = Math.Max(Scaled(80), lstvFileList.ClientSize.Width - first.Width);
            if (last.Width != width)
                last.Width = width;
        }

        private void lstvFileList_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            using (Brush brush = new SolidBrush(theme.Button))
                e.Graphics.FillRectangle(brush, e.Bounds);
            using (Pen pen = new Pen(theme.Border))
                e.Graphics.DrawLine(pen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
            DrawCell(e.Graphics, e.Header.Text, e.Bounds, theme.Muted);
        }

        private void lstvFileList_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            //The first column's bounds can cover the whole row
            Rectangle cell = new Rectangle(e.Bounds.X, e.Bounds.Y, e.Header.Width, e.Bounds.Height);
            bool selected = e.Item.Selected;
            Color text = selected ? theme.AccentText : _useColors ? theme.Readable(e.SubItem.ForeColor) : theme.Text;

            using (Brush brush = new SolidBrush(selected ? theme.Accent : theme.Surface))
                e.Graphics.FillRectangle(brush, cell);

            DrawCell(e.Graphics, e.SubItem.Text, cell, text);
        }

        private void DrawCell(Graphics graphics, string text, Rectangle cell, Color color)
        {
            int left = Scaled(3);
            cell = new Rectangle(cell.X + left, cell.Y, Math.Max(0, cell.Width - left - Scaled(2)), cell.Height);
            TextRenderer.DrawText(graphics, text, lstvFileList.Font, cell, color,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
        }

        #endregion
    }
}
