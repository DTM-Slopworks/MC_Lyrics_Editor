namespace MC_Lyrics_Editor
{    
    partial class MainInterface
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose ( bool disposing )
        {
            if ( disposing && ( components != null ) )
            {
                components.Dispose ( );
            }
            base.Dispose ( disposing );
        }

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent ( )
        {
            this.components = new System.ComponentModel.Container();
            this.tmrColumns = new System.Windows.Forms.Timer(this.components);
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtAlbum = new System.Windows.Forms.TextBox();
            this.txtArtist = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnCopyArtistName = new System.Windows.Forms.Button();
            this.btnCopyName = new System.Windows.Forms.Button();
            this.btnCopyAlbum = new System.Windows.Forms.Button();
            this.btnCopyArtist = new System.Windows.Forms.Button();
            this.txtLyricsEditor = new System.Windows.Forms.TextBox();
            this.ctxtLyricsEdit = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.undoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.redoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.cutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.copyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pasteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.selectAllToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.alwaysCapitalizeThisToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblLastUpdated = new System.Windows.Forms.Label();
            this.tlsTools = new System.Windows.Forms.ToolStrip();
            this.btnAutoCorrect = new System.Windows.Forms.ToolStripButton();
            this.btnBatchCorrect = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.btnCapitalization = new System.Windows.Forms.ToolStripSplitButton();
            this.mnuSentenceCase = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTitleCase = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCapAll = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLowAll = new System.Windows.Forms.ToolStripMenuItem();
            this.btnSpacing = new System.Windows.Forms.ToolStripSplitButton();
            this.mnuRemoveAllExtraSpacing = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRemoveExtraSpacingPreserveStanzas = new System.Windows.Forms.ToolStripMenuItem();
            this.btnInstrumental = new System.Windows.Forms.ToolStripSplitButton();
            this.mnuSetThisInstrumental = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSetAllInstrumental = new System.Windows.Forms.ToolStripMenuItem();
            this.btnHeaderFooter = new System.Windows.Forms.ToolStripSplitButton();
            this.mnuInsertHeader = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuInsertFooter = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuInsertHeaderFooter = new System.Windows.Forms.ToolStripMenuItem();
            this.btnFixQuotes = new System.Windows.Forms.ToolStripButton();
            this.btnFixLineFeeds = new System.Windows.Forms.ToolStripButton();
            this.btnStripBrackets = new System.Windows.Forms.ToolStripButton();
            this.btnIncreaseIndent = new System.Windows.Forms.ToolStripButton();
            this.btnDecreaseIndent = new System.Windows.Forms.ToolStripButton();
            this.btnSpellCheck = new System.Windows.Forms.ToolStripButton();
            this.tlsLyricEdit = new System.Windows.Forms.ToolStrip();
            this.btnCut = new System.Windows.Forms.ToolStripButton();
            this.btnCopy = new System.Windows.Forms.ToolStripButton();
            this.btnPaste = new System.Windows.Forms.ToolStripButton();
            this.btnSelectAll = new System.Windows.Forms.ToolStripButton();
            this.btnClear = new System.Windows.Forms.ToolStripSplitButton();
            this.mnuClearFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuClearAll = new System.Windows.Forms.ToolStripMenuItem();
            this.btnUndo = new System.Windows.Forms.ToolStripButton();
            this.btnRedo = new System.Windows.Forms.ToolStripButton();
            this.btnReloadLyrics = new System.Windows.Forms.ToolStripButton();
            this.btnSave = new System.Windows.Forms.ToolStripButton();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.cboPlaylists = new System.Windows.Forms.ComboBox();
            this.btnPrevNoSave = new System.Windows.Forms.Button();
            this.btnNextNoSave = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnPrevious = new System.Windows.Forms.Button();
            this.lblLyricsUpdated = new System.Windows.Forms.Label();
            this.lblNoLyrics = new System.Windows.Forms.Label();
            this.lblHasLyrics = new System.Windows.Forms.Label();
            this.btnReturn = new System.Windows.Forms.Button();
            this.btnPreview = new System.Windows.Forms.Button();
            this.lstvFileList = new System.Windows.Forms.ListView();
            this.strRating = new StarRating.StarRating();
            this.lblCustom5 = new System.Windows.Forms.Label();
            this.lblCustom6 = new System.Windows.Forms.Label();
            this.txtCustom5 = new System.Windows.Forms.TextBox();
            this.txtCustom6 = new System.Windows.Forms.TextBox();
            this.txtCustom4 = new System.Windows.Forms.TextBox();
            this.txtCustom3 = new System.Windows.Forms.TextBox();
            this.txtCustom2 = new System.Windows.Forms.TextBox();
            this.txtCustom1 = new System.Windows.Forms.TextBox();
            this.lblCustom3 = new System.Windows.Forms.Label();
            this.lblCustom2 = new System.Windows.Forms.Label();
            this.lblCustom1 = new System.Windows.Forms.Label();
            this.lblCustom4 = new System.Windows.Forms.Label();
            this.btnOptions = new System.Windows.Forms.Button();
            this.statusBar = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.prgTotalProgress = new System.Windows.Forms.ToolStripProgressBar();
            this.SpellChecker = new NetSpell.SpellChecker.Spelling(this.components);
            this.SpellCheckingDictionary = new NetSpell.SpellChecker.Dictionary.WordDictionary(this.components);
            this.ctxtChooseSearch = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tltpLyricsEditor = new System.Windows.Forms.ToolTip(this.components);
            this.ctxtLyricsEdit.SuspendLayout();
            this.tlsTools.SuspendLayout();
            this.tlsLyricEdit.SuspendLayout();
            this.statusBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // tmrColumns
            // 
            this.tmrColumns.Tick += new System.EventHandler(this.tmrColumns_Tick);
            // 
            // txtName
            // 
            this.txtName.Name = "txtName";
            this.txtName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtName_KeyPress);
            // 
            // txtAlbum
            // 
            this.txtAlbum.Name = "txtAlbum";
            this.txtAlbum.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAlbum_KeyPress);
            // 
            // txtArtist
            // 
            this.txtArtist.Name = "txtArtist";
            this.txtArtist.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtArtist_KeyPress);
            // 
            // btnSearch
            // 
            this.btnSearch.Enabled = false;
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Text = "Search";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            this.btnSearch.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnSearch_MouseDown);
            // 
            // btnCopyArtistName
            // 
            this.btnCopyArtistName.Enabled = false;
            this.btnCopyArtistName.Name = "btnCopyArtistName";
            this.btnCopyArtistName.Click += new System.EventHandler(this.btnCopyArtistName_Click);
            // 
            // btnCopyName
            // 
            this.btnCopyName.Enabled = false;
            this.btnCopyName.Name = "btnCopyName";
            this.btnCopyName.Text = "Copy";
            this.btnCopyName.Click += new System.EventHandler(this.btnCopyName_Click);
            // 
            // btnCopyAlbum
            // 
            this.btnCopyAlbum.Enabled = false;
            this.btnCopyAlbum.Name = "btnCopyAlbum";
            this.btnCopyAlbum.Text = "Copy";
            this.btnCopyAlbum.Click += new System.EventHandler(this.btnCopyAlbum_Click);
            // 
            // btnCopyArtist
            // 
            this.btnCopyArtist.Enabled = false;
            this.btnCopyArtist.Name = "btnCopyArtist";
            this.btnCopyArtist.Text = "Copy";
            this.btnCopyArtist.Click += new System.EventHandler(this.btnCopyArtist_Click);
            // 
            // txtLyricsEditor
            // 
            this.txtLyricsEditor.ContextMenuStrip = this.ctxtLyricsEdit;
            this.txtLyricsEditor.Multiline = true;
            this.txtLyricsEditor.Name = "txtLyricsEditor";
            this.txtLyricsEditor.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtLyricsEditor.WordWrap = false;
            this.txtLyricsEditor.Click += new System.EventHandler(this.txtLyricsEditor_Click);
            this.txtLyricsEditor.TextChanged += new System.EventHandler(this.txtLyricsEditor_TextChanged);
            this.txtLyricsEditor.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtLyricsEditor_KeyUp);
            this.txtLyricsEditor.MouseUp += new System.Windows.Forms.MouseEventHandler(this.txtLyricsEditor_MouseUp);
            // 
            // ctxtLyricsEdit
            // 
            this.ctxtLyricsEdit.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.undoToolStripMenuItem,
            this.redoToolStripMenuItem,
            this.toolStripSeparator2,
            this.cutToolStripMenuItem,
            this.copyToolStripMenuItem,
            this.pasteToolStripMenuItem,
            this.deleteToolStripMenuItem,
            this.toolStripSeparator3,
            this.selectAllToolStripMenuItem,
            this.toolStripSeparator4,
            this.alwaysCapitalizeThisToolStripMenuItem});
            this.ctxtLyricsEdit.Name = "ctxtLyricsEdit";
            this.ctxtLyricsEdit.ShowImageMargin = false;
            this.ctxtLyricsEdit.Size = new System.Drawing.Size(175, 198);
            this.ctxtLyricsEdit.Opening += new System.ComponentModel.CancelEventHandler(this.ctxtLyricsEdit_Opening);
            // 
            // undoToolStripMenuItem
            // 
            this.undoToolStripMenuItem.Enabled = false;
            this.undoToolStripMenuItem.Name = "undoToolStripMenuItem";
            this.undoToolStripMenuItem.Size = new System.Drawing.Size(174, 22);
            this.undoToolStripMenuItem.Text = "Undo";
            this.undoToolStripMenuItem.Click += new System.EventHandler(this.undoToolStripMenuItem_Click);
            // 
            // redoToolStripMenuItem
            // 
            this.redoToolStripMenuItem.Enabled = false;
            this.redoToolStripMenuItem.Name = "redoToolStripMenuItem";
            this.redoToolStripMenuItem.Size = new System.Drawing.Size(174, 22);
            this.redoToolStripMenuItem.Text = "Redo";
            this.redoToolStripMenuItem.Click += new System.EventHandler(this.redoToolStripMenuItem_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(171, 6);
            // 
            // cutToolStripMenuItem
            // 
            this.cutToolStripMenuItem.Enabled = false;
            this.cutToolStripMenuItem.Name = "cutToolStripMenuItem";
            this.cutToolStripMenuItem.Size = new System.Drawing.Size(174, 22);
            this.cutToolStripMenuItem.Text = "Cut";
            this.cutToolStripMenuItem.Click += new System.EventHandler(this.cutToolStripMenuItem_Click);
            // 
            // copyToolStripMenuItem
            // 
            this.copyToolStripMenuItem.Enabled = false;
            this.copyToolStripMenuItem.Name = "copyToolStripMenuItem";
            this.copyToolStripMenuItem.Size = new System.Drawing.Size(174, 22);
            this.copyToolStripMenuItem.Text = "Copy";
            this.copyToolStripMenuItem.Click += new System.EventHandler(this.copyToolStripMenuItem_Click);
            // 
            // pasteToolStripMenuItem
            // 
            this.pasteToolStripMenuItem.Enabled = false;
            this.pasteToolStripMenuItem.Name = "pasteToolStripMenuItem";
            this.pasteToolStripMenuItem.Size = new System.Drawing.Size(174, 22);
            this.pasteToolStripMenuItem.Text = "Paste";
            this.pasteToolStripMenuItem.Click += new System.EventHandler(this.pasteToolStripMenuItem_Click);
            // 
            // deleteToolStripMenuItem
            // 
            this.deleteToolStripMenuItem.Enabled = false;
            this.deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            this.deleteToolStripMenuItem.Size = new System.Drawing.Size(174, 22);
            this.deleteToolStripMenuItem.Text = "Delete";
            this.deleteToolStripMenuItem.Click += new System.EventHandler(this.deleteToolStripMenuItem_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(171, 6);
            // 
            // selectAllToolStripMenuItem
            // 
            this.selectAllToolStripMenuItem.Enabled = false;
            this.selectAllToolStripMenuItem.Name = "selectAllToolStripMenuItem";
            this.selectAllToolStripMenuItem.Size = new System.Drawing.Size(174, 22);
            this.selectAllToolStripMenuItem.Text = "Select All";
            this.selectAllToolStripMenuItem.Click += new System.EventHandler(this.selectAllToolStripMenuItem_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(171, 6);
            // 
            // alwaysCapitalizeThisToolStripMenuItem
            // 
            this.alwaysCapitalizeThisToolStripMenuItem.Enabled = false;
            this.alwaysCapitalizeThisToolStripMenuItem.Name = "alwaysCapitalizeThisToolStripMenuItem";
            this.alwaysCapitalizeThisToolStripMenuItem.Size = new System.Drawing.Size(174, 22);
            this.alwaysCapitalizeThisToolStripMenuItem.Text = "Always Capitalize This...";
            this.alwaysCapitalizeThisToolStripMenuItem.Click += new System.EventHandler(this.alwaysCapitalizeThisToolStripMenuItem_Click);
            // 
            // lblLastUpdated
            // 
            this.lblLastUpdated.Name = "lblLastUpdated";
            this.lblLastUpdated.Text = "Last Updated: ";
            this.lblLastUpdated.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tlsTools
            // 
            this.tlsTools.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnAutoCorrect,
            this.btnBatchCorrect,
            this.toolStripSeparator1,
            this.btnCapitalization,
            this.btnSpacing,
            this.btnInstrumental,
            this.btnHeaderFooter,
            this.btnFixQuotes,
            this.btnFixLineFeeds,
            this.btnStripBrackets,
            this.btnIncreaseIndent,
            this.btnDecreaseIndent,
            this.btnSpellCheck});
            this.tlsTools.Name = "tlsTools";
            this.tlsTools.Padding = new System.Windows.Forms.Padding(0, 5, 1, 0);
            this.tlsTools.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.tlsTools.Text = "Tools";
            // 
            // btnAutoCorrect
            // 
            this.btnAutoCorrect.Enabled = false;
            this.btnAutoCorrect.Image = global::MC_Lyrics_Editor.Properties.Resources.auto_correct24_h;
            this.btnAutoCorrect.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAutoCorrect.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnAutoCorrect.Name = "btnAutoCorrect";
            this.btnAutoCorrect.Tag = "Auto Fix";
            this.btnAutoCorrect.Text = "Auto correct";
            this.btnAutoCorrect.ToolTipText = "Fixes lyrics using AutoCorrect settings";
            this.btnAutoCorrect.Click += new System.EventHandler(this.btnAutoCorrect_Click);
            // 
            // btnBatchCorrect
            // 
            this.btnBatchCorrect.Enabled = false;
            this.btnBatchCorrect.Image = global::MC_Lyrics_Editor.Properties.Resources.lightning_bolt_24_h;
            this.btnBatchCorrect.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBatchCorrect.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnBatchCorrect.Name = "btnBatchCorrect";
            this.btnBatchCorrect.Text = "Auto correct all";
            this.btnBatchCorrect.ToolTipText = "Fix all lyrics in the list using AutoCorrect settings";
            this.btnBatchCorrect.Click += new System.EventHandler(this.btnBatchCorrect_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(30, 6);
            // 
            // btnCapitalization
            // 
            this.btnCapitalization.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuSentenceCase,
            this.mnuTitleCase,
            this.mnuCapAll,
            this.mnuLowAll});
            this.btnCapitalization.Enabled = false;
            this.btnCapitalization.Image = global::MC_Lyrics_Editor.Properties.Resources.sentence_case;
            this.btnCapitalization.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCapitalization.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnCapitalization.Name = "btnCapitalization";
            this.btnCapitalization.Text = "Capitals";
            this.btnCapitalization.ButtonClick += new System.EventHandler(this.btnCapitalization_ButtonClick);
            // 
            // mnuSentenceCase
            // 
            this.mnuSentenceCase.Image = global::MC_Lyrics_Editor.Properties.Resources.sentence_case;
            this.mnuSentenceCase.Name = "mnuSentenceCase";
            this.mnuSentenceCase.Size = new System.Drawing.Size(160, 22);
            this.mnuSentenceCase.Text = "Sentence case";
            this.mnuSentenceCase.Click += new System.EventHandler(this.mnuSentenceCase_Click);
            // 
            // mnuTitleCase
            // 
            this.mnuTitleCase.Image = global::MC_Lyrics_Editor.Properties.Resources.title_case;
            this.mnuTitleCase.Name = "mnuTitleCase";
            this.mnuTitleCase.Size = new System.Drawing.Size(160, 22);
            this.mnuTitleCase.Text = "Title Case";
            this.mnuTitleCase.Click += new System.EventHandler(this.mnuTitleCase_Click);
            // 
            // mnuCapAll
            // 
            this.mnuCapAll.Image = global::MC_Lyrics_Editor.Properties.Resources.all_uppercase;
            this.mnuCapAll.Name = "mnuCapAll";
            this.mnuCapAll.Size = new System.Drawing.Size(160, 22);
            this.mnuCapAll.Text = "ALL UPPERCASE";
            this.mnuCapAll.Click += new System.EventHandler(this.mnuCapAll_Click);
            // 
            // mnuLowAll
            // 
            this.mnuLowAll.Image = global::MC_Lyrics_Editor.Properties.Resources.all_lowercase;
            this.mnuLowAll.Name = "mnuLowAll";
            this.mnuLowAll.Size = new System.Drawing.Size(160, 22);
            this.mnuLowAll.Text = "all lowercase";
            this.mnuLowAll.Click += new System.EventHandler(this.mnuLowAll_Click);
            // 
            // btnSpacing
            // 
            this.btnSpacing.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuRemoveAllExtraSpacing,
            this.mnuRemoveExtraSpacingPreserveStanzas});
            this.btnSpacing.Enabled = false;
            this.btnSpacing.Image = global::MC_Lyrics_Editor.Properties.Resources.line_spacing24_h;
            this.btnSpacing.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSpacing.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnSpacing.Name = "btnSpacing";
            this.btnSpacing.Text = "Spacing";
            this.btnSpacing.ButtonClick += new System.EventHandler(this.btnSpacing_ButtonClick);
            // 
            // mnuRemoveAllExtraSpacing
            // 
            this.mnuRemoveAllExtraSpacing.Image = global::MC_Lyrics_Editor.Properties.Resources.line_spacing24_h;
            this.mnuRemoveAllExtraSpacing.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.mnuRemoveAllExtraSpacing.Name = "mnuRemoveAllExtraSpacing";
            this.mnuRemoveAllExtraSpacing.Size = new System.Drawing.Size(273, 22);
            this.mnuRemoveAllExtraSpacing.Text = "Remove All Extra Spacing";
            this.mnuRemoveAllExtraSpacing.ToolTipText = "Removes all extra spacing";
            this.mnuRemoveAllExtraSpacing.Click += new System.EventHandler(this.mnuRemoveAllExtraSpacing_Click);
            // 
            // mnuRemoveExtraSpacingPreserveStanzas
            // 
            this.mnuRemoveExtraSpacingPreserveStanzas.Image = global::MC_Lyrics_Editor.Properties.Resources.horizontal_line24_h;
            this.mnuRemoveExtraSpacingPreserveStanzas.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.mnuRemoveExtraSpacingPreserveStanzas.Name = "mnuRemoveExtraSpacingPreserveStanzas";
            this.mnuRemoveExtraSpacingPreserveStanzas.Size = new System.Drawing.Size(273, 22);
            this.mnuRemoveExtraSpacingPreserveStanzas.Text = "Remove Extra Spacing (Leave Stanzas)";
            this.mnuRemoveExtraSpacingPreserveStanzas.ToolTipText = "Removes all extra spacing but leaves stanzas intact";
            this.mnuRemoveExtraSpacingPreserveStanzas.Click += new System.EventHandler(this.mnuRemoveExtraSpacingPreserveStanzas_Click);
            // 
            // btnInstrumental
            // 
            this.btnInstrumental.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuSetThisInstrumental,
            this.mnuSetAllInstrumental});
            this.btnInstrumental.Enabled = false;
            this.btnInstrumental.Image = global::MC_Lyrics_Editor.Properties.Resources.sound_note24_h;
            this.btnInstrumental.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInstrumental.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnInstrumental.Name = "btnInstrumental";
            this.btnInstrumental.Tag = "Instrumental";
            this.btnInstrumental.Text = "Instrumental";
            this.btnInstrumental.ToolTipText = "Sets lyrics To \"[Instrumental]\"";
            this.btnInstrumental.ButtonClick += new System.EventHandler(this.btnInstrumental_ButtonClick);
            // 
            // mnuSetThisInstrumental
            // 
            this.mnuSetThisInstrumental.Image = global::MC_Lyrics_Editor.Properties.Resources.sound_note24_h;
            this.mnuSetThisInstrumental.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.mnuSetThisInstrumental.Name = "mnuSetThisInstrumental";
            this.mnuSetThisInstrumental.Size = new System.Drawing.Size(197, 22);
            this.mnuSetThisInstrumental.Text = "Set this file to ";
            this.mnuSetThisInstrumental.Click += new System.EventHandler(this.mnuSetThisInstrumental_Click);
            // 
            // mnuSetAllInstrumental
            // 
            this.mnuSetAllInstrumental.Image = global::MC_Lyrics_Editor.Properties.Resources.soundnote_double24_h;
            this.mnuSetAllInstrumental.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.mnuSetAllInstrumental.Name = "mnuSetAllInstrumental";
            this.mnuSetAllInstrumental.Size = new System.Drawing.Size(197, 22);
            this.mnuSetAllInstrumental.Text = "Set all files in the list to ";
            this.mnuSetAllInstrumental.Click += new System.EventHandler(this.mnuSetAllInstrumental_Click);
            // 
            // btnHeaderFooter
            // 
            this.btnHeaderFooter.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuInsertHeader,
            this.mnuInsertFooter,
            this.mnuInsertHeaderFooter});
            this.btnHeaderFooter.Enabled = false;
            this.btnHeaderFooter.Image = global::MC_Lyrics_Editor.Properties.Resources.header_footer24_h;
            this.btnHeaderFooter.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHeaderFooter.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnHeaderFooter.Name = "btnHeaderFooter";
            this.btnHeaderFooter.Text = "Header / footer";
            this.btnHeaderFooter.ButtonClick += new System.EventHandler(this.btnHeaderFooter_ButtonClick);
            // 
            // mnuInsertHeader
            // 
            this.mnuInsertHeader.Image = global::MC_Lyrics_Editor.Properties.Resources.header24_h;
            this.mnuInsertHeader.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.mnuInsertHeader.Name = "mnuInsertHeader";
            this.mnuInsertHeader.Size = new System.Drawing.Size(204, 22);
            this.mnuInsertHeader.Text = "Insert Header";
            this.mnuInsertHeader.ToolTipText = "Inserts header";
            this.mnuInsertHeader.Click += new System.EventHandler(this.mnuInsertHeader_Click);
            // 
            // mnuInsertFooter
            // 
            this.mnuInsertFooter.Image = global::MC_Lyrics_Editor.Properties.Resources.footer24_h;
            this.mnuInsertFooter.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.mnuInsertFooter.Name = "mnuInsertFooter";
            this.mnuInsertFooter.Size = new System.Drawing.Size(204, 22);
            this.mnuInsertFooter.Text = "Insert Footer";
            this.mnuInsertFooter.ToolTipText = "Inserts footer";
            this.mnuInsertFooter.Click += new System.EventHandler(this.mnuInsertFooter_Click);
            // 
            // mnuInsertHeaderFooter
            // 
            this.mnuInsertHeaderFooter.Image = global::MC_Lyrics_Editor.Properties.Resources.header_footer24_h;
            this.mnuInsertHeaderFooter.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.mnuInsertHeaderFooter.Name = "mnuInsertHeaderFooter";
            this.mnuInsertHeaderFooter.Size = new System.Drawing.Size(204, 22);
            this.mnuInsertHeaderFooter.Text = "Insert Header and Footer";
            this.mnuInsertHeaderFooter.ToolTipText = "Inserts header and footer";
            this.mnuInsertHeaderFooter.Click += new System.EventHandler(this.mnuInsertHeaderFooter_Click);
            // 
            // btnFixQuotes
            // 
            this.btnFixQuotes.Enabled = false;
            this.btnFixQuotes.Image = global::MC_Lyrics_Editor.Properties.Resources.font_ascii_char148_24_h;
            this.btnFixQuotes.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFixQuotes.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnFixQuotes.Name = "btnFixQuotes";
            this.btnFixQuotes.Text = "Quotes";
            this.btnFixQuotes.ToolTipText = "Fixes Quotes";
            this.btnFixQuotes.Click += new System.EventHandler(this.btnFixQuotes_Click);
            // 
            // btnFixLineFeeds
            // 
            this.btnFixLineFeeds.Enabled = false;
            this.btnFixLineFeeds.Image = global::MC_Lyrics_Editor.Properties.Resources.wizard24_h;
            this.btnFixLineFeeds.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFixLineFeeds.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnFixLineFeeds.Name = "btnFixLineFeeds";
            this.btnFixLineFeeds.Text = "Line breaks";
            this.btnFixLineFeeds.ToolTipText = "Fixes line feeds";
            this.btnFixLineFeeds.Click += new System.EventHandler(this.btnFixLineFeeds_Click);
            // 
            // btnStripBrackets
            // 
            this.btnStripBrackets.Enabled = false;
            this.btnStripBrackets.Image = global::MC_Lyrics_Editor.Properties.Resources.brackets;
            this.btnStripBrackets.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStripBrackets.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnStripBrackets.Name = "btnStripBrackets";
            this.btnStripBrackets.Text = "Brackets";
            this.btnStripBrackets.Click += new System.EventHandler(this.btnStripBrackets_Click);
            // 
            // btnIncreaseIndent
            // 
            this.btnIncreaseIndent.Enabled = false;
            this.btnIncreaseIndent.Image = global::MC_Lyrics_Editor.Properties.Resources.increase_indent24_h;
            this.btnIncreaseIndent.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnIncreaseIndent.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnIncreaseIndent.Name = "btnIncreaseIndent";
            this.btnIncreaseIndent.Text = "Indent +";
            this.btnIncreaseIndent.ToolTipText = "Increases indentation";
            this.btnIncreaseIndent.Click += new System.EventHandler(this.btnIncreaseIndent_Click);
            // 
            // btnDecreaseIndent
            // 
            this.btnDecreaseIndent.Enabled = false;
            this.btnDecreaseIndent.Image = global::MC_Lyrics_Editor.Properties.Resources.decrease_indent24_h;
            this.btnDecreaseIndent.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDecreaseIndent.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnDecreaseIndent.Name = "btnDecreaseIndent";
            this.btnDecreaseIndent.Text = "Indent -";
            this.btnDecreaseIndent.ToolTipText = "Decreases indentation";
            this.btnDecreaseIndent.Click += new System.EventHandler(this.btnDecreaseIndent_Click);
            // 
            // btnSpellCheck
            // 
            this.btnSpellCheck.Enabled = false;
            this.btnSpellCheck.Image = global::MC_Lyrics_Editor.Properties.Resources.spell_check24_h;
            this.btnSpellCheck.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSpellCheck.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnSpellCheck.Name = "btnSpellCheck";
            this.btnSpellCheck.Text = "Spelling";
            this.btnSpellCheck.ToolTipText = "Checks spelling";
            this.btnSpellCheck.Click += new System.EventHandler(this.btnSpellCheck_Click);
            // 
            // tlsLyricEdit
            // 
            this.tlsLyricEdit.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnCut,
            this.btnCopy,
            this.btnPaste,
            this.btnSelectAll,
            this.btnClear,
            this.btnUndo,
            this.btnRedo});
            this.tlsLyricEdit.Name = "tlsLyricEdit";
            this.tlsLyricEdit.Padding = new System.Windows.Forms.Padding(35, 0, 1, 0);
            this.tlsLyricEdit.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.tlsLyricEdit.Text = "Toolbar";
            // 
            // btnCut
            // 
            this.btnCut.Enabled = false;
            this.btnCut.Image = global::MC_Lyrics_Editor.Properties.Resources.cut_clipboard_24_h;
            this.btnCut.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnCut.Name = "btnCut";
            this.btnCut.Click += new System.EventHandler(this.cutToolStripMenuItem_Click);
            this.btnCut.Text = "Cut";
            // 
            // btnCopy
            // 
            this.btnCopy.Enabled = false;
            this.btnCopy.Image = global::MC_Lyrics_Editor.Properties.Resources.copy_clipboard_24_h;
            this.btnCopy.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Text = "Copy";
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);
            // 
            // btnPaste
            // 
            this.btnPaste.Enabled = false;
            this.btnPaste.Image = global::MC_Lyrics_Editor.Properties.Resources.paste_clipboard_24_h;
            this.btnPaste.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnPaste.Name = "btnPaste";
            this.btnPaste.Text = "Paste";
            this.btnPaste.Click += new System.EventHandler(this.btnPaste_Click);
            // 
            // btnSelectAll
            // 
            this.btnSelectAll.Enabled = false;
            this.btnSelectAll.Image = global::MC_Lyrics_Editor.Properties.Resources.select_alltext24_h;
            this.btnSelectAll.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnSelectAll.Name = "btnSelectAll";
            this.btnSelectAll.Text = "Select all";
            this.btnSelectAll.Click += new System.EventHandler(this.btnSelectAll_Click);
            // 
            // btnClear
            // 
            this.btnClear.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuClearFile,
            this.mnuClearAll});
            this.btnClear.Enabled = false;
            this.btnClear.Image = global::MC_Lyrics_Editor.Properties.Resources.delete_x_24_h;
            this.btnClear.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnClear.Name = "btnClear";
            this.btnClear.Text = "Clear";
            this.btnClear.ButtonClick += new System.EventHandler(this.btnClear_ButtonClick);
            // 
            // mnuClearFile
            // 
            this.mnuClearFile.Image = global::MC_Lyrics_Editor.Properties.Resources.delete_x_24_h;
            this.mnuClearFile.Name = "mnuClearFile";
            this.mnuClearFile.Size = new System.Drawing.Size(239, 22);
            this.mnuClearFile.Text = "Clear lyrics for this file only";
            this.mnuClearFile.Click += new System.EventHandler(this.mnuClearFile_Click);
            // 
            // mnuClearAll
            // 
            this.mnuClearAll.Image = global::MC_Lyrics_Editor.Properties.Resources.delete_x_24_h;
            this.mnuClearAll.Name = "mnuClearAll";
            this.mnuClearAll.Size = new System.Drawing.Size(239, 22);
            this.mnuClearAll.Text = "Clear lyrics for all files in the list";
            this.mnuClearAll.Click += new System.EventHandler(this.mnuClearAll_Click);
            // 
            // btnUndo
            // 
            this.btnUndo.Enabled = false;
            this.btnUndo.Image = global::MC_Lyrics_Editor.Properties.Resources.undo_24_h;
            this.btnUndo.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnUndo.Name = "btnUndo";
            this.btnUndo.Text = "Undo";
            this.btnUndo.Click += new System.EventHandler(this.btnUndo_Click);
            // 
            // btnRedo
            // 
            this.btnRedo.Enabled = false;
            this.btnRedo.Image = global::MC_Lyrics_Editor.Properties.Resources.redo_24_h;
            this.btnRedo.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnRedo.Name = "btnRedo";
            this.btnRedo.Text = "Redo";
            this.btnRedo.Click += new System.EventHandler(this.btnRedo_Click);
            // 
            // btnReloadLyrics
            // 
            this.btnReloadLyrics.Enabled = false;
            this.btnReloadLyrics.Image = global::MC_Lyrics_Editor.Properties.Resources.reset24_h;
            this.btnReloadLyrics.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnReloadLyrics.Name = "btnReloadLyrics";
            this.btnReloadLyrics.Text = "Reload from file";
            this.btnReloadLyrics.Click += new System.EventHandler(this.btnReloadLyrics_Click);
            // 
            // btnSave
            // 
            this.btnSave.Enabled = false;
            this.btnSave.Image = global::MC_Lyrics_Editor.Properties.Resources.save24_h;
            this.btnSave.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnSave.Name = "btnSave";
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // cboPlaylists
            // 
            this.cboPlaylists.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPlaylists.FormattingEnabled = true;
            this.cboPlaylists.MaxDropDownItems = 16;
            this.cboPlaylists.Name = "cboPlaylists";
            this.cboPlaylists.SelectedIndexChanged += new System.EventHandler(this.cboPlaylists_SelectedIndexChanged);
            // 
            // btnPrevNoSave
            // 
            this.btnPrevNoSave.Enabled = false;
            this.btnPrevNoSave.Name = "btnPrevNoSave";
            this.btnPrevNoSave.Text = "\u25BE";
            this.btnPrevNoSave.Click += new System.EventHandler(this.btnPrevMenu_Click);
            // 
            // btnNextNoSave
            // 
            this.btnNextNoSave.Enabled = false;
            this.btnNextNoSave.Name = "btnNextNoSave";
            this.btnNextNoSave.Text = "\u25BE";
            this.btnNextNoSave.Click += new System.EventHandler(this.btnNextMenu_Click);
            // 
            // btnNext
            // 
            this.btnNext.Enabled = false;
            this.btnNext.Name = "btnNext";
            this.btnNext.Text = "Next \u203A";
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnPrevious
            // 
            this.btnPrevious.Enabled = false;
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Text = "\u2039 Previous";
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            // 
            // lblLyricsUpdated
            // 
            this.lblLyricsUpdated.Name = "lblLyricsUpdated";
            this.lblLyricsUpdated.Text = "Lyrics updated";
            // 
            // lblNoLyrics
            // 
            this.lblNoLyrics.Name = "lblNoLyrics";
            this.lblNoLyrics.Text = "\u25CB No lyrics";
            // 
            // lblHasLyrics
            // 
            this.lblHasLyrics.Name = "lblHasLyrics";
            this.lblHasLyrics.Text = "\u25CF Has lyrics";
            // 
            // btnReturn
            // 
            this.btnReturn.Enabled = false;
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Text = "Return to Playing Now";
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            // 
            // btnPreview
            // 
            this.btnPreview.Enabled = false;
            this.btnPreview.Name = "btnPreview";
            this.btnPreview.Text = "Preview track";
            this.btnPreview.Click += new System.EventHandler(this.btnPreview_Click);
            // 
            // lstvFileList
            // 
            this.lstvFileList.AllowColumnReorder = true;
            this.lstvFileList.FullRowSelect = true;
            this.lstvFileList.HideSelection = false;
            this.lstvFileList.MultiSelect = false;
            this.lstvFileList.Name = "lstvFileList";
            this.lstvFileList.ShowItemToolTips = true;
            this.lstvFileList.UseCompatibleStateImageBehavior = false;
            this.lstvFileList.View = System.Windows.Forms.View.Details;
            this.lstvFileList.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.lstvFileList_ColumnClick);
            this.lstvFileList.ColumnReordered += new System.Windows.Forms.ColumnReorderedEventHandler(this.lstvFileList_ColumnReordered);
            this.lstvFileList.ColumnWidthChanged += new System.Windows.Forms.ColumnWidthChangedEventHandler(this.lstvFileList_ColumnWidthChanged);
            this.lstvFileList.SelectedIndexChanged += new System.EventHandler(this.lstvFileList_SelectedIndexChanged);
            // 
            // strRating
            // 
            this.strRating.Enabled = false;
            this.strRating.MaximumStars = 5;
            this.strRating.Name = "strRating";
            this.strRating.Stars = 0;
            this.strRating.MouseClick += new System.Windows.Forms.MouseEventHandler(this.strRating_MouseClick);
            // 
            // lblCustom5
            // 
            this.lblCustom5.Enabled = false;
            this.lblCustom5.Name = "lblCustom5";
            this.lblCustom5.Text = "Custom 5";
            // 
            // lblCustom6
            // 
            this.lblCustom6.Enabled = false;
            this.lblCustom6.Name = "lblCustom6";
            this.lblCustom6.Text = "Custom 6";
            // 
            // txtCustom5
            // 
            this.txtCustom5.Enabled = false;
            this.txtCustom5.Name = "txtCustom5";
            this.txtCustom5.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCustom5_KeyPress);
            // 
            // txtCustom6
            // 
            this.txtCustom6.Enabled = false;
            this.txtCustom6.Name = "txtCustom6";
            this.txtCustom6.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCustom6_KeyPress);
            // 
            // txtCustom4
            // 
            this.txtCustom4.Enabled = false;
            this.txtCustom4.Name = "txtCustom4";
            this.txtCustom4.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCustom4_KeyPress);
            // 
            // txtCustom3
            // 
            this.txtCustom3.Enabled = false;
            this.txtCustom3.Name = "txtCustom3";
            this.txtCustom3.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCustom3_KeyPress);
            // 
            // txtCustom2
            // 
            this.txtCustom2.Enabled = false;
            this.txtCustom2.Name = "txtCustom2";
            this.txtCustom2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCustom2_KeyPress);
            // 
            // txtCustom1
            // 
            this.txtCustom1.Enabled = false;
            this.txtCustom1.Name = "txtCustom1";
            this.txtCustom1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCustom1_KeyPress);
            // 
            // lblCustom3
            // 
            this.lblCustom3.Enabled = false;
            this.lblCustom3.Name = "lblCustom3";
            this.lblCustom3.Text = "Custom 3";
            // 
            // lblCustom2
            // 
            this.lblCustom2.Enabled = false;
            this.lblCustom2.Name = "lblCustom2";
            this.lblCustom2.Text = "Custom 2";
            // 
            // lblCustom1
            // 
            this.lblCustom1.Enabled = false;
            this.lblCustom1.Name = "lblCustom1";
            this.lblCustom1.Text = "Custom 1";
            // 
            // lblCustom4
            // 
            this.lblCustom4.Enabled = false;
            this.lblCustom4.Name = "lblCustom4";
            this.lblCustom4.Text = "Custom 4";
            // 
            // btnOptions
            // 
            this.btnOptions.Name = "btnOptions";
            this.btnOptions.Text = "Options";
            this.btnOptions.Click += new System.EventHandler(this.btnOptions_Click);
            // 
            // statusBar
            // 
            this.statusBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus,
            this.prgTotalProgress});
            this.statusBar.Name = "statusBar";
            this.statusBar.SizingGrip = false;
            // 
            // lblStatus
            // 
            this.lblStatus.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(745, 17);
            this.lblStatus.Spring = true;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // prgTotalProgress
            // 
            this.prgTotalProgress.Name = "prgTotalProgress";
            this.prgTotalProgress.Size = new System.Drawing.Size(200, 16);
            this.prgTotalProgress.Visible = false;
            // 
            // SpellChecker
            // 
            this.SpellChecker.Dictionary = this.SpellCheckingDictionary;
            this.SpellChecker.DeletedWord += new NetSpell.SpellChecker.Spelling.DeletedWordEventHandler(this.SpellChecker_DeletedWord);
            this.SpellChecker.ReplacedWord += new NetSpell.SpellChecker.Spelling.ReplacedWordEventHandler(this.SpellChecker_ReplacedWord);
            // 
            // ctxtChooseSearch
            // 
            this.ctxtChooseSearch.Name = "ctxtChooseSearch";
            this.ctxtChooseSearch.ShowImageMargin = false;
            this.ctxtChooseSearch.Size = new System.Drawing.Size(36, 4);
            this.ctxtChooseSearch.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.ctxtChooseSearch_ItemClicked);
            // 
            // MainInterface
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoScroll = true;
            this.Controls.Add(this.statusBar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "MainInterface";
            this.Size = new System.Drawing.Size(760, 570);
            this.VisibleChanged += new System.EventHandler(this.MainInterface_VisibleChanged);
            this.ctxtLyricsEdit.ResumeLayout(false);
            this.tlsTools.ResumeLayout(false);
            this.tlsTools.PerformLayout();
            this.tlsLyricEdit.ResumeLayout(false);
            this.tlsLyricEdit.PerformLayout();
            this.statusBar.ResumeLayout(false);
            this.statusBar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer tmrColumns;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtAlbum;
        private System.Windows.Forms.TextBox txtArtist;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnCopyArtistName;
        private System.Windows.Forms.Button btnCopyName;
        private System.Windows.Forms.Button btnCopyAlbum;
        private System.Windows.Forms.Button btnCopyArtist;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.ComboBox cboPlaylists;
        private System.Windows.Forms.Button btnNextNoSave;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnPrevious;
        public System.Windows.Forms.ListView lstvFileList;
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.Button btnPreview;
        private System.Windows.Forms.ToolStrip tlsLyricEdit;
        public System.Windows.Forms.ToolStripButton btnCopy;
        private System.Windows.Forms.ToolStripButton btnPaste;
        private System.Windows.Forms.ToolStripButton btnSelectAll;
        private System.Windows.Forms.ToolStripButton btnReloadLyrics;
        private System.Windows.Forms.ToolStrip tlsTools;
        private System.Windows.Forms.ToolStripButton btnAutoCorrect;
        private System.Windows.Forms.ToolStripButton btnBatchCorrect;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton btnFixLineFeeds;
        private System.Windows.Forms.ToolStripButton btnIncreaseIndent;
        private System.Windows.Forms.ToolStripButton btnDecreaseIndent;
        private System.Windows.Forms.ToolStripSplitButton btnSpacing;
        private System.Windows.Forms.ToolStripMenuItem mnuRemoveAllExtraSpacing;
        private System.Windows.Forms.ToolStripMenuItem mnuRemoveExtraSpacingPreserveStanzas;
        private System.Windows.Forms.ToolStripSplitButton btnHeaderFooter;
        private System.Windows.Forms.ToolStripMenuItem mnuInsertHeader;
        private System.Windows.Forms.ToolStripMenuItem mnuInsertFooter;
        private System.Windows.Forms.ToolStripMenuItem mnuInsertHeaderFooter;
        private System.Windows.Forms.ToolStripButton btnSpellCheck;
        private NetSpell.SpellChecker.Spelling SpellChecker;
        private NetSpell.SpellChecker.Dictionary.WordDictionary SpellCheckingDictionary;
        private System.Windows.Forms.Button btnOptions;
        private System.Windows.Forms.TextBox txtCustom4;
        private System.Windows.Forms.TextBox txtCustom3;
        private System.Windows.Forms.TextBox txtCustom2;
        private System.Windows.Forms.TextBox txtCustom1;
        private System.Windows.Forms.Label lblCustom4;
        private System.Windows.Forms.Label lblCustom3;
        private System.Windows.Forms.Label lblCustom2;
        private System.Windows.Forms.Label lblCustom1;
        private System.Windows.Forms.Label lblLyricsUpdated;
        private System.Windows.Forms.Label lblNoLyrics;
        private System.Windows.Forms.Label lblHasLyrics;
        private System.Windows.Forms.Label lblCustom5;
        private System.Windows.Forms.Label lblCustom6;
        private System.Windows.Forms.TextBox txtCustom5;
        private System.Windows.Forms.TextBox txtCustom6;
        private StarRating.StarRating strRating;
        private System.Windows.Forms.Label lblLastUpdated;
        private System.Windows.Forms.ToolStripSplitButton btnInstrumental;
        private System.Windows.Forms.ToolStripMenuItem mnuSetThisInstrumental;
        private System.Windows.Forms.ToolStripMenuItem mnuSetAllInstrumental;
        private System.Windows.Forms.ToolStripSplitButton btnClear;
        private System.Windows.Forms.ToolStripMenuItem mnuClearFile;
        private System.Windows.Forms.ToolStripMenuItem mnuClearAll;
        private System.Windows.Forms.ToolStripButton btnFixQuotes;
        private System.Windows.Forms.ToolStripButton btnStripBrackets;
        private System.Windows.Forms.Button btnPrevNoSave;
        private System.Windows.Forms.StatusStrip statusBar;
        public System.Windows.Forms.ToolStripStatusLabel lblStatus;
        public System.Windows.Forms.ToolStripProgressBar prgTotalProgress;
        private System.Windows.Forms.TextBox txtLyricsEditor;
        private System.Windows.Forms.ToolStripButton btnUndo;
        private System.Windows.Forms.ToolStripButton btnRedo;
        private System.Windows.Forms.ContextMenuStrip ctxtChooseSearch;
        private System.Windows.Forms.ToolTip tltpLyricsEditor;
        private System.Windows.Forms.ToolStripSplitButton btnCapitalization;
        private System.Windows.Forms.ToolStripMenuItem mnuSentenceCase;
        private System.Windows.Forms.ToolStripMenuItem mnuTitleCase;
        private System.Windows.Forms.ToolStripMenuItem mnuCapAll;
        private System.Windows.Forms.ToolStripMenuItem mnuLowAll;
        private System.Windows.Forms.ContextMenuStrip ctxtLyricsEdit;
        private System.Windows.Forms.ToolStripMenuItem alwaysCapitalizeThisToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem undoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem redoToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem cutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem copyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pasteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem selectAllToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripButton btnCut;
        private System.Windows.Forms.ToolStripButton btnSave;
    }
}
