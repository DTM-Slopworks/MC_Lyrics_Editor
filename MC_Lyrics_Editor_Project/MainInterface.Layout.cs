using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using MediaCenter;
using Utility.ModifyRegistry;

namespace MC_Lyrics_Editor
{
    /*
     * Arranges the controls that MainInterface.Designer.cs creates, and colors them to match
     * Media Center's skin. Nothing has a fixed position: sizes follow the font, so text still
     * fits when Windows display scaling makes it bigger.
     */
    public partial class MainInterface
    {
        private const string OptionsKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

        private SkinTheme theme;
        private readonly SkinnedWindows windows = new SkinnedWindows();
        private Color hostBack;
        private Color hostText;

        private Label lblFileCount;
        private Label lblCustomHeading;
        private Button btnSite;
        private ToolStrip tlsSave;
        private Panel pnlTrack;
        private ContextMenuStrip ctxtPrevious;
        private ContextMenuStrip ctxtNext;

        #region Layout

        //Converts a size at 100% scaling, where the 9 point font is 16 pixels high
        private int Scaled(int pixels)
        {
            return (int)Math.Round(pixels * this.Font.Height / 16.0);
        }

        private void BuildLayout()
        {
            SuspendLayout();

            TableLayoutPanel root = Table(3);
            root.Dock = DockStyle.Fill;
            root.Padding = new Padding(Scaled(8));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Scaled(260)));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            TableLayoutPanel top = BuildTopRow();
            root.Controls.Add(top, 0, 0);
            root.SetColumnSpan(top, 3);
            root.Controls.Add(Framed(lstvFileList), 0, 1);
            root.Controls.Add(BuildEditor(), 1, 1);
            root.Controls.Add(BuildTrackPanel(), 2, 1);
            root.Controls.Add(BuildListButtons(), 0, 2);
            root.Controls.Add(BuildNavigation(), 1, 2);

            lblLastUpdated.AutoSize = true;
            lblLastUpdated.Anchor = AnchorStyles.Left;
            root.Controls.Add(lblLastUpdated, 2, 2);

            Controls.Add(root);
            root.BringToFront();
            statusBar.Dock = DockStyle.Bottom;
            AutoScrollMinSize = new Size(Scaled(1000), Scaled(480));

            SetUpFileList();
            foreach (Control scrolls in new Control[] { this, lstvFileList, txtLyricsEditor, pnlTrack })
                scrolls.HandleCreated += delegate(object sender, EventArgs e) { UseSkinnedScrollBars((Control)sender); };

