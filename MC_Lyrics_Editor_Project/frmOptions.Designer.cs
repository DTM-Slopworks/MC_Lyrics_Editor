namespace MC_Lyrics_Editor
{
    partial class frmOptions
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.grpColors = new System.Windows.Forms.GroupBox();
            this.lblLyricsUpdated = new System.Windows.Forms.Label();
            this.btnLyricsUpdatedColor = new System.Windows.Forms.Button();
            this.btnNoLyricsColor = new System.Windows.Forms.Button();
            this.btnHasLyricsColor = new System.Windows.Forms.Button();
            this.lblHasLyrics = new System.Windows.Forms.Label();
            this.lblNoLyrics = new System.Windows.Forms.Label();
            this.chkUseColors = new System.Windows.Forms.CheckBox();
            this.grpStatus = new System.Windows.Forms.GroupBox();
            this.lblSaveUpdateDesc5 = new System.Windows.Forms.Label();
            this.lblSaveUpdateDesc4 = new System.Windows.Forms.Label();
            this.lblSaveUpdateDesc3 = new System.Windows.Forms.Label();
            this.lblSaveUpdateDesc2 = new System.Windows.Forms.Label();
            this.lblSaveUpdateDesc1 = new System.Windows.Forms.Label();
            this.btnDatabaseField = new System.Windows.Forms.Button();
            this.chkSaveViewedStatus = new System.Windows.Forms.CheckBox();
            this.btnPurge = new System.Windows.Forms.Button();
            this.grpHeaderFooter = new System.Windows.Forms.GroupBox();
            this.txtFooter = new System.Windows.Forms.TextBox();
            this.txtHeader = new System.Windows.Forms.TextBox();
            this.lblSetFooter = new System.Windows.Forms.Label();
            this.lblSetHeader = new System.Windows.Forms.Label();
            this.grpOtherTools = new System.Windows.Forms.GroupBox();
            this.chkParenthesis = new System.Windows.Forms.CheckBox();
            this.chkBraces = new System.Windows.Forms.CheckBox();
            this.chkBrackets = new System.Windows.Forms.CheckBox();
            this.lblStripBrackets = new System.Windows.Forms.Label();
            this.lblInstrumentalText = new System.Windows.Forms.Label();
            this.txtInstrumental = new System.Windows.Forms.TextBox();
            this.lblSetIndentationSize = new System.Windows.Forms.Label();
            this.udIndent = new System.Windows.Forms.NumericUpDown();
            this.cboChooseDictionary = new System.Windows.Forms.ComboBox();
            this.lblChooseDictionary = new System.Windows.Forms.Label();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.grpAutoCorrect = new System.Windows.Forms.GroupBox();
            this.grpOther = new System.Windows.Forms.GroupBox();
            this.chkStripBracketedText = new System.Windows.Forms.CheckBox();
            this.chkFixQuotes = new System.Windows.Forms.CheckBox();
            this.chkCheckSpelling = new System.Windows.Forms.CheckBox();
            this.chkFixLineFeeds = new System.Windows.Forms.CheckBox();
            this.chkAddHeader = new System.Windows.Forms.CheckBox();
            this.chkAddFooter = new System.Windows.Forms.CheckBox();
            this.grpIndentation = new System.Windows.Forms.GroupBox();
            this.rdoDecreaseIndent = new System.Windows.Forms.RadioButton();
            this.rdoIncreaseIndent = new System.Windows.Forms.RadioButton();
            this.chkChangeIndentation = new System.Windows.Forms.CheckBox();
            this.grpCapitalization = new System.Windows.Forms.GroupBox();
            this.rdoLowerAll = new System.Windows.Forms.RadioButton();
            this.rdoCapAll = new System.Windows.Forms.RadioButton();
            this.rdoTitleCase = new System.Windows.Forms.RadioButton();
            this.rdoSentenceCase = new System.Windows.Forms.RadioButton();
            this.chkFixCapitalization = new System.Windows.Forms.CheckBox();
            this.grpSpacing = new System.Windows.Forms.GroupBox();
            this.chkCleanSpacing = new System.Windows.Forms.CheckBox();
            this.rdoRemoveExtraSpacingLeaveStanzas = new System.Windows.Forms.RadioButton();
            this.rdoRemoveAllExtraSpacing = new System.Windows.Forms.RadioButton();
            this.dlgColor = new System.Windows.Forms.ColorDialog();
            this.grpLegend = new System.Windows.Forms.GroupBox();
            this.chkColorLegend = new System.Windows.Forms.CheckBox();
            this.grpCapitalizationOptions = new System.Windows.Forms.GroupBox();
            this.btnImport = new System.Windows.Forms.Button();
            this.lblLeaveCapped = new System.Windows.Forms.Label();
            this.txtLeaveCapped = new System.Windows.Forms.TextBox();
            this.pnlOptions = new System.Windows.Forms.Panel();
            this.tlsOptions = new System.Windows.Forms.ToolStrip();
            this.btnColorStatus = new System.Windows.Forms.ToolStripButton();
            this.btnAutoCorrect = new System.Windows.Forms.ToolStripButton();
            this.btnTools = new System.Windows.Forms.ToolStripButton();
            this.btnSearchProviders = new System.Windows.Forms.ToolStripButton();
            this.btnMisc = new System.Windows.Forms.ToolStripButton();
            this.grpColorStatus = new System.Windows.Forms.GroupBox();
            this.grpTools = new System.Windows.Forms.GroupBox();
            this.grpMisc = new System.Windows.Forms.GroupBox();
            this.grpStaticFields = new System.Windows.Forms.GroupBox();
            this.chkNameReadOnly = new System.Windows.Forms.CheckBox();
            this.chkAlbumReadOnly = new System.Windows.Forms.CheckBox();
            this.chkArtistReadOnly = new System.Windows.Forms.CheckBox();
            this.lblStaticFields = new System.Windows.Forms.Label();
            this.grpOtherMisc = new System.Windows.Forms.GroupBox();
            this.chkToolTips = new System.Windows.Forms.CheckBox();
            this.chkLyricsBrowser = new System.Windows.Forms.CheckBox();
            this.chkRemember = new System.Windows.Forms.CheckBox();
            this.chkPrompt = new System.Windows.Forms.CheckBox();
            this.grpFiltering = new System.Windows.Forms.GroupBox();
            this.chkUpdatedLyricsFilter = new System.Windows.Forms.CheckBox();
            this.chkFilterVideo = new System.Windows.Forms.CheckBox();
            this.chkFilterImages = new System.Windows.Forms.CheckBox();
            this.lblFilteringOptions = new System.Windows.Forms.Label();
            this.grpCustomFields = new System.Windows.Forms.GroupBox();
            this.chkC6ReadOnly = new System.Windows.Forms.CheckBox();
            this.chkC5ReadOnly = new System.Windows.Forms.CheckBox();
            this.chkC4ReadOnly = new System.Windows.Forms.CheckBox();
            this.chkC1ReadOnly = new System.Windows.Forms.CheckBox();
            this.chkC3ReadOnly = new System.Windows.Forms.CheckBox();
            this.chkC2ReadOnly = new System.Windows.Forms.CheckBox();
            this.lblReadOnly = new System.Windows.Forms.Label();
            this.lblCustom5 = new System.Windows.Forms.Label();
            this.lblCustom6 = new System.Windows.Forms.Label();
            this.cboCustom6 = new System.Windows.Forms.ComboBox();
            this.cboCustom5 = new System.Windows.Forms.ComboBox();
            this.lblCustom4 = new System.Windows.Forms.Label();
            this.lblCustom3 = new System.Windows.Forms.Label();
            this.lblCustom2 = new System.Windows.Forms.Label();
            this.lblCustom1 = new System.Windows.Forms.Label();
            this.cboCustom4 = new System.Windows.Forms.ComboBox();
            this.cboCustom3 = new System.Windows.Forms.ComboBox();
            this.cboCustom2 = new System.Windows.Forms.ComboBox();
            this.cboCustom1 = new System.Windows.Forms.ComboBox();
            this.grpSearchProviders = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnEditSearchProvider = new System.Windows.Forms.Button();
            this.btnDeleteSearchProvider = new System.Windows.Forms.Button();
            this.btnNewSearchProvider = new System.Windows.Forms.Button();
            this.lstSearchProviders = new System.Windows.Forms.ListBox();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.grpColors.SuspendLayout();
            this.grpStatus.SuspendLayout();
            this.grpHeaderFooter.SuspendLayout();
            this.grpOtherTools.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udIndent)).BeginInit();
            this.grpAutoCorrect.SuspendLayout();
            this.grpOther.SuspendLayout();
            this.grpIndentation.SuspendLayout();
            this.grpCapitalization.SuspendLayout();
            this.grpSpacing.SuspendLayout();
            this.grpLegend.SuspendLayout();
            this.grpCapitalizationOptions.SuspendLayout();
            this.pnlOptions.SuspendLayout();
            this.tlsOptions.SuspendLayout();
            this.grpColorStatus.SuspendLayout();
            this.grpTools.SuspendLayout();
            this.grpMisc.SuspendLayout();
            this.grpStaticFields.SuspendLayout();
            this.grpOtherMisc.SuspendLayout();
            this.grpFiltering.SuspendLayout();
            this.grpCustomFields.SuspendLayout();
            this.grpSearchProviders.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpColors
            // 
            this.grpColors.Controls.Add(this.lblLyricsUpdated);
            this.grpColors.Controls.Add(this.btnLyricsUpdatedColor);
            this.grpColors.Controls.Add(this.btnNoLyricsColor);
            this.grpColors.Controls.Add(this.btnHasLyricsColor);
            this.grpColors.Controls.Add(this.lblHasLyrics);
            this.grpColors.Controls.Add(this.lblNoLyrics);
            this.grpColors.Controls.Add(this.chkUseColors);
            this.grpColors.Location = new System.Drawing.Point(6, 19);
            this.grpColors.Name = "grpColors";
            this.grpColors.Size = new System.Drawing.Size(255, 139);
            this.grpColors.TabIndex = 8;
            this.grpColors.TabStop = false;
            this.grpColors.Text = "File Coloring";
            // 
            // lblLyricsUpdated
            // 
            this.lblLyricsUpdated.AutoSize = true;
            this.lblLyricsUpdated.Enabled = false;
            this.lblLyricsUpdated.Location = new System.Drawing.Point(9, 112);
            this.lblLyricsUpdated.Name = "lblLyricsUpdated";
            this.lblLyricsUpdated.Size = new System.Drawing.Size(78, 13);
            this.lblLyricsUpdated.TabIndex = 14;
            this.lblLyricsUpdated.Text = "Lyrics Updated";
            // 
            // btnLyricsUpdatedColor
            // 
            this.btnLyricsUpdatedColor.Enabled = false;
            this.btnLyricsUpdatedColor.Location = new System.Drawing.Point(125, 107);
            this.btnLyricsUpdatedColor.Name = "btnLyricsUpdatedColor";
            this.btnLyricsUpdatedColor.Size = new System.Drawing.Size(121, 23);
            this.btnLyricsUpdatedColor.TabIndex = 13;
            this.btnLyricsUpdatedColor.Text = "Pick Color";
            this.btnLyricsUpdatedColor.UseVisualStyleBackColor = true;
            this.btnLyricsUpdatedColor.Click += new System.EventHandler(this.btnUpdatedLyricsColor_Click);
            // 
            // btnNoLyricsColor
            // 
            this.btnNoLyricsColor.Enabled = false;
            this.btnNoLyricsColor.Location = new System.Drawing.Point(125, 78);
            this.btnNoLyricsColor.Name = "btnNoLyricsColor";
            this.btnNoLyricsColor.Size = new System.Drawing.Size(121, 23);
            this.btnNoLyricsColor.TabIndex = 10;
            this.btnNoLyricsColor.Text = "Pick Color";
            this.btnNoLyricsColor.UseVisualStyleBackColor = true;
            this.btnNoLyricsColor.Click += new System.EventHandler(this.btnNoLyricsColor_Click);
            // 
            // btnHasLyricsColor
            // 
            this.btnHasLyricsColor.Enabled = false;
            this.btnHasLyricsColor.Location = new System.Drawing.Point(125, 49);
            this.btnHasLyricsColor.Name = "btnHasLyricsColor";
            this.btnHasLyricsColor.Size = new System.Drawing.Size(121, 23);
            this.btnHasLyricsColor.TabIndex = 9;
            this.btnHasLyricsColor.Text = "Pick Color";
            this.btnHasLyricsColor.UseVisualStyleBackColor = true;
            this.btnHasLyricsColor.Click += new System.EventHandler(this.btnHasLyricsColor_Click);
            // 
            // lblHasLyrics
            // 
            this.lblHasLyrics.AutoSize = true;
            this.lblHasLyrics.Enabled = false;
            this.lblHasLyrics.Location = new System.Drawing.Point(9, 54);
            this.lblHasLyrics.Name = "lblHasLyrics";
            this.lblHasLyrics.Size = new System.Drawing.Size(56, 13);
            this.lblHasLyrics.TabIndex = 8;
            this.lblHasLyrics.Text = "Has Lyrics";
            // 
            // lblNoLyrics
            // 
            this.lblNoLyrics.AutoSize = true;
            this.lblNoLyrics.Enabled = false;
            this.lblNoLyrics.Location = new System.Drawing.Point(9, 82);
            this.lblNoLyrics.Name = "lblNoLyrics";
            this.lblNoLyrics.Size = new System.Drawing.Size(51, 13);
            this.lblNoLyrics.TabIndex = 7;
            this.lblNoLyrics.Text = "No Lyrics";
            // 
            // chkUseColors
            // 
            this.chkUseColors.AutoSize = true;
            this.chkUseColors.Location = new System.Drawing.Point(6, 19);
            this.chkUseColors.Name = "chkUseColors";
            this.chkUseColors.Size = new System.Drawing.Size(121, 17);
            this.chkUseColors.TabIndex = 6;
            this.chkUseColors.Text = "Use Color Indicators";
            this.chkUseColors.UseVisualStyleBackColor = true;
            this.chkUseColors.CheckedChanged += new System.EventHandler(this.chkUseColors_CheckedChanged);
            // 
            // grpStatus
            // 
            this.grpStatus.Controls.Add(this.lblSaveUpdateDesc5);
            this.grpStatus.Controls.Add(this.lblSaveUpdateDesc4);
            this.grpStatus.Controls.Add(this.lblSaveUpdateDesc3);
            this.grpStatus.Controls.Add(this.lblSaveUpdateDesc2);
            this.grpStatus.Controls.Add(this.lblSaveUpdateDesc1);
            this.grpStatus.Controls.Add(this.btnDatabaseField);
            this.grpStatus.Controls.Add(this.chkSaveViewedStatus);
            this.grpStatus.Controls.Add(this.btnPurge);
            this.grpStatus.Location = new System.Drawing.Point(6, 221);
            this.grpStatus.Name = "grpStatus";
            this.grpStatus.Size = new System.Drawing.Size(255, 179);
            this.grpStatus.TabIndex = 9;
            this.grpStatus.TabStop = false;
            this.grpStatus.Text = "Status";
            // 
            // lblSaveUpdateDesc5
            // 
            this.lblSaveUpdateDesc5.AutoSize = true;
            this.lblSaveUpdateDesc5.Location = new System.Drawing.Point(28, 107);
            this.lblSaveUpdateDesc5.Name = "lblSaveUpdateDesc5";
            this.lblSaveUpdateDesc5.Size = new System.Drawing.Size(195, 13);
            this.lblSaveUpdateDesc5.TabIndex = 14;
            this.lblSaveUpdateDesc5.Text = "will appear in the file list using that color.";
            // 
            // lblSaveUpdateDesc4
            // 
            this.lblSaveUpdateDesc4.AutoSize = true;
            this.lblSaveUpdateDesc4.Location = new System.Drawing.Point(28, 90);
            this.lblSaveUpdateDesc4.Name = "lblSaveUpdateDesc4";
            this.lblSaveUpdateDesc4.Size = new System.Drawing.Size(214, 13);
            this.lblSaveUpdateDesc4.TabIndex = 13;
            this.lblSaveUpdateDesc4.Text = "\"Lyrics Updated\" (above), and updated files";
            // 
            // lblSaveUpdateDesc3
            // 
            this.lblSaveUpdateDesc3.AutoSize = true;
            this.lblSaveUpdateDesc3.Location = new System.Drawing.Point(28, 73);
            this.lblSaveUpdateDesc3.Name = "lblSaveUpdateDesc3";
            this.lblSaveUpdateDesc3.Size = new System.Drawing.Size(198, 13);
            this.lblSaveUpdateDesc3.TabIndex = 12;
            this.lblSaveUpdateDesc3.Text = "this checked, you can specify a color for";
            // 
            // lblSaveUpdateDesc2
            // 
            this.lblSaveUpdateDesc2.AutoSize = true;
            this.lblSaveUpdateDesc2.Location = new System.Drawing.Point(28, 56);
            this.lblSaveUpdateDesc2.Name = "lblSaveUpdateDesc2";
            this.lblSaveUpdateDesc2.Size = new System.Drawing.Size(199, 13);
            this.lblSaveUpdateDesc2.TabIndex = 11;
            this.lblSaveUpdateDesc2.Text = "have been updated in Lyrics Editor. With";
            // 
            // lblSaveUpdateDesc1
            // 
            this.lblSaveUpdateDesc1.AutoSize = true;
            this.lblSaveUpdateDesc1.Location = new System.Drawing.Point(28, 39);
            this.lblSaveUpdateDesc1.Name = "lblSaveUpdateDesc1";
            this.lblSaveUpdateDesc1.Size = new System.Drawing.Size(207, 13);
            this.lblSaveUpdateDesc1.TabIndex = 10;
            this.lblSaveUpdateDesc1.Text = "Uses \"LTEStatus\" field to track which files";
            // 
            // btnDatabaseField
            // 
            this.btnDatabaseField.Enabled = false;
            this.btnDatabaseField.Location = new System.Drawing.Point(39, 131);
            this.btnDatabaseField.Name = "btnDatabaseField";
            this.btnDatabaseField.Size = new System.Drawing.Size(177, 33);
            this.btnDatabaseField.TabIndex = 8;
            this.btnDatabaseField.Text = "Create Database Field";
            this.btnDatabaseField.UseVisualStyleBackColor = true;
            this.btnDatabaseField.Click += new System.EventHandler(this.btnDatabaseField_Click);
            // 
            // chkSaveViewedStatus
            // 
            this.chkSaveViewedStatus.AutoSize = true;
            this.chkSaveViewedStatus.Location = new System.Drawing.Point(6, 19);
            this.chkSaveViewedStatus.Name = "chkSaveViewedStatus";
            this.chkSaveViewedStatus.Size = new System.Drawing.Size(122, 17);
            this.chkSaveViewedStatus.TabIndex = 7;
            this.chkSaveViewedStatus.Text = "Save Update Status";
            this.chkSaveViewedStatus.UseVisualStyleBackColor = true;
            this.chkSaveViewedStatus.CheckedChanged += new System.EventHandler(this.chkSaveStatus_CheckedChanged);
            // 
            // btnPurge
            // 
            this.btnPurge.Enabled = false;
            this.btnPurge.Location = new System.Drawing.Point(39, 131);
            this.btnPurge.Name = "btnPurge";
            this.btnPurge.Size = new System.Drawing.Size(177, 33);
            this.btnPurge.TabIndex = 9;
            this.btnPurge.Text = "Purge Update Data";
            this.btnPurge.UseVisualStyleBackColor = true;
            this.btnPurge.Visible = false;
            this.btnPurge.Click += new System.EventHandler(this.btnPurge_Click);
            // 
            // grpHeaderFooter
            // 
            this.grpHeaderFooter.Controls.Add(this.txtFooter);
            this.grpHeaderFooter.Controls.Add(this.txtHeader);
            this.grpHeaderFooter.Controls.Add(this.lblSetFooter);
            this.grpHeaderFooter.Controls.Add(this.lblSetHeader);
            this.grpHeaderFooter.Location = new System.Drawing.Point(6, 188);
            this.grpHeaderFooter.Name = "grpHeaderFooter";
            this.grpHeaderFooter.Size = new System.Drawing.Size(255, 139);
            this.grpHeaderFooter.TabIndex = 11;
            this.grpHeaderFooter.TabStop = false;
            this.grpHeaderFooter.Text = "Header && Footer";
            // 
            // txtFooter
            // 
            this.txtFooter.Location = new System.Drawing.Point(6, 95);
            this.txtFooter.Multiline = true;
            this.txtFooter.Name = "txtFooter";
            this.txtFooter.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtFooter.Size = new System.Drawing.Size(243, 40);
            this.txtFooter.TabIndex = 3;
            this.txtFooter.Text = "[End Lyrics]";
            // 
            // txtHeader
            // 
            this.txtHeader.Location = new System.Drawing.Point(6, 36);
            this.txtHeader.Multiline = true;
            this.txtHeader.Name = "txtHeader";
            this.txtHeader.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtHeader.Size = new System.Drawing.Size(243, 40);
            this.txtHeader.TabIndex = 2;
            this.txtHeader.Text = "[Begin Lyrics]";
            // 
            // lblSetFooter
            // 
            this.lblSetFooter.AutoSize = true;
            this.lblSetFooter.Location = new System.Drawing.Point(6, 79);
            this.lblSetFooter.Name = "lblSetFooter";
            this.lblSetFooter.Size = new System.Drawing.Size(56, 13);
            this.lblSetFooter.TabIndex = 1;
            this.lblSetFooter.Text = "Set Footer";
            // 
            // lblSetHeader
            // 
            this.lblSetHeader.AutoSize = true;
            this.lblSetHeader.Location = new System.Drawing.Point(6, 20);
            this.lblSetHeader.Name = "lblSetHeader";
            this.lblSetHeader.Size = new System.Drawing.Size(61, 13);
            this.lblSetHeader.TabIndex = 0;
            this.lblSetHeader.Text = "Set Header";
            // 
            // grpOtherTools
            // 
            this.grpOtherTools.Controls.Add(this.chkParenthesis);
            this.grpOtherTools.Controls.Add(this.chkBraces);
            this.grpOtherTools.Controls.Add(this.chkBrackets);
            this.grpOtherTools.Controls.Add(this.lblStripBrackets);
            this.grpOtherTools.Controls.Add(this.lblInstrumentalText);
            this.grpOtherTools.Controls.Add(this.txtInstrumental);
            this.grpOtherTools.Controls.Add(this.lblSetIndentationSize);
            this.grpOtherTools.Controls.Add(this.udIndent);
            this.grpOtherTools.Controls.Add(this.cboChooseDictionary);
            this.grpOtherTools.Controls.Add(this.lblChooseDictionary);
            this.grpOtherTools.Location = new System.Drawing.Point(6, 333);
            this.grpOtherTools.Name = "grpOtherTools";
            this.grpOtherTools.Size = new System.Drawing.Size(255, 147);
            this.grpOtherTools.TabIndex = 0;
            this.grpOtherTools.TabStop = false;
            this.grpOtherTools.Text = "Other";
            // 
            // chkParenthesis
            // 
            this.chkParenthesis.AutoSize = true;
            this.chkParenthesis.Location = new System.Drawing.Point(170, 125);
            this.chkParenthesis.Name = "chkParenthesis";
            this.chkParenthesis.Size = new System.Drawing.Size(38, 17);
            this.chkParenthesis.TabIndex = 28;
            this.chkParenthesis.Text = " ( )";
            this.chkParenthesis.UseVisualStyleBackColor = true;
            this.chkParenthesis.CheckedChanged += new System.EventHandler(this.chkParenthesis_CheckedChanged);
            // 
            // chkBraces
            // 
            this.chkBraces.AutoSize = true;
            this.chkBraces.Location = new System.Drawing.Point(107, 125);
            this.chkBraces.Name = "chkBraces";
            this.chkBraces.Size = new System.Drawing.Size(37, 17);
            this.chkBraces.TabIndex = 27;
            this.chkBraces.Text = "{ }";
            this.chkBraces.UseVisualStyleBackColor = true;
            this.chkBraces.CheckedChanged += new System.EventHandler(this.chkBraces_CheckedChanged);
            // 
            // chkBrackets
            // 
            this.chkBrackets.AutoSize = true;
            this.chkBrackets.Location = new System.Drawing.Point(46, 125);
            this.chkBrackets.Name = "chkBrackets";
            this.chkBrackets.Size = new System.Drawing.Size(35, 17);
            this.chkBrackets.TabIndex = 26;
            this.chkBrackets.Text = "[ ]";
            this.chkBrackets.UseVisualStyleBackColor = true;
            this.chkBrackets.CheckedChanged += new System.EventHandler(this.chkBrackets_CheckedChanged);
            // 
            // lblStripBrackets
            // 
            this.lblStripBrackets.AutoSize = true;
            this.lblStripBrackets.Location = new System.Drawing.Point(6, 102);
            this.lblStripBrackets.Name = "lblStripBrackets";
            this.lblStripBrackets.Size = new System.Drawing.Size(107, 13);
            this.lblStripBrackets.TabIndex = 25;
            this.lblStripBrackets.Text = "Strip Bracketed Text:";
            // 
            // lblInstrumentalText
            // 
            this.lblInstrumentalText.AutoSize = true;
            this.lblInstrumentalText.Location = new System.Drawing.Point(6, 49);
            this.lblInstrumentalText.Name = "lblInstrumentalText";
            this.lblInstrumentalText.Size = new System.Drawing.Size(91, 13);
            this.lblInstrumentalText.TabIndex = 22;
            this.lblInstrumentalText.Text = "Instrumental Text:";
            // 
            // txtInstrumental
            // 
            this.txtInstrumental.Location = new System.Drawing.Point(107, 46);
            this.txtInstrumental.Name = "txtInstrumental";
            this.txtInstrumental.Size = new System.Drawing.Size(142, 20);
            this.txtInstrumental.TabIndex = 21;
            // 
            // lblSetIndentationSize
            // 
            this.lblSetIndentationSize.AutoSize = true;
            this.lblSetIndentationSize.Location = new System.Drawing.Point(6, 74);
            this.lblSetIndentationSize.Name = "lblSetIndentationSize";
            this.lblSetIndentationSize.Size = new System.Drawing.Size(102, 13);
            this.lblSetIndentationSize.TabIndex = 23;
            this.lblSetIndentationSize.Text = "Set Indentation Size";
            // 
            // udIndent
            // 
            this.udIndent.Location = new System.Drawing.Point(209, 72);
            this.udIndent.Name = "udIndent";
            this.udIndent.Size = new System.Drawing.Size(40, 20);
            this.udIndent.TabIndex = 24;
            this.udIndent.ValueChanged += new System.EventHandler(this.udIndent_ValueChanged);
            // 
            // cboChooseDictionary
            // 
            this.cboChooseDictionary.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboChooseDictionary.FormattingEnabled = true;
            this.cboChooseDictionary.Location = new System.Drawing.Point(107, 19);
            this.cboChooseDictionary.Name = "cboChooseDictionary";
            this.cboChooseDictionary.Size = new System.Drawing.Size(142, 21);
            this.cboChooseDictionary.TabIndex = 1;
            this.cboChooseDictionary.SelectedIndexChanged += new System.EventHandler(this.cboChooseDictionary_SelectedIndexChanged);
            // 
            // lblChooseDictionary
            // 
            this.lblChooseDictionary.AutoSize = true;
            this.lblChooseDictionary.Location = new System.Drawing.Point(6, 22);
            this.lblChooseDictionary.Name = "lblChooseDictionary";
            this.lblChooseDictionary.Size = new System.Drawing.Size(93, 13);
            this.lblChooseDictionary.TabIndex = 0;
            this.lblChooseDictionary.Text = "Choose Dictionary";
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(255, 504);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 23);
            this.btnOk.TabIndex = 12;
            this.btnOk.Text = "OK";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(334, 504);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 13;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // grpAutoCorrect
            // 
            this.grpAutoCorrect.Controls.Add(this.grpOther);
            this.grpAutoCorrect.Controls.Add(this.grpIndentation);
            this.grpAutoCorrect.Controls.Add(this.grpCapitalization);
            this.grpAutoCorrect.Controls.Add(this.grpSpacing);
            this.grpAutoCorrect.Location = new System.Drawing.Point(142, 12);
            this.grpAutoCorrect.Name = "grpAutoCorrect";
            this.grpAutoCorrect.Size = new System.Drawing.Size(267, 486);
            this.grpAutoCorrect.TabIndex = 14;
            this.grpAutoCorrect.TabStop = false;
            this.grpAutoCorrect.Text = "AutoCorrect Options";
            this.grpAutoCorrect.Visible = false;
            // 
            // grpOther
            // 
            this.grpOther.Controls.Add(this.chkStripBracketedText);
            this.grpOther.Controls.Add(this.chkFixQuotes);
            this.grpOther.Controls.Add(this.chkCheckSpelling);
            this.grpOther.Controls.Add(this.chkFixLineFeeds);
            this.grpOther.Controls.Add(this.chkAddHeader);
            this.grpOther.Controls.Add(this.chkAddFooter);
            this.grpOther.Location = new System.Drawing.Point(6, 352);
            this.grpOther.Name = "grpOther";
            this.grpOther.Size = new System.Drawing.Size(255, 128);
            this.grpOther.TabIndex = 16;
            this.grpOther.TabStop = false;
            this.grpOther.Text = "Other";
            // 
            // chkStripBracketedText
            // 
            this.chkStripBracketedText.AutoSize = true;
            this.chkStripBracketedText.Location = new System.Drawing.Point(102, 61);
            this.chkStripBracketedText.Name = "chkStripBracketedText";
            this.chkStripBracketedText.Size = new System.Drawing.Size(123, 17);
            this.chkStripBracketedText.TabIndex = 11;
            this.chkStripBracketedText.Text = "Strip Bracketed Text";
            this.chkStripBracketedText.UseVisualStyleBackColor = true;
            this.chkStripBracketedText.CheckedChanged += new System.EventHandler(this.chkStripBracketedText_CheckedChanged);
            // 
            // chkFixQuotes
            // 
            this.chkFixQuotes.AutoSize = true;
            this.chkFixQuotes.Location = new System.Drawing.Point(102, 40);
            this.chkFixQuotes.Name = "chkFixQuotes";
            this.chkFixQuotes.Size = new System.Drawing.Size(76, 17);
            this.chkFixQuotes.TabIndex = 10;
            this.chkFixQuotes.Text = "Fix Quotes";
            this.chkFixQuotes.UseVisualStyleBackColor = true;
            this.chkFixQuotes.CheckedChanged += new System.EventHandler(this.chkFixQuotes_CheckedChanged);
            // 
            // chkCheckSpelling
            // 
            this.chkCheckSpelling.AutoSize = true;
            this.chkCheckSpelling.Location = new System.Drawing.Point(6, 19);
            this.chkCheckSpelling.Name = "chkCheckSpelling";
            this.chkCheckSpelling.Size = new System.Drawing.Size(236, 17);
            this.chkCheckSpelling.TabIndex = 6;
            this.chkCheckSpelling.Text = "Check Spelling (not available in batch mode)";
            this.chkCheckSpelling.UseVisualStyleBackColor = true;
            this.chkCheckSpelling.CheckedChanged += new System.EventHandler(this.chkCheckSpelling_CheckedChanged);
            // 
            // chkFixLineFeeds
            // 
            this.chkFixLineFeeds.AutoSize = true;
            this.chkFixLineFeeds.Location = new System.Drawing.Point(6, 40);
            this.chkFixLineFeeds.Name = "chkFixLineFeeds";
            this.chkFixLineFeeds.Size = new System.Drawing.Size(88, 17);
            this.chkFixLineFeeds.TabIndex = 5;
            this.chkFixLineFeeds.Text = "Fix Linefeeds";
            this.chkFixLineFeeds.UseVisualStyleBackColor = true;
            this.chkFixLineFeeds.CheckedChanged += new System.EventHandler(this.chkFixLineFeeds_CheckedChanged);
            // 
            // chkAddHeader
            // 
            this.chkAddHeader.AutoSize = true;
            this.chkAddHeader.Location = new System.Drawing.Point(6, 61);
            this.chkAddHeader.Name = "chkAddHeader";
            this.chkAddHeader.Size = new System.Drawing.Size(83, 17);
            this.chkAddHeader.TabIndex = 8;
            this.chkAddHeader.Text = "Add Header";
            this.chkAddHeader.UseVisualStyleBackColor = true;
            this.chkAddHeader.CheckedChanged += new System.EventHandler(this.chkAddHeader_CheckedChanged);
            // 
            // chkAddFooter
            // 
            this.chkAddFooter.AutoSize = true;
            this.chkAddFooter.Location = new System.Drawing.Point(6, 82);
            this.chkAddFooter.Name = "chkAddFooter";
            this.chkAddFooter.Size = new System.Drawing.Size(78, 17);
            this.chkAddFooter.TabIndex = 9;
            this.chkAddFooter.Text = "Add Footer";
            this.chkAddFooter.UseVisualStyleBackColor = true;
            this.chkAddFooter.CheckedChanged += new System.EventHandler(this.chkAddFooter_CheckedChanged);
            // 
            // grpIndentation
            // 
            this.grpIndentation.Controls.Add(this.rdoDecreaseIndent);
            this.grpIndentation.Controls.Add(this.rdoIncreaseIndent);
            this.grpIndentation.Controls.Add(this.chkChangeIndentation);
            this.grpIndentation.Location = new System.Drawing.Point(6, 258);
            this.grpIndentation.Name = "grpIndentation";
            this.grpIndentation.Size = new System.Drawing.Size(255, 88);
            this.grpIndentation.TabIndex = 16;
            this.grpIndentation.TabStop = false;
            this.grpIndentation.Text = "Indentation";
            // 
            // rdoDecreaseIndent
            // 
            this.rdoDecreaseIndent.AutoSize = true;
            this.rdoDecreaseIndent.Enabled = false;
            this.rdoDecreaseIndent.Location = new System.Drawing.Point(26, 65);
            this.rdoDecreaseIndent.Name = "rdoDecreaseIndent";
            this.rdoDecreaseIndent.Size = new System.Drawing.Size(104, 17);
            this.rdoDecreaseIndent.TabIndex = 15;
            this.rdoDecreaseIndent.TabStop = true;
            this.rdoDecreaseIndent.Text = "Decrease Indent";
            this.rdoDecreaseIndent.UseVisualStyleBackColor = true;
            this.rdoDecreaseIndent.CheckedChanged += new System.EventHandler(this.rdoDecreaseIndent_CheckedChanged);
            // 
            // rdoIncreaseIndent
            // 
            this.rdoIncreaseIndent.AutoSize = true;
            this.rdoIncreaseIndent.Enabled = false;
            this.rdoIncreaseIndent.Location = new System.Drawing.Point(26, 42);
            this.rdoIncreaseIndent.Name = "rdoIncreaseIndent";
            this.rdoIncreaseIndent.Size = new System.Drawing.Size(99, 17);
            this.rdoIncreaseIndent.TabIndex = 14;
            this.rdoIncreaseIndent.TabStop = true;
            this.rdoIncreaseIndent.Text = "Increase Indent";
            this.rdoIncreaseIndent.UseVisualStyleBackColor = true;
            this.rdoIncreaseIndent.CheckedChanged += new System.EventHandler(this.rdoIncreaseIndent_CheckedChanged);
            // 
            // chkChangeIndentation
            // 
            this.chkChangeIndentation.AutoSize = true;
            this.chkChangeIndentation.Location = new System.Drawing.Point(6, 19);
            this.chkChangeIndentation.Name = "chkChangeIndentation";
            this.chkChangeIndentation.Size = new System.Drawing.Size(119, 17);
            this.chkChangeIndentation.TabIndex = 13;
            this.chkChangeIndentation.Text = "Change Indentation";
            this.chkChangeIndentation.UseVisualStyleBackColor = true;
            this.chkChangeIndentation.CheckedChanged += new System.EventHandler(this.chkChangeIndentation_CheckedChanged);
            // 
            // grpCapitalization
            // 
            this.grpCapitalization.Controls.Add(this.rdoLowerAll);
            this.grpCapitalization.Controls.Add(this.rdoCapAll);
            this.grpCapitalization.Controls.Add(this.rdoTitleCase);
            this.grpCapitalization.Controls.Add(this.rdoSentenceCase);
            this.grpCapitalization.Controls.Add(this.chkFixCapitalization);
            this.grpCapitalization.Location = new System.Drawing.Point(6, 118);
            this.grpCapitalization.Name = "grpCapitalization";
            this.grpCapitalization.Size = new System.Drawing.Size(255, 134);
            this.grpCapitalization.TabIndex = 16;
            this.grpCapitalization.TabStop = false;
            this.grpCapitalization.Text = "Capitalization";
            // 
            // rdoLowerAll
            // 
            this.rdoLowerAll.AutoSize = true;
            this.rdoLowerAll.Enabled = false;
            this.rdoLowerAll.Location = new System.Drawing.Point(26, 111);
            this.rdoLowerAll.Name = "rdoLowerAll";
            this.rdoLowerAll.Size = new System.Drawing.Size(86, 17);
            this.rdoLowerAll.TabIndex = 22;
            this.rdoLowerAll.TabStop = true;
            this.rdoLowerAll.Text = "all lowercase";
            this.rdoLowerAll.UseVisualStyleBackColor = true;
            this.rdoLowerAll.CheckedChanged += new System.EventHandler(this.rdoLowerAll_CheckedChanged);
            // 
            // rdoCapAll
            // 
            this.rdoCapAll.AutoSize = true;
            this.rdoCapAll.Enabled = false;
            this.rdoCapAll.Location = new System.Drawing.Point(26, 88);
            this.rdoCapAll.Name = "rdoCapAll";
            this.rdoCapAll.Size = new System.Drawing.Size(116, 17);
            this.rdoCapAll.TabIndex = 21;
            this.rdoCapAll.TabStop = true;
            this.rdoCapAll.Text = "ALL CAPITALIZED";
            this.rdoCapAll.UseVisualStyleBackColor = true;
            this.rdoCapAll.CheckedChanged += new System.EventHandler(this.rdoCapAll_CheckedChanged);
            // 
            // rdoTitleCase
            // 
            this.rdoTitleCase.AutoSize = true;
            this.rdoTitleCase.Enabled = false;
            this.rdoTitleCase.Location = new System.Drawing.Point(26, 65);
            this.rdoTitleCase.Name = "rdoTitleCase";
            this.rdoTitleCase.Size = new System.Drawing.Size(72, 17);
            this.rdoTitleCase.TabIndex = 20;
            this.rdoTitleCase.TabStop = true;
            this.rdoTitleCase.Text = "Title Case";
            this.rdoTitleCase.UseVisualStyleBackColor = true;
            this.rdoTitleCase.CheckedChanged += new System.EventHandler(this.rdoTitleCase_CheckedChanged);
            // 
            // rdoSentenceCase
            // 
            this.rdoSentenceCase.AutoSize = true;
            this.rdoSentenceCase.Enabled = false;
            this.rdoSentenceCase.Location = new System.Drawing.Point(26, 42);
            this.rdoSentenceCase.Name = "rdoSentenceCase";
            this.rdoSentenceCase.Size = new System.Drawing.Size(97, 17);
            this.rdoSentenceCase.TabIndex = 19;
            this.rdoSentenceCase.TabStop = true;
            this.rdoSentenceCase.Text = "Sentence case";
            this.rdoSentenceCase.UseVisualStyleBackColor = true;
            this.rdoSentenceCase.CheckedChanged += new System.EventHandler(this.rdoSentenceCase_CheckedChanged);
            // 
            // chkFixCapitalization
            // 
            this.chkFixCapitalization.AutoSize = true;
            this.chkFixCapitalization.Location = new System.Drawing.Point(6, 19);
            this.chkFixCapitalization.Name = "chkFixCapitalization";
            this.chkFixCapitalization.Size = new System.Drawing.Size(104, 17);
            this.chkFixCapitalization.TabIndex = 18;
            this.chkFixCapitalization.Text = "Fix Capitalization";
            this.chkFixCapitalization.UseVisualStyleBackColor = true;
            this.chkFixCapitalization.CheckedChanged += new System.EventHandler(this.chkFixCapitalization_CheckedChanged);
            // 
            // grpSpacing
            // 
            this.grpSpacing.Controls.Add(this.chkCleanSpacing);
            this.grpSpacing.Controls.Add(this.rdoRemoveExtraSpacingLeaveStanzas);
            this.grpSpacing.Controls.Add(this.rdoRemoveAllExtraSpacing);
            this.grpSpacing.Location = new System.Drawing.Point(6, 19);
            this.grpSpacing.Name = "grpSpacing";
            this.grpSpacing.Size = new System.Drawing.Size(255, 93);
            this.grpSpacing.TabIndex = 16;
            this.grpSpacing.TabStop = false;
            this.grpSpacing.Text = "Spacing";
            // 
            // chkCleanSpacing
            // 
            this.chkCleanSpacing.AutoSize = true;
            this.chkCleanSpacing.Location = new System.Drawing.Point(6, 19);
            this.chkCleanSpacing.Name = "chkCleanSpacing";
            this.chkCleanSpacing.Size = new System.Drawing.Size(95, 17);
            this.chkCleanSpacing.TabIndex = 9;
            this.chkCleanSpacing.Text = "Clean Spacing";
            this.chkCleanSpacing.UseVisualStyleBackColor = true;
            this.chkCleanSpacing.CheckedChanged += new System.EventHandler(this.chkCleanSpacing_CheckedChanged);
            // 
            // rdoRemoveExtraSpacingLeaveStanzas
            // 
            this.rdoRemoveExtraSpacingLeaveStanzas.AutoSize = true;
            this.rdoRemoveExtraSpacingLeaveStanzas.Enabled = false;
            this.rdoRemoveExtraSpacingLeaveStanzas.Location = new System.Drawing.Point(26, 65);
            this.rdoRemoveExtraSpacingLeaveStanzas.Name = "rdoRemoveExtraSpacingLeaveStanzas";
            this.rdoRemoveExtraSpacingLeaveStanzas.Size = new System.Drawing.Size(214, 17);
            this.rdoRemoveExtraSpacingLeaveStanzas.TabIndex = 8;
            this.rdoRemoveExtraSpacingLeaveStanzas.TabStop = true;
            this.rdoRemoveExtraSpacingLeaveStanzas.Text = "Remove Extra Spacing (Leave Stanzas)";
            this.rdoRemoveExtraSpacingLeaveStanzas.UseVisualStyleBackColor = true;
            this.rdoRemoveExtraSpacingLeaveStanzas.CheckedChanged += new System.EventHandler(this.rdoRemoveExtraSpacingLeaveStanzas_CheckedChanged);
            // 
            // rdoRemoveAllExtraSpacing
            // 
            this.rdoRemoveAllExtraSpacing.AutoSize = true;
            this.rdoRemoveAllExtraSpacing.Enabled = false;
            this.rdoRemoveAllExtraSpacing.Location = new System.Drawing.Point(26, 42);
            this.rdoRemoveAllExtraSpacing.Name = "rdoRemoveAllExtraSpacing";
            this.rdoRemoveAllExtraSpacing.Size = new System.Drawing.Size(148, 17);
            this.rdoRemoveAllExtraSpacing.TabIndex = 7;
            this.rdoRemoveAllExtraSpacing.TabStop = true;
            this.rdoRemoveAllExtraSpacing.Text = "Remove All Extra Spacing";
            this.rdoRemoveAllExtraSpacing.UseVisualStyleBackColor = true;
            this.rdoRemoveAllExtraSpacing.CheckedChanged += new System.EventHandler(this.rdoRemoveAllExtraSpacing_CheckedChanged);
            // 
            // grpLegend
            // 
            this.grpLegend.Controls.Add(this.chkColorLegend);
            this.grpLegend.Location = new System.Drawing.Point(6, 164);
            this.grpLegend.Name = "grpLegend";
            this.grpLegend.Size = new System.Drawing.Size(255, 51);
            this.grpLegend.TabIndex = 16;
            this.grpLegend.TabStop = false;
            this.grpLegend.Text = "Legend";
            // 
            // chkColorLegend
            // 
            this.chkColorLegend.AutoSize = true;
            this.chkColorLegend.Location = new System.Drawing.Point(6, 19);
            this.chkColorLegend.Name = "chkColorLegend";
            this.chkColorLegend.Size = new System.Drawing.Size(157, 17);
            this.chkColorLegend.TabIndex = 0;
            this.chkColorLegend.Text = "Show File List Color Legend";
            this.chkColorLegend.UseVisualStyleBackColor = true;
            this.chkColorLegend.CheckedChanged += new System.EventHandler(this.chkColorLegend_CheckedChanged);
            // 
            // grpCapitalizationOptions
            // 
            this.grpCapitalizationOptions.Controls.Add(this.btnImport);
            this.grpCapitalizationOptions.Controls.Add(this.lblLeaveCapped);
            this.grpCapitalizationOptions.Controls.Add(this.txtLeaveCapped);
            this.grpCapitalizationOptions.Location = new System.Drawing.Point(6, 19);
            this.grpCapitalizationOptions.Name = "grpCapitalizationOptions";
            this.grpCapitalizationOptions.Size = new System.Drawing.Size(255, 163);
            this.grpCapitalizationOptions.TabIndex = 0;
            this.grpCapitalizationOptions.TabStop = false;
            this.grpCapitalizationOptions.Text = "Capitalization Options";
            // 
            // btnImport
            // 
            this.btnImport.Location = new System.Drawing.Point(174, 134);
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new System.Drawing.Size(75, 23);
            this.btnImport.TabIndex = 2;
            this.btnImport.Text = "Import";
            this.btnImport.UseVisualStyleBackColor = true;
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            // 
            // lblLeaveCapped
            // 
            this.lblLeaveCapped.Location = new System.Drawing.Point(6, 23);
            this.lblLeaveCapped.Name = "lblLeaveCapped";
            this.lblLeaveCapped.Size = new System.Drawing.Size(221, 31);
            this.lblLeaveCapped.TabIndex = 1;
            this.lblLeaveCapped.Text = "Capitalize the following words as specified: (one per line)";
            // 
            // txtLeaveCapped
            // 
            this.txtLeaveCapped.Location = new System.Drawing.Point(6, 57);
            this.txtLeaveCapped.Multiline = true;
            this.txtLeaveCapped.Name = "txtLeaveCapped";
            this.txtLeaveCapped.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLeaveCapped.Size = new System.Drawing.Size(241, 71);
            this.txtLeaveCapped.TabIndex = 0;
            // 
            // pnlOptions
            // 
            this.pnlOptions.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlOptions.Controls.Add(this.tlsOptions);
            this.pnlOptions.Location = new System.Drawing.Point(12, 12);
            this.pnlOptions.Name = "pnlOptions";
            this.pnlOptions.Size = new System.Drawing.Size(124, 486);
            this.pnlOptions.TabIndex = 2;
            // 
            // tlsOptions
            // 
            this.tlsOptions.BackColor = System.Drawing.SystemColors.Control;
            this.tlsOptions.Dock = System.Windows.Forms.DockStyle.Left;
            this.tlsOptions.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsOptions.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.tlsOptions.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnColorStatus,
            this.btnAutoCorrect,
            this.btnTools,
            this.btnSearchProviders,
            this.btnMisc});
            this.tlsOptions.Location = new System.Drawing.Point(0, 0);
            this.tlsOptions.Name = "tlsOptions";
            this.tlsOptions.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.tlsOptions.Size = new System.Drawing.Size(123, 482);
            this.tlsOptions.TabIndex = 0;
            this.tlsOptions.Text = "Options";
            // 
            // btnColorStatus
            // 
            this.btnColorStatus.Image = global::MC_Lyrics_Editor.Properties.Resources.colour_24_h;
            this.btnColorStatus.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnColorStatus.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnColorStatus.Name = "btnColorStatus";
            this.btnColorStatus.Size = new System.Drawing.Size(120, 28);
            this.btnColorStatus.Text = "Color and Status";
            this.btnColorStatus.Click += new System.EventHandler(this.btnColorStatus_Click);
            // 
            // btnAutoCorrect
            // 
            this.btnAutoCorrect.Image = global::MC_Lyrics_Editor.Properties.Resources.auto_correct24_h;
            this.btnAutoCorrect.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAutoCorrect.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnAutoCorrect.Name = "btnAutoCorrect";
            this.btnAutoCorrect.Size = new System.Drawing.Size(120, 28);
            this.btnAutoCorrect.Text = "AutoCorrect";
            this.btnAutoCorrect.Click += new System.EventHandler(this.btnAutoCorrect_Click);
            // 
            // btnTools
            // 
            this.btnTools.Image = global::MC_Lyrics_Editor.Properties.Resources.wrench_btn;
            this.btnTools.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTools.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnTools.Name = "btnTools";
            this.btnTools.Size = new System.Drawing.Size(120, 28);
            this.btnTools.Text = "Tools";
            this.btnTools.Click += new System.EventHandler(this.btnTools_Click);
            // 
            // btnSearchProviders
            // 
            this.btnSearchProviders.Image = global::MC_Lyrics_Editor.Properties.Resources.search24_h;
            this.btnSearchProviders.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSearchProviders.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnSearchProviders.Name = "btnSearchProviders";
            this.btnSearchProviders.Size = new System.Drawing.Size(120, 28);
            this.btnSearchProviders.Text = "Lyrics Sites";
            this.btnSearchProviders.Click += new System.EventHandler(this.btnSearchProviders_Click);
            // 
            // btnMisc
            // 
            this.btnMisc.Image = global::MC_Lyrics_Editor.Properties.Resources.indexes24_h;
            this.btnMisc.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMisc.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnMisc.Name = "btnMisc";
            this.btnMisc.Size = new System.Drawing.Size(120, 28);
            this.btnMisc.Text = "Miscellaneous";
            this.btnMisc.Click += new System.EventHandler(this.btnMisc_Click);
            // 
            // grpColorStatus
            // 
            this.grpColorStatus.Controls.Add(this.grpColors);
            this.grpColorStatus.Controls.Add(this.grpLegend);
            this.grpColorStatus.Controls.Add(this.grpStatus);
            this.grpColorStatus.Location = new System.Drawing.Point(142, 12);
            this.grpColorStatus.Name = "grpColorStatus";
            this.grpColorStatus.Size = new System.Drawing.Size(267, 409);
            this.grpColorStatus.TabIndex = 17;
            this.grpColorStatus.TabStop = false;
            this.grpColorStatus.Text = "Color && Status Options";
            // 
            // grpTools
            // 
            this.grpTools.Controls.Add(this.grpCapitalizationOptions);
            this.grpTools.Controls.Add(this.grpOtherTools);
            this.grpTools.Controls.Add(this.grpHeaderFooter);
            this.grpTools.Location = new System.Drawing.Point(142, 12);
            this.grpTools.Name = "grpTools";
            this.grpTools.Size = new System.Drawing.Size(267, 486);
            this.grpTools.TabIndex = 4;
            this.grpTools.TabStop = false;
            this.grpTools.Text = "Tool Options";
            this.grpTools.Visible = false;
            // 
            // grpMisc
            // 
            this.grpMisc.Controls.Add(this.grpStaticFields);
            this.grpMisc.Controls.Add(this.grpOtherMisc);
            this.grpMisc.Controls.Add(this.grpFiltering);
            this.grpMisc.Controls.Add(this.grpCustomFields);
            this.grpMisc.Location = new System.Drawing.Point(142, 12);
            this.grpMisc.Name = "grpMisc";
            this.grpMisc.Size = new System.Drawing.Size(267, 479);
            this.grpMisc.TabIndex = 18;
            this.grpMisc.TabStop = false;
            this.grpMisc.Text = "Miscellaneous";
            this.grpMisc.Visible = false;
            // 
            // grpStaticFields
            // 
            this.grpStaticFields.Controls.Add(this.chkNameReadOnly);
            this.grpStaticFields.Controls.Add(this.chkAlbumReadOnly);
            this.grpStaticFields.Controls.Add(this.chkArtistReadOnly);
            this.grpStaticFields.Controls.Add(this.lblStaticFields);
            this.grpStaticFields.Location = new System.Drawing.Point(6, 229);
            this.grpStaticFields.Name = "grpStaticFields";
            this.grpStaticFields.Size = new System.Drawing.Size(255, 65);
            this.grpStaticFields.TabIndex = 19;
            this.grpStaticFields.TabStop = false;
            this.grpStaticFields.Text = "Static Fields";
            // 
            // chkNameReadOnly
            // 
            this.chkNameReadOnly.AutoSize = true;
            this.chkNameReadOnly.Location = new System.Drawing.Point(174, 41);
            this.chkNameReadOnly.Name = "chkNameReadOnly";
            this.chkNameReadOnly.Size = new System.Drawing.Size(54, 17);
            this.chkNameReadOnly.TabIndex = 3;
            this.chkNameReadOnly.Text = "Name";
            this.chkNameReadOnly.UseVisualStyleBackColor = true;
            this.chkNameReadOnly.CheckedChanged += new System.EventHandler(this.chkNameReadOnly_CheckedChanged);
            // 
            // chkAlbumReadOnly
            // 
            this.chkAlbumReadOnly.AutoSize = true;
            this.chkAlbumReadOnly.Location = new System.Drawing.Point(97, 41);
            this.chkAlbumReadOnly.Name = "chkAlbumReadOnly";
            this.chkAlbumReadOnly.Size = new System.Drawing.Size(55, 17);
            this.chkAlbumReadOnly.TabIndex = 2;
            this.chkAlbumReadOnly.Text = "Album";
            this.chkAlbumReadOnly.UseVisualStyleBackColor = true;
            this.chkAlbumReadOnly.CheckedChanged += new System.EventHandler(this.chkAlbumReadOnly_CheckedChanged);
            // 
            // chkArtistReadOnly
            // 
            this.chkArtistReadOnly.AutoSize = true;
            this.chkArtistReadOnly.Location = new System.Drawing.Point(26, 41);
            this.chkArtistReadOnly.Name = "chkArtistReadOnly";
            this.chkArtistReadOnly.Size = new System.Drawing.Size(49, 17);
            this.chkArtistReadOnly.TabIndex = 1;
            this.chkArtistReadOnly.Text = "Artist";
            this.chkArtistReadOnly.UseVisualStyleBackColor = true;
            this.chkArtistReadOnly.CheckedChanged += new System.EventHandler(this.chkArtistReadOnly_CheckedChanged);
            // 
            // lblStaticFields
            // 
            this.lblStaticFields.AutoSize = true;
            this.lblStaticFields.Location = new System.Drawing.Point(6, 20);
            this.lblStaticFields.Name = "lblStaticFields";
            this.lblStaticFields.Size = new System.Drawing.Size(179, 13);
            this.lblStaticFields.TabIndex = 0;
            this.lblStaticFields.Text = "Make the following fields Read Only:";
            // 
            // grpOtherMisc
            // 
            this.grpOtherMisc.Controls.Add(this.chkToolTips);
            this.grpOtherMisc.Controls.Add(this.chkLyricsBrowser);
            this.grpOtherMisc.Controls.Add(this.chkRemember);
            this.grpOtherMisc.Controls.Add(this.chkPrompt);
            this.grpOtherMisc.Location = new System.Drawing.Point(6, 369);
            this.grpOtherMisc.Name = "grpOtherMisc";
            this.grpOtherMisc.Size = new System.Drawing.Size(255, 104);
            this.grpOtherMisc.TabIndex = 18;
            this.grpOtherMisc.TabStop = false;
            this.grpOtherMisc.Text = "Other";
            // 
            // chkToolTips
            // 
            this.chkToolTips.AutoSize = true;
            this.chkToolTips.Location = new System.Drawing.Point(6, 76);
            this.chkToolTips.Name = "chkToolTips";
            this.chkToolTips.Size = new System.Drawing.Size(189, 17);
            this.chkToolTips.TabIndex = 4;
            this.chkToolTips.Text = "Show detailed tooltips in the file list";
            this.chkToolTips.UseVisualStyleBackColor = true;
            this.chkToolTips.CheckedChanged += new System.EventHandler(this.chkToolTips_CheckedChanged);
            // 
            // chkLyricsBrowser
            // 
            this.chkLyricsBrowser.AutoSize = true;
            this.chkLyricsBrowser.Location = new System.Drawing.Point(6, 57);
            this.chkLyricsBrowser.Name = "chkLyricsBrowser";
            this.chkLyricsBrowser.Size = new System.Drawing.Size(206, 17);
            this.chkLyricsBrowser.TabIndex = 3;
            this.chkLyricsBrowser.Text = "Use internal web browser for searches";
            this.chkLyricsBrowser.UseVisualStyleBackColor = true;
            this.chkLyricsBrowser.CheckedChanged += new System.EventHandler(this.chkLyricsBrowser_CheckedChanged);
            // 
            // chkRemember
            // 
            this.chkRemember.AutoSize = true;
            this.chkRemember.Location = new System.Drawing.Point(6, 38);
            this.chkRemember.Name = "chkRemember";
            this.chkRemember.Size = new System.Drawing.Size(173, 17);
            this.chkRemember.TabIndex = 2;
            this.chkRemember.Text = "Remember last selected playlist";
            this.chkRemember.UseVisualStyleBackColor = true;
            this.chkRemember.CheckedChanged += new System.EventHandler(this.chkRemember_CheckedChanged);
            // 
            // chkPrompt
            // 
            this.chkPrompt.AutoSize = true;
            this.chkPrompt.Location = new System.Drawing.Point(6, 19);
            this.chkPrompt.Name = "chkPrompt";
            this.chkPrompt.Size = new System.Drawing.Size(134, 17);
            this.chkPrompt.TabIndex = 0;
            this.chkPrompt.Text = "Prompt on file changes";
            this.chkPrompt.UseVisualStyleBackColor = true;
            this.chkPrompt.CheckedChanged += new System.EventHandler(this.chkPrompt_CheckedChanged);
            // 
            // grpFiltering
            // 
            this.grpFiltering.Controls.Add(this.chkUpdatedLyricsFilter);
            this.grpFiltering.Controls.Add(this.chkFilterVideo);
            this.grpFiltering.Controls.Add(this.chkFilterImages);
            this.grpFiltering.Controls.Add(this.lblFilteringOptions);
            this.grpFiltering.Location = new System.Drawing.Point(6, 300);
            this.grpFiltering.Name = "grpFiltering";
            this.grpFiltering.Size = new System.Drawing.Size(255, 63);
            this.grpFiltering.TabIndex = 17;
            this.grpFiltering.TabStop = false;
            this.grpFiltering.Text = "Filtering";
            // 
            // chkUpdatedLyricsFilter
            // 
            this.chkUpdatedLyricsFilter.AutoSize = true;
            this.chkUpdatedLyricsFilter.Location = new System.Drawing.Point(142, 40);
            this.chkUpdatedLyricsFilter.Name = "chkUpdatedLyricsFilter";
            this.chkUpdatedLyricsFilter.Size = new System.Drawing.Size(91, 17);
            this.chkUpdatedLyricsFilter.TabIndex = 3;
            this.chkUpdatedLyricsFilter.Text = "Updated Files";
            this.chkUpdatedLyricsFilter.UseVisualStyleBackColor = true;
            this.chkUpdatedLyricsFilter.CheckedChanged += new System.EventHandler(this.chkUpdatedLyricsFilter_CheckedChanged);
            // 
            // chkFilterVideo
            // 
            this.chkFilterVideo.AutoSize = true;
            this.chkFilterVideo.Location = new System.Drawing.Point(83, 40);
            this.chkFilterVideo.Name = "chkFilterVideo";
            this.chkFilterVideo.Size = new System.Drawing.Size(53, 17);
            this.chkFilterVideo.TabIndex = 2;
            this.chkFilterVideo.Text = "Video";
            this.chkFilterVideo.UseVisualStyleBackColor = true;
            this.chkFilterVideo.CheckedChanged += new System.EventHandler(this.chkFilterVideo_CheckedChanged);
            // 
            // chkFilterImages
            // 
            this.chkFilterImages.AutoSize = true;
            this.chkFilterImages.Location = new System.Drawing.Point(21, 40);
            this.chkFilterImages.Name = "chkFilterImages";
            this.chkFilterImages.Size = new System.Drawing.Size(60, 17);
            this.chkFilterImages.TabIndex = 1;
            this.chkFilterImages.Text = "Images";
            this.chkFilterImages.UseVisualStyleBackColor = true;
            this.chkFilterImages.CheckedChanged += new System.EventHandler(this.chkFilterImages_CheckedChanged);
            // 
            // lblFilteringOptions
            // 
            this.lblFilteringOptions.AutoSize = true;
            this.lblFilteringOptions.Location = new System.Drawing.Point(6, 17);
            this.lblFilteringOptions.Name = "lblFilteringOptions";
            this.lblFilteringOptions.Size = new System.Drawing.Size(52, 13);
            this.lblFilteringOptions.TabIndex = 0;
            this.lblFilteringOptions.Text = "Filter Out:";
            // 
            // grpCustomFields
            // 
            this.grpCustomFields.Controls.Add(this.chkC6ReadOnly);
            this.grpCustomFields.Controls.Add(this.chkC5ReadOnly);
            this.grpCustomFields.Controls.Add(this.chkC4ReadOnly);
            this.grpCustomFields.Controls.Add(this.chkC1ReadOnly);
            this.grpCustomFields.Controls.Add(this.chkC3ReadOnly);
            this.grpCustomFields.Controls.Add(this.chkC2ReadOnly);
            this.grpCustomFields.Controls.Add(this.lblReadOnly);
            this.grpCustomFields.Controls.Add(this.lblCustom5);
            this.grpCustomFields.Controls.Add(this.lblCustom6);
            this.grpCustomFields.Controls.Add(this.cboCustom6);
            this.grpCustomFields.Controls.Add(this.cboCustom5);
            this.grpCustomFields.Controls.Add(this.lblCustom4);
            this.grpCustomFields.Controls.Add(this.lblCustom3);
            this.grpCustomFields.Controls.Add(this.lblCustom2);
            this.grpCustomFields.Controls.Add(this.lblCustom1);
            this.grpCustomFields.Controls.Add(this.cboCustom4);
            this.grpCustomFields.Controls.Add(this.cboCustom3);
            this.grpCustomFields.Controls.Add(this.cboCustom2);
            this.grpCustomFields.Controls.Add(this.cboCustom1);
            this.grpCustomFields.Location = new System.Drawing.Point(6, 19);
            this.grpCustomFields.Name = "grpCustomFields";
            this.grpCustomFields.Size = new System.Drawing.Size(255, 204);
            this.grpCustomFields.TabIndex = 16;
            this.grpCustomFields.TabStop = false;
            this.grpCustomFields.Text = "Custom Fields";
            // 
            // chkC6ReadOnly
            // 
            this.chkC6ReadOnly.AutoSize = true;
            this.chkC6ReadOnly.Enabled = false;
            this.chkC6ReadOnly.Location = new System.Drawing.Point(213, 173);
            this.chkC6ReadOnly.Name = "chkC6ReadOnly";
            this.chkC6ReadOnly.Size = new System.Drawing.Size(15, 14);
            this.chkC6ReadOnly.TabIndex = 27;
            this.chkC6ReadOnly.UseVisualStyleBackColor = true;
            this.chkC6ReadOnly.CheckedChanged += new System.EventHandler(this.chkC6ReadOnly_CheckedChanged);
            // 
            // chkC5ReadOnly
            // 
            this.chkC5ReadOnly.AutoSize = true;
            this.chkC5ReadOnly.Enabled = false;
            this.chkC5ReadOnly.Location = new System.Drawing.Point(213, 145);
            this.chkC5ReadOnly.Name = "chkC5ReadOnly";
            this.chkC5ReadOnly.Size = new System.Drawing.Size(15, 14);
            this.chkC5ReadOnly.TabIndex = 26;
            this.chkC5ReadOnly.UseVisualStyleBackColor = true;
            this.chkC5ReadOnly.CheckedChanged += new System.EventHandler(this.chkC5ReadOnly_CheckedChanged);
            // 
            // chkC4ReadOnly
            // 
            this.chkC4ReadOnly.AutoSize = true;
            this.chkC4ReadOnly.Enabled = false;
            this.chkC4ReadOnly.Location = new System.Drawing.Point(213, 119);
            this.chkC4ReadOnly.Name = "chkC4ReadOnly";
            this.chkC4ReadOnly.Size = new System.Drawing.Size(15, 14);
            this.chkC4ReadOnly.TabIndex = 25;
            this.chkC4ReadOnly.UseVisualStyleBackColor = true;
            this.chkC4ReadOnly.CheckedChanged += new System.EventHandler(this.chkC4ReadOnly_CheckedChanged);
            // 
            // chkC1ReadOnly
            // 
            this.chkC1ReadOnly.AutoSize = true;
            this.chkC1ReadOnly.Location = new System.Drawing.Point(213, 37);
            this.chkC1ReadOnly.Name = "chkC1ReadOnly";
            this.chkC1ReadOnly.Size = new System.Drawing.Size(15, 14);
            this.chkC1ReadOnly.TabIndex = 22;
            this.chkC1ReadOnly.UseVisualStyleBackColor = true;
            this.chkC1ReadOnly.CheckedChanged += new System.EventHandler(this.chkC1ReadOnly_CheckedChanged);
            // 
            // chkC3ReadOnly
            // 
            this.chkC3ReadOnly.AutoSize = true;
            this.chkC3ReadOnly.Enabled = false;
            this.chkC3ReadOnly.Location = new System.Drawing.Point(213, 91);
            this.chkC3ReadOnly.Name = "chkC3ReadOnly";
            this.chkC3ReadOnly.Size = new System.Drawing.Size(15, 14);
            this.chkC3ReadOnly.TabIndex = 24;
            this.chkC3ReadOnly.UseVisualStyleBackColor = true;
            this.chkC3ReadOnly.CheckedChanged += new System.EventHandler(this.chkC3ReadOnly_CheckedChanged);
            // 
            // chkC2ReadOnly
            // 
            this.chkC2ReadOnly.AutoSize = true;
            this.chkC2ReadOnly.Enabled = false;
            this.chkC2ReadOnly.Location = new System.Drawing.Point(213, 64);
            this.chkC2ReadOnly.Name = "chkC2ReadOnly";
            this.chkC2ReadOnly.Size = new System.Drawing.Size(15, 14);
            this.chkC2ReadOnly.TabIndex = 23;
            this.chkC2ReadOnly.UseVisualStyleBackColor = true;
            this.chkC2ReadOnly.CheckedChanged += new System.EventHandler(this.chkC2ReadOnly_CheckedChanged);
            // 
            // lblReadOnly
            // 
            this.lblReadOnly.AutoSize = true;
            this.lblReadOnly.Location = new System.Drawing.Point(192, 16);
            this.lblReadOnly.Name = "lblReadOnly";
            this.lblReadOnly.Size = new System.Drawing.Size(57, 13);
            this.lblReadOnly.TabIndex = 21;
            this.lblReadOnly.Text = "Read Only";
            // 
            // lblCustom5
            // 
            this.lblCustom5.AutoSize = true;
            this.lblCustom5.Enabled = false;
            this.lblCustom5.Location = new System.Drawing.Point(6, 145);
            this.lblCustom5.Name = "lblCustom5";
            this.lblCustom5.Size = new System.Drawing.Size(51, 13);
            this.lblCustom5.TabIndex = 17;
            this.lblCustom5.Text = "Custom 5";
            // 
            // lblCustom6
            // 
            this.lblCustom6.AutoSize = true;
            this.lblCustom6.Enabled = false;
            this.lblCustom6.Location = new System.Drawing.Point(6, 173);
            this.lblCustom6.Name = "lblCustom6";
            this.lblCustom6.Size = new System.Drawing.Size(51, 13);
            this.lblCustom6.TabIndex = 18;
            this.lblCustom6.Text = "Custom 6";
            // 
            // cboCustom6
            // 
            this.cboCustom6.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustom6.Enabled = false;
            this.cboCustom6.FormattingEnabled = true;
            this.cboCustom6.Location = new System.Drawing.Point(63, 169);
            this.cboCustom6.Name = "cboCustom6";
            this.cboCustom6.Size = new System.Drawing.Size(144, 21);
            this.cboCustom6.TabIndex = 19;
            this.cboCustom6.SelectedIndexChanged += new System.EventHandler(this.cboCustom6_SelectedIndexChanged);
            // 
            // cboCustom5
            // 
            this.cboCustom5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustom5.Enabled = false;
            this.cboCustom5.FormattingEnabled = true;
            this.cboCustom5.Location = new System.Drawing.Point(63, 142);
            this.cboCustom5.Name = "cboCustom5";
            this.cboCustom5.Size = new System.Drawing.Size(144, 21);
            this.cboCustom5.TabIndex = 20;
            this.cboCustom5.SelectedIndexChanged += new System.EventHandler(this.cboCustom5_SelectedIndexChanged);
            // 
            // lblCustom4
            // 
            this.lblCustom4.AutoSize = true;
            this.lblCustom4.Enabled = false;
            this.lblCustom4.Location = new System.Drawing.Point(6, 119);
            this.lblCustom4.Name = "lblCustom4";
            this.lblCustom4.Size = new System.Drawing.Size(51, 13);
            this.lblCustom4.TabIndex = 8;
            this.lblCustom4.Text = "Custom 4";
            // 
            // lblCustom3
            // 
            this.lblCustom3.AutoSize = true;
            this.lblCustom3.Enabled = false;
            this.lblCustom3.Location = new System.Drawing.Point(6, 91);
            this.lblCustom3.Name = "lblCustom3";
            this.lblCustom3.Size = new System.Drawing.Size(51, 13);
            this.lblCustom3.TabIndex = 7;
            this.lblCustom3.Text = "Custom 3";
            // 
            // lblCustom2
            // 
            this.lblCustom2.AutoSize = true;
            this.lblCustom2.Enabled = false;
            this.lblCustom2.Location = new System.Drawing.Point(6, 67);
            this.lblCustom2.Name = "lblCustom2";
            this.lblCustom2.Size = new System.Drawing.Size(51, 13);
            this.lblCustom2.TabIndex = 6;
            this.lblCustom2.Text = "Custom 2";
            // 
            // lblCustom1
            // 
            this.lblCustom1.AutoSize = true;
            this.lblCustom1.Location = new System.Drawing.Point(6, 37);
            this.lblCustom1.Name = "lblCustom1";
            this.lblCustom1.Size = new System.Drawing.Size(51, 13);
            this.lblCustom1.TabIndex = 5;
            this.lblCustom1.Text = "Custom 1";
            // 
            // cboCustom4
            // 
            this.cboCustom4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustom4.Enabled = false;
            this.cboCustom4.FormattingEnabled = true;
            this.cboCustom4.Location = new System.Drawing.Point(63, 115);
            this.cboCustom4.Name = "cboCustom4";
            this.cboCustom4.Size = new System.Drawing.Size(144, 21);
            this.cboCustom4.TabIndex = 4;
            this.cboCustom4.SelectedIndexChanged += new System.EventHandler(this.cboCustom4_SelectedIndexChanged);
            // 
            // cboCustom3
            // 
            this.cboCustom3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustom3.Enabled = false;
            this.cboCustom3.FormattingEnabled = true;
            this.cboCustom3.Location = new System.Drawing.Point(63, 88);
            this.cboCustom3.Name = "cboCustom3";
            this.cboCustom3.Size = new System.Drawing.Size(144, 21);
            this.cboCustom3.TabIndex = 3;
            this.cboCustom3.SelectedIndexChanged += new System.EventHandler(this.cboCustom3_SelectedIndexChanged);
            // 
            // cboCustom2
            // 
            this.cboCustom2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustom2.Enabled = false;
            this.cboCustom2.FormattingEnabled = true;
            this.cboCustom2.Location = new System.Drawing.Point(63, 61);
            this.cboCustom2.Name = "cboCustom2";
            this.cboCustom2.Size = new System.Drawing.Size(144, 21);
            this.cboCustom2.TabIndex = 2;
            this.cboCustom2.SelectedIndexChanged += new System.EventHandler(this.cboCustom2_SelectedIndexChanged);
            // 
            // cboCustom1
            // 
            this.cboCustom1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustom1.FormattingEnabled = true;
            this.cboCustom1.Location = new System.Drawing.Point(63, 34);
            this.cboCustom1.Name = "cboCustom1";
            this.cboCustom1.Size = new System.Drawing.Size(144, 21);
            this.cboCustom1.TabIndex = 1;
            this.cboCustom1.SelectedIndexChanged += new System.EventHandler(this.cboCustom1_SelectedIndexChanged);
            // 
            // grpSearchProviders
            // 
            this.grpSearchProviders.Controls.Add(this.label2);
            this.grpSearchProviders.Controls.Add(this.label1);
            this.grpSearchProviders.Controls.Add(this.btnEditSearchProvider);
            this.grpSearchProviders.Controls.Add(this.btnDeleteSearchProvider);
            this.grpSearchProviders.Controls.Add(this.btnNewSearchProvider);
            this.grpSearchProviders.Controls.Add(this.lstSearchProviders);
            this.grpSearchProviders.Location = new System.Drawing.Point(142, 12);
            this.grpSearchProviders.Name = "grpSearchProviders";
            this.grpSearchProviders.Size = new System.Drawing.Size(267, 314);
            this.grpSearchProviders.TabIndex = 19;
            this.grpSearchProviders.TabStop = false;
            this.grpSearchProviders.Text = "Lyrics Sites";
            this.grpSearchProviders.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(21, 294);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "between sites.";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 281);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(209, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "*Right click on the Search button to switch";
            // 
            // btnEditSearchProvider
            // 
            this.btnEditSearchProvider.Enabled = false;
            this.btnEditSearchProvider.Location = new System.Drawing.Point(105, 250);
            this.btnEditSearchProvider.Name = "btnEditSearchProvider";
            this.btnEditSearchProvider.Size = new System.Drawing.Size(75, 23);
            this.btnEditSearchProvider.TabIndex = 3;
            this.btnEditSearchProvider.Text = "Edit";
            this.btnEditSearchProvider.UseVisualStyleBackColor = true;
            this.btnEditSearchProvider.Click += new System.EventHandler(this.btnEditSearchProvider_Click);
            // 
            // btnDeleteSearchProvider
            // 
            this.btnDeleteSearchProvider.Enabled = false;
            this.btnDeleteSearchProvider.Location = new System.Drawing.Point(186, 250);
            this.btnDeleteSearchProvider.Name = "btnDeleteSearchProvider";
            this.btnDeleteSearchProvider.Size = new System.Drawing.Size(75, 23);
            this.btnDeleteSearchProvider.TabIndex = 2;
            this.btnDeleteSearchProvider.Text = "Delete";
            this.btnDeleteSearchProvider.UseVisualStyleBackColor = true;
            this.btnDeleteSearchProvider.Click += new System.EventHandler(this.btnDeleteSearchProvider_Click);
            // 
            // btnNewSearchProvider
            // 
            this.btnNewSearchProvider.Location = new System.Drawing.Point(6, 250);
            this.btnNewSearchProvider.Name = "btnNewSearchProvider";
            this.btnNewSearchProvider.Size = new System.Drawing.Size(75, 23);
            this.btnNewSearchProvider.TabIndex = 1;
            this.btnNewSearchProvider.Text = "New...";
            this.btnNewSearchProvider.UseVisualStyleBackColor = true;
            this.btnNewSearchProvider.Click += new System.EventHandler(this.btnNewSearchProvider_Click);
            // 
            // lstSearchProviders
            // 
            this.lstSearchProviders.FormattingEnabled = true;
            this.lstSearchProviders.Location = new System.Drawing.Point(6, 19);
            this.lstSearchProviders.Name = "lstSearchProviders";
            this.lstSearchProviders.Size = new System.Drawing.Size(255, 225);
            this.lstSearchProviders.TabIndex = 0;
            this.lstSearchProviders.DoubleClick += new System.EventHandler(this.lstSearchProviders_DoubleClick);
            this.lstSearchProviders.SelectedIndexChanged += new System.EventHandler(this.lstSearchProviders_SelectedIndexChanged);
            // 
            // openFileDialog
            // 
            this.openFileDialog.DefaultExt = "txt";
            this.openFileDialog.FileName = "alwayscap.txt";
            this.openFileDialog.Filter = "\"Text files|*.txt|All files|*.*\"";
            // 
            // frmOptions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(418, 535);
            this.Controls.Add(this.grpMisc);
            this.Controls.Add(this.pnlOptions);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.grpSearchProviders);
            this.Controls.Add(this.grpTools);
            this.Controls.Add(this.grpColorStatus);
            this.Controls.Add(this.grpAutoCorrect);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmOptions";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Options";
            this.TopMost = true;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmOptions_FormClosed);
            this.Load += new System.EventHandler(this.frmOptions_Load);
            this.grpColors.ResumeLayout(false);
            this.grpColors.PerformLayout();
            this.grpStatus.ResumeLayout(false);
            this.grpStatus.PerformLayout();
            this.grpHeaderFooter.ResumeLayout(false);
            this.grpHeaderFooter.PerformLayout();
            this.grpOtherTools.ResumeLayout(false);
            this.grpOtherTools.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udIndent)).EndInit();
            this.grpAutoCorrect.ResumeLayout(false);
            this.grpOther.ResumeLayout(false);
            this.grpOther.PerformLayout();
            this.grpIndentation.ResumeLayout(false);
            this.grpIndentation.PerformLayout();
            this.grpCapitalization.ResumeLayout(false);
            this.grpCapitalization.PerformLayout();
            this.grpSpacing.ResumeLayout(false);
            this.grpSpacing.PerformLayout();
            this.grpLegend.ResumeLayout(false);
            this.grpLegend.PerformLayout();
            this.grpCapitalizationOptions.ResumeLayout(false);
            this.grpCapitalizationOptions.PerformLayout();
            this.pnlOptions.ResumeLayout(false);
            this.pnlOptions.PerformLayout();
            this.tlsOptions.ResumeLayout(false);
            this.tlsOptions.PerformLayout();
            this.grpColorStatus.ResumeLayout(false);
            this.grpTools.ResumeLayout(false);
            this.grpMisc.ResumeLayout(false);
            this.grpStaticFields.ResumeLayout(false);
            this.grpStaticFields.PerformLayout();
            this.grpOtherMisc.ResumeLayout(false);
            this.grpOtherMisc.PerformLayout();
            this.grpFiltering.ResumeLayout(false);
            this.grpFiltering.PerformLayout();
            this.grpCustomFields.ResumeLayout(false);
            this.grpCustomFields.PerformLayout();
            this.grpSearchProviders.ResumeLayout(false);
            this.grpSearchProviders.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpColors;
        private System.Windows.Forms.Label lblLyricsUpdated;
        private System.Windows.Forms.Button btnLyricsUpdatedColor;
        private System.Windows.Forms.Button btnNoLyricsColor;
        private System.Windows.Forms.Button btnHasLyricsColor;
        private System.Windows.Forms.Label lblHasLyrics;
        private System.Windows.Forms.Label lblNoLyrics;
        private System.Windows.Forms.CheckBox chkUseColors;
        private System.Windows.Forms.GroupBox grpStatus;
        private System.Windows.Forms.Label lblSaveUpdateDesc1;
        private System.Windows.Forms.Button btnDatabaseField;
        private System.Windows.Forms.CheckBox chkSaveViewedStatus;
        private System.Windows.Forms.Button btnPurge;
        private System.Windows.Forms.GroupBox grpHeaderFooter;
        private System.Windows.Forms.GroupBox grpOtherTools;
        private System.Windows.Forms.TextBox txtFooter;
        private System.Windows.Forms.TextBox txtHeader;
        private System.Windows.Forms.Label lblSetFooter;
        private System.Windows.Forms.Label lblSetHeader;
        private System.Windows.Forms.ComboBox cboChooseDictionary;
        private System.Windows.Forms.Label lblChooseDictionary;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.GroupBox grpAutoCorrect;
        private System.Windows.Forms.CheckBox chkAddFooter;
        private System.Windows.Forms.CheckBox chkAddHeader;
        private System.Windows.Forms.CheckBox chkCheckSpelling;
        private System.Windows.Forms.CheckBox chkFixLineFeeds;
        private System.Windows.Forms.ColorDialog dlgColor;
        private System.Windows.Forms.GroupBox grpSpacing;
        private System.Windows.Forms.CheckBox chkCleanSpacing;
        private System.Windows.Forms.RadioButton rdoRemoveExtraSpacingLeaveStanzas;
        private System.Windows.Forms.RadioButton rdoRemoveAllExtraSpacing;
        private System.Windows.Forms.GroupBox grpOther;
        private System.Windows.Forms.GroupBox grpIndentation;
        private System.Windows.Forms.RadioButton rdoDecreaseIndent;
        private System.Windows.Forms.RadioButton rdoIncreaseIndent;
        private System.Windows.Forms.CheckBox chkChangeIndentation;
        private System.Windows.Forms.GroupBox grpCapitalization;
        private System.Windows.Forms.RadioButton rdoLowerAll;
        private System.Windows.Forms.RadioButton rdoCapAll;
        private System.Windows.Forms.RadioButton rdoTitleCase;
        private System.Windows.Forms.RadioButton rdoSentenceCase;
        private System.Windows.Forms.CheckBox chkFixCapitalization;
        private System.Windows.Forms.GroupBox grpLegend;
        private System.Windows.Forms.GroupBox grpCapitalizationOptions;
        private System.Windows.Forms.CheckBox chkColorLegend;
        private System.Windows.Forms.Label lblLeaveCapped;
        private System.Windows.Forms.TextBox txtLeaveCapped;
        private System.Windows.Forms.Panel pnlOptions;
        private System.Windows.Forms.ToolStrip tlsOptions;
        private System.Windows.Forms.ToolStripButton btnColorStatus;
        private System.Windows.Forms.ToolStripButton btnAutoCorrect;
        private System.Windows.Forms.ToolStripButton btnTools;
        private System.Windows.Forms.ToolStripButton btnMisc;
        private System.Windows.Forms.GroupBox grpColorStatus;
        private System.Windows.Forms.GroupBox grpTools;
        private System.Windows.Forms.GroupBox grpMisc;
        private System.Windows.Forms.GroupBox grpCustomFields;
        private System.Windows.Forms.Label lblCustom5;
        private System.Windows.Forms.Label lblCustom6;
        private System.Windows.Forms.ComboBox cboCustom6;
        private System.Windows.Forms.ComboBox cboCustom5;
        private System.Windows.Forms.Label lblCustom4;
        private System.Windows.Forms.Label lblCustom3;
        private System.Windows.Forms.Label lblCustom2;
        private System.Windows.Forms.Label lblCustom1;
        private System.Windows.Forms.ComboBox cboCustom4;
        private System.Windows.Forms.ComboBox cboCustom3;
        private System.Windows.Forms.ComboBox cboCustom2;
        private System.Windows.Forms.ComboBox cboCustom1;
        private System.Windows.Forms.GroupBox grpFiltering;
        private System.Windows.Forms.CheckBox chkFilterVideo;
        private System.Windows.Forms.CheckBox chkFilterImages;
        private System.Windows.Forms.Label lblFilteringOptions;
        private System.Windows.Forms.GroupBox grpOtherMisc;
        private System.Windows.Forms.CheckBox chkPrompt;
        private System.Windows.Forms.CheckBox chkRemember;
        private System.Windows.Forms.CheckBox chkC6ReadOnly;
        private System.Windows.Forms.CheckBox chkC5ReadOnly;
        private System.Windows.Forms.CheckBox chkC4ReadOnly;
        private System.Windows.Forms.CheckBox chkC1ReadOnly;
        private System.Windows.Forms.CheckBox chkC3ReadOnly;
        private System.Windows.Forms.CheckBox chkC2ReadOnly;
        private System.Windows.Forms.Label lblReadOnly;
        private System.Windows.Forms.GroupBox grpStaticFields;
        private System.Windows.Forms.CheckBox chkNameReadOnly;
        private System.Windows.Forms.CheckBox chkAlbumReadOnly;
        private System.Windows.Forms.CheckBox chkArtistReadOnly;
        private System.Windows.Forms.Label lblStaticFields;
        private System.Windows.Forms.CheckBox chkUpdatedLyricsFilter;
        private System.Windows.Forms.Label lblSaveUpdateDesc2;
        private System.Windows.Forms.Label lblSaveUpdateDesc5;
        private System.Windows.Forms.Label lblSaveUpdateDesc4;
        private System.Windows.Forms.Label lblSaveUpdateDesc3;
        private System.Windows.Forms.CheckBox chkStripBracketedText;
        private System.Windows.Forms.CheckBox chkFixQuotes;
        private System.Windows.Forms.CheckBox chkToolTips;
        private System.Windows.Forms.CheckBox chkLyricsBrowser;
        private System.Windows.Forms.ToolStripButton btnSearchProviders;
        private System.Windows.Forms.GroupBox grpSearchProviders;
        private System.Windows.Forms.Button btnDeleteSearchProvider;
        private System.Windows.Forms.Button btnNewSearchProvider;
        public System.Windows.Forms.ListBox lstSearchProviders;
        private System.Windows.Forms.Button btnEditSearchProvider;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnImport;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.Label lblInstrumentalText;
        private System.Windows.Forms.TextBox txtInstrumental;
        private System.Windows.Forms.Label lblSetIndentationSize;
        private System.Windows.Forms.NumericUpDown udIndent;
        private System.Windows.Forms.CheckBox chkBraces;
        private System.Windows.Forms.CheckBox chkBrackets;
        private System.Windows.Forms.Label lblStripBrackets;
        private System.Windows.Forms.CheckBox chkParenthesis;

    }
}