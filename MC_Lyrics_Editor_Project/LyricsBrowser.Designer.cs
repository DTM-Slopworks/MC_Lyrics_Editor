namespace MC_Lyrics_Editor
{
    partial class LyricsBrowser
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LyricsBrowser));
            this.brwsrLyrics = new System.Windows.Forms.WebBrowser();
            this.tlsBrowser = new System.Windows.Forms.ToolStrip();
            this.btnBack = new System.Windows.Forms.ToolStripButton();
            this.btnForward = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.btnAddSearchSite = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.btnUseThese = new System.Windows.Forms.ToolStripButton();
            this.btnSearchSites = new System.Windows.Forms.ToolStripDropDownButton();
            this.txtURL = new System.Windows.Forms.ToolStripTextBox();
            this.btnGo = new System.Windows.Forms.ToolStripButton();
            this.lblInstructions = new System.Windows.Forms.Label();
            this.tlsBrowser.SuspendLayout();
            this.SuspendLayout();
            // 
            // brwsrLyrics
            // 
            this.brwsrLyrics.AllowWebBrowserDrop = false;
            this.brwsrLyrics.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.brwsrLyrics.Location = new System.Drawing.Point(0, 67);
            this.brwsrLyrics.MinimumSize = new System.Drawing.Size(20, 20);
            this.brwsrLyrics.Name = "brwsrLyrics";
            this.brwsrLyrics.Size = new System.Drawing.Size(753, 500);
            this.brwsrLyrics.TabIndex = 0;
            this.brwsrLyrics.DocumentCompleted += new System.Windows.Forms.WebBrowserDocumentCompletedEventHandler(this.brwsrLyrics_DocumentCompleted);
            // 
            // tlsBrowser
            // 
            this.tlsBrowser.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsBrowser.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnBack,
            this.btnForward,
            this.toolStripSeparator1,
            this.btnAddSearchSite,
            this.toolStripSeparator2,
            this.btnUseThese,
            this.btnSearchSites,
            this.txtURL,
            this.btnGo});
            this.tlsBrowser.Location = new System.Drawing.Point(0, 0);
            this.tlsBrowser.Name = "tlsBrowser";
            this.tlsBrowser.Padding = new System.Windows.Forms.Padding(5, 0, 1, 0);
            this.tlsBrowser.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.tlsBrowser.Size = new System.Drawing.Size(752, 31);
            this.tlsBrowser.TabIndex = 2;
            this.tlsBrowser.Text = "toolStrip1";
            // 
            // btnBack
            // 
            this.btnBack.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnBack.Image = global::MC_Lyrics_Editor.Properties.Resources.arrowleft_green_24_h;
            this.btnBack.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btnBack.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(28, 28);
            this.btnBack.Text = "Back";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnForward
            // 
            this.btnForward.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnForward.Image = global::MC_Lyrics_Editor.Properties.Resources.arrowright_green_24_h;
            this.btnForward.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btnForward.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnForward.Name = "btnForward";
            this.btnForward.Size = new System.Drawing.Size(28, 28);
            this.btnForward.Text = "Forward";
            this.btnForward.Click += new System.EventHandler(this.btnForward_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 31);
            // 
            // btnAddSearchSite
            // 
            this.btnAddSearchSite.Image = global::MC_Lyrics_Editor.Properties.Resources.plus24_h;
            this.btnAddSearchSite.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btnAddSearchSite.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnAddSearchSite.Name = "btnAddSearchSite";
            this.btnAddSearchSite.Size = new System.Drawing.Size(187, 28);
            this.btnAddSearchSite.Text = "Add This Site To Lyrics Sites List";
            this.btnAddSearchSite.Click += new System.EventHandler(this.btnAddSearchSite_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 31);
            // 
            // btnUseThese
            // 
            this.btnUseThese.Image = global::MC_Lyrics_Editor.Properties.Resources.tick_24_h;
            this.btnUseThese.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btnUseThese.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnUseThese.Name = "btnUseThese";
            this.btnUseThese.Size = new System.Drawing.Size(115, 28);
            this.btnUseThese.Text = "Use These Lyrics";
            this.btnUseThese.Click += new System.EventHandler(this.btnUseThese_Click);
            // 
            // btnSearchSites
            // 
            this.btnSearchSites.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnSearchSites.Image = global::MC_Lyrics_Editor.Properties.Resources.search_24_h;
            this.btnSearchSites.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnSearchSites.Name = "btnSearchSites";
            this.btnSearchSites.Size = new System.Drawing.Size(29, 28);
            this.btnSearchSites.Text = "Lyrics Sites";
            this.btnSearchSites.ToolTipText = "Search other lyrics site";
            this.btnSearchSites.DropDownItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.btnSearchSites_DropDownItemClicked);
            // 
            // txtURL
            // 
            this.txtURL.Name = "txtURL";
            this.txtURL.Size = new System.Drawing.Size(100, 31);
            // 
            // btnGo
            // 
            this.btnGo.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.btnGo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnGo.Image = ((System.Drawing.Image)(resources.GetObject("btnGo.Image")));
            this.btnGo.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnGo.Name = "btnGo";
            this.btnGo.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btnGo.Size = new System.Drawing.Size(23, 28);
            this.btnGo.Text = "Go";
            // 
            // lblInstructions
            // 
            this.lblInstructions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblInstructions.AutoSize = true;
            this.lblInstructions.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstructions.Location = new System.Drawing.Point(204, 31);
            this.lblInstructions.Name = "lblInstructions";
            this.lblInstructions.Size = new System.Drawing.Size(344, 20);
            this.lblInstructions.TabIndex = 3;
            this.lblInstructions.Text = "Select lyrics below then click \"Use These Lyrics\"";
            // 
            // LyricsBrowser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(752, 566);
            this.Controls.Add(this.lblInstructions);
            this.Controls.Add(this.tlsBrowser);
            this.Controls.Add(this.brwsrLyrics);
            this.Name = "LyricsBrowser";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lyrics Browser";
            this.TopMost = true;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Resize += new System.EventHandler(this.LyricsBrowser_Resize);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.LyricsBrowser_FormClosing);
            this.Load += new System.EventHandler(this.LyricsBrowser_Load);
            this.tlsBrowser.ResumeLayout(false);
            this.tlsBrowser.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip tlsBrowser;
        private System.Windows.Forms.ToolStripButton btnBack;
        private System.Windows.Forms.ToolStripButton btnForward;
        private System.Windows.Forms.ToolStripButton btnUseThese;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.Label lblInstructions;
        private System.Windows.Forms.ToolStripButton btnAddSearchSite;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripTextBox txtURL;
        private System.Windows.Forms.ToolStripButton btnGo;
        public System.Windows.Forms.WebBrowser brwsrLyrics;
        public System.Windows.Forms.ToolStripDropDownButton btnSearchSites;
    }
}