            ResumeLayout(true);
        }

        private TableLayoutPanel BuildTopRow()
        {
            TableLayoutPanel row = Table(5);
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            cboPlaylists.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblFileCount = Caption("");
            lblFileCount.Anchor = AnchorStyles.Left;

            row.Controls.Add(cboPlaylists);
            row.Controls.Add(Sized(btnRefresh));
            row.Controls.Add(lblFileCount);

            FlowLayoutPanel legend = Row();
            legend.Dock = DockStyle.None;
            legend.Anchor = AnchorStyles.Left;
            foreach (Label label in new Label[] { lblHasLyrics, lblNoLyrics, lblLyricsUpdated })
            {
                label.AutoSize = true;
                legend.Controls.Add(label);
            }
            row.Controls.Add(legend);
            row.Controls.Add(Sized(btnOptions));
            return row;
        }

        private Control BuildEditor()
        {
            Panel editor = Framed(txtLyricsEditor);
            txtLyricsEditor.BorderStyle = BorderStyle.None;
            txtLyricsEditor.Font = new Font(this.Font.FontFamily, 12F);

            foreach (ToolStrip strip in new ToolStrip[] { tlsTools, tlsLyricEdit })
            {
                SetUpToolStrip(strip);
                strip.Dock = DockStyle.Top;
                strip.Padding = new Padding(Scaled(6), Scaled(5), Scaled(6), Scaled(1));
                editor.Controls.Add(strip);
            }
            toolStripSeparator1.Visible = false;
            return editor;
        }

        private Control BuildTrackPanel()
        {
            TableLayoutPanel fields = Table(2);
            fields.Dock = DockStyle.Top;
            fields.Padding = new Padding(Scaled(8), Scaled(4), Scaled(8), Scaled(8));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            AddWide(fields, Heading("Track"));
            AddField(fields, "Name", txtName, btnCopyName);
            AddField(fields, "Artist", txtArtist, btnCopyArtist);
            AddField(fields, "Album", txtAlbum, btnCopyAlbum);
            AddWide(fields, Sized(btnCopyArtistName));

            //The empty image goes last because the two must be the same size once both are set
            Size star = new Size(Scaled(20), Scaled(20));
            strRating.ImageChecked = new Bitmap(Properties.Resources.star_on, star);
            strRating.ImageEmpty = new Bitmap(Properties.Resources.star_off, star);
            strRating.Size = new Size(star.Width * strRating.MaximumStars, star.Height);
            AddWide(fields, Caption("Rating"));
            AddWide(fields, strRating);
            strRating.Anchor = AnchorStyles.Left;

            btnSite = new Button();
            btnSite.Name = "btnSite";
            btnSite.Click += new EventHandler(btnSite_Click);
            AddWide(fields, Heading("Find lyrics"));
            AddWide(fields, Sized(btnSite));
            AddWide(fields, Sized(btnSearch));

            lblCustomHeading = Heading("Custom fields");
            AddWide(fields, lblCustomHeading);
            Label[] labels = CustomLabels();
            TextBox[] boxes = CustomBoxes();
            for (int i = 0; i < boxes.Length; i++)
            {
                labels[i].AutoSize = true;
                labels[i].Tag = "caption";
                AddWide(fields, labels[i]);
                AddWide(fields, boxes[i]);
            }

            pnlTrack = Framed(fields);
            fields.Dock = DockStyle.Top;
            pnlTrack.AutoScroll = true;
            return pnlTrack;
        }

        private Control BuildListButtons()
        {
            FlowLayoutPanel row = Row();
            row.Controls.Add(Sized(btnPreview));
            row.Controls.Add(Sized(btnReturn));
            return row;
        }

        private Control BuildNavigation()
        {
            ctxtPrevious = NoSaveMenu("Previous without saving", btnPrevNoSave_Click);
            ctxtNext = NoSaveMenu("Next without saving", btnNextNoSave_Click);

            FlowLayoutPanel buttons = Row();
            buttons.Controls.Add(Sized(btnPrevious));
            buttons.Controls.Add(Sized(btnPrevNoSave));
            buttons.Controls.Add(Sized(btnNext));
            buttons.Controls.Add(Sized(btnNextNoSave));

            tlsSave = new ToolStrip();
            tlsSave.Name = "tlsSave";
            tlsSave.Items.AddRange(new ToolStripItem[] { btnReloadLyrics, btnSave });
            btnSave.Tag = "primary";
            SetUpToolStrip(tlsSave);
            tlsSave.Dock = DockStyle.None;
            tlsSave.Anchor = AnchorStyles.Right;

            TableLayoutPanel row = Table(2);
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            row.Margin = Padding.Empty;
            row.Controls.Add(buttons);
            row.Controls.Add(tlsSave);
            return row;
        }

        private ContextMenuStrip NoSaveMenu(string text, EventHandler click)
        {
            ContextMenuStrip menu = new ContextMenuStrip(components);
            menu.ShowImageMargin = false;
            menu.Items.Add(text, null, click);
            return menu;
        }

        private static TableLayoutPanel Table(int columns)
        {
            TableLayoutPanel table = new TableLayoutPanel();
            table.ColumnCount = columns;
            table.AutoSize = true;
            table.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            table.Dock = DockStyle.Fill;
            table.Margin = Padding.Empty;
            return table;
        }

        private static FlowLayoutPanel Row()
        {
            FlowLayoutPanel row = new FlowLayoutPanel();
            row.AutoSize = true;
            row.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            row.WrapContents = false;
            row.Dock = DockStyle.Fill;
            row.Margin = Padding.Empty;
            return row;
        }

        //Puts a control in a panel with a thin border
        private Panel Framed(Control content)
        {
            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.Margin = new Padding(Scaled(3));
            panel.Padding = new Padding(1);
            panel.Tag = "frame";
            panel.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (Pen pen = new Pen(theme.Border))
                    e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
            };
            panel.Resize += delegate { panel.Invalidate(); };
            content.Dock = DockStyle.Fill;
            panel.Controls.Add(content);
            return panel;
        }

        private Button Sized(Button button)
        {
            button.AutoSize = true;
            button.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            button.Padding = new Padding(Scaled(5), 0, Scaled(5), 0);
            button.FlatStyle = FlatStyle.Flat;
            button.Paint += new PaintEventHandler(Button_Paint);
            return button;
        }

        private void SetUpToolStrip(ToolStrip strip)
        {
            strip.LayoutStyle = strip == tlsSave ? ToolStripLayoutStyle.HorizontalStackWithOverflow : ToolStripLayoutStyle.Flow;
            strip.GripStyle = ToolStripGripStyle.Hidden;
            strip.AutoSize = true;
            strip.Font = this.Font;
            strip.CanOverflow = false;
            foreach (ToolStripItem item in strip.Items)
            {
                item.DisplayStyle = ToolStripItemDisplayStyle.Text;
                item.Margin = new Padding(0, 0, Scaled(4), Scaled(4));
                if (item is ToolStripSeparator)
                    continue;

                //Split buttons ignore padding, so give every button its size directly
                int width = TextRenderer.MeasureText(item.Text, strip.Font).Width + Scaled(12);
                ToolStripSplitButton split = item as ToolStripSplitButton;
                if (split != null)
                {
                    split.DropDownButtonWidth = Scaled(16);
                    width += split.DropDownButtonWidth;
                }
                item.AutoSize = false;
                item.Size = new Size(width, Scaled(24));
            }
        }

        private Label Caption(string text)
        {
            Label label = new Label();
            label.Text = text;
            label.AutoSize = true;
            label.Tag = "caption";
            return label;
        }

        private Label Heading(string text)
        {
            Label label = Caption(text);
            label.Tag = "heading";
            label.Font = new Font(this.Font, FontStyle.Bold);
            label.Margin = new Padding(Scaled(3), Scaled(10), 0, Scaled(2));
            return label;
        }

        private void AddField(TableLayoutPanel table, string name, TextBox box, Button copy)
        {
            AddWide(table, Caption(name));
            box.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            box.BorderStyle = BorderStyle.FixedSingle;
            table.Controls.Add(box);
            table.Controls.Add(Sized(copy));
        }

        private void AddWide(TableLayoutPanel table, Control control)
        {
            if (control is TextBox)
                ((TextBox)control).BorderStyle = BorderStyle.FixedSingle;
            if (!(control is Label))
                control.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            table.Controls.Add(control);
            table.SetColumnSpan(control, 2);
        }

        private Label[] CustomLabels()
        {
            return new Label[] { lblCustom1, lblCustom2, lblCustom3, lblCustom4, lblCustom5, lblCustom6 };
        }

        private TextBox[] CustomBoxes()
        {
            return new TextBox[] { txtCustom1, txtCustom2, txtCustom3, txtCustom4, txtCustom5, txtCustom6 };
        }

        private string[] CustomFields()
        {
            return new string[] { _custom1, _custom2, _custom3, _custom4, _custom5, _custom6 };
        }

        //Only shows the custom fields that are set up in Options
        private void ShowCustomFields()
        {
            Label[] labels = CustomLabels();
            TextBox[] boxes = CustomBoxes();
            string[] fields = CustomFields();
            bool any = false;

            for (int i = 0; i < fields.Length; i++)
            {
                bool used = !string.IsNullOrEmpty(fields[i]);
                labels[i].Visible = used;
                boxes[i].Visible = used;
                any |= used;
            }
            lblCustomHeading.Visible = any;
        }

        #endregion

        #region Colors

        private void ApplyTheme()
        {
            theme = SkinTheme.Read(mediaCenterReference, hostBack, hostText);

            BackColor = theme.Back;
            ForeColor = theme.Text;
            SkinRenderer renderer = new SkinRenderer(theme);
            foreach (ToolStripDropDown menu in new ToolStripDropDown[] { ctxtLyricsEdit, ctxtChooseSearch, ctxtPrevious, ctxtNext })
                menu.Renderer = renderer;
            ColorControls(this, theme.Back, renderer);
            ShowLegendColors();
            foreach (Control scrolls in new Control[] { this, lstvFileList, txtLyricsEditor, pnlTrack })
                if (scrolls.IsHandleCreated)
                    UseSkinnedScrollBars(scrolls);
            cboPlaylists.BorderColor = theme.Border;
            windows.Use(theme);
            Invalidate(true);
        }

        //Gives one of the plugin's own windows the skin's colors
        public void SkinWindow(Form form)
        {
            windows.Add(form);
        }

        private void ColorControls(Control parent, Color back, ToolStripRenderer renderer)
        {
            foreach (Control control in parent.Controls)
            {
                Color inner = "frame".Equals(control.Tag) ? theme.Surface : back;

                if (control is ToolStrip)
                {
                    control.BackColor = inner;
                    ((ToolStrip)control).Renderer = renderer;
                }
                else if (control is Button)
                {
                    Button button = (Button)control;
                    button.UseVisualStyleBackColor = false;
                    button.BackColor = button == btnSearch ? theme.Accent : theme.Button;
                    button.ForeColor = button == btnSearch ? theme.AccentText : theme.Text;
                    button.FlatAppearance.BorderColor = theme.Border;
                    button.FlatAppearance.MouseOverBackColor = SkinTheme.Mix(button.BackColor, theme.Text, 0.15);
                    button.FlatAppearance.MouseDownBackColor = SkinTheme.Mix(button.BackColor, theme.Text, 0.25);
                }
                else
                {
                    bool input = control is TextBox || control is ComboBox;
                    control.BackColor = input && control != txtLyricsEditor ? (theme.IsDark ? theme.Button : theme.Surface) : inner;
                    control.ForeColor = "caption".Equals(control.Tag) ? theme.Muted : theme.Text;
                    ColorControls(control, inner, renderer);
                }
            }
        }

        private void ShowLegendColors()
        {
            lblHasLyrics.ForeColor = _useColors ? theme.Readable(_hasLyricsColor) : theme.Muted;
            lblNoLyrics.ForeColor = _useColors ? theme.Readable(_noLyricsColor) : theme.Muted;
            lblLyricsUpdated.ForeColor = theme.Readable(_updatedLyricsColor);
        }

        //Windows works out a switched-off button's text color itself, and gets it wrong on dark skins
        private void Button_Paint(object sender, PaintEventArgs e)
        {
            Button button = (Button)sender;
            if (button.Enabled)
                return;

            e.Graphics.Clear(SkinTheme.Mix(theme.Back, theme.Text, 0.05));
            using (Pen pen = new Pen(theme.Button))
                e.Graphics.DrawRectangle(pen, 0, 0, button.Width - 1, button.Height - 1);
            TextRenderer.DrawText(e.Graphics, button.Text, button.Font, button.ClientRectangle,
                SkinTheme.Mix(theme.Back, theme.Text, 0.4),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr window, string appName, string idList);

        //Windows versions without the dark theme keep their normal scroll bars
        private void UseSkinnedScrollBars(Control control)
        {
            if (theme != null)
                SetWindowTheme(control.Handle, theme.IsDark ? "DarkMode_Explorer" : "Explorer", null);
        }

        #endregion

        #region File List Drawing

        private void SetUpFileList()
        {
            lstvFileList.BorderStyle = BorderStyle.None;
            lstvFileList.OwnerDraw = true;
            lstvFileList.DrawColumnHeader += new DrawListViewColumnHeaderEventHandler(lstvFileList_DrawColumnHeader);
            lstvFileList.DrawItem += delegate { };
            lstvFileList.DrawSubItem += new DrawListViewSubItemEventHandler(lstvFileList_DrawSubItem);
            lstvFileList.ClientSizeChanged += delegate { FillLastColumn(); };

            //A list takes its row height from its images
            ImageList rows = new ImageList(components);
            rows.ImageSize = new Size(1, Math.Min(256, Scaled(22)));
            lstvFileList.SmallImageList = rows;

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
            DrawCell(e.Graphics, e.Header.Text, e.Bounds, e.Header.DisplayIndex == 0, theme.Muted);
        }

        private void lstvFileList_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            //The first column's bounds can cover the whole row
            Rectangle cell = new Rectangle(e.Bounds.X, e.Bounds.Y, e.Header.Width, e.Bounds.Height);
            bool selected = e.Item.Selected;
            Color text = selected ? theme.AccentText : _useColors ? theme.Readable(e.SubItem.ForeColor) : theme.Text;

            using (Brush brush = new SolidBrush(selected ? theme.Accent : theme.Surface))
                e.Graphics.FillRectangle(brush, cell);

            if (e.Header.DisplayIndex == 0)
                DrawLyricsDot(e.Graphics, cell, HasLyrics(e.Item), text);
            DrawCell(e.Graphics, e.SubItem.Text, cell, e.Header.DisplayIndex == 0, text);
        }

        private void DrawCell(Graphics graphics, string text, Rectangle cell, bool leaveRoomForDot, Color color)
        {
            int left = Scaled(leaveRoomForDot ? 24 : 6);
            cell = new Rectangle(cell.X + left, cell.Y, Math.Max(0, cell.Width - left - Scaled(4)), cell.Height);
            TextRenderer.DrawText(graphics, text, lstvFileList.Font, cell, color,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
        }

        private void DrawLyricsDot(Graphics graphics, Rectangle cell, bool filled, Color color)
        {
            int size = Scaled(7);
            Rectangle dot = new Rectangle(cell.X + Scaled(9), cell.Y + (cell.Height - size) / 2, size, size);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (Pen pen = new Pen(color, Math.Max(1, Scaled(1))))
                graphics.DrawEllipse(pen, dot);
            if (filled)
                using (Brush brush = new SolidBrush(color))
                    graphics.FillEllipse(brush, dot);
            graphics.SmoothingMode = SmoothingMode.Default;
        }

        //Asked once for each row that is seen, because every question goes to Media Center
        private bool HasLyrics(ListViewItem item)
        {
            if (item.Tag == null)
                item.Tag = !string.IsNullOrEmpty(GetFile(filesReference, item.Index).Lyrics);
            return (bool)item.Tag;
        }

        #endregion

        #region Menus

        private void btnPrevMenu_Click(object sender, EventArgs e)
        {
            ctxtPrevious.Show(btnPrevNoSave, 0, btnPrevNoSave.Height);
        }

        private void btnNextMenu_Click(object sender, EventArgs e)
        {
            ctxtNext.Show(btnNextNoSave, 0, btnNextNoSave.Height);
        }

        private void btnSite_Click(object sender, EventArgs e)
        {
            if (_searchProviders.Length == 0)
                btnOptions_Click(sender, e);
            else
                ctxtChooseSearch.Show(btnSite, 0, btnSite.Height);
        }

        private void ShowSite()
        {
            if (_searchProviders.Length == 0)
                btnSite.Text = "Add a lyrics site...";
            else
                btnSite.Text = "Site: " + (currentSearchProvider == null ? "choose one" : currentSearchProvider.Name.Replace("&", "&&")) + " \u25BE";
        }

        #endregion
    }
}
