namespace MC_Lyrics_Editor
{
    partial class NewSearchProvider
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
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtURL = new System.Windows.Forms.TextBox();
            this.btnArtist = new System.Windows.Forms.Button();
            this.btnName = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblName = new System.Windows.Forms.Label();
            this.lblURL = new System.Windows.Forms.Label();
            this.btnAlbum = new System.Windows.Forms.Button();
            this.pnlHelp = new System.Windows.Forms.Panel();
            this.lblInst1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblInst4 = new System.Windows.Forms.Label();
            this.lblInst3 = new System.Windows.Forms.Label();
            this.lblInst2 = new System.Windows.Forms.Label();
            this.btnHelp = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.chkRemoveSpaces = new System.Windows.Forms.CheckBox();
            this.pnlHelp.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(54, 82);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(187, 20);
            this.txtName.TabIndex = 0;
            this.txtName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtName_KeyPress);
            // 
            // txtURL
            // 
            this.txtURL.Location = new System.Drawing.Point(54, 278);
            this.txtURL.Name = "txtURL";
            this.txtURL.Size = new System.Drawing.Size(418, 20);
            this.txtURL.TabIndex = 1;
            this.txtURL.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtURL_KeyPress);
            // 
            // btnArtist
            // 
            this.btnArtist.Location = new System.Drawing.Point(54, 304);
            this.btnArtist.Name = "btnArtist";
            this.btnArtist.Size = new System.Drawing.Size(75, 23);
            this.btnArtist.TabIndex = 2;
            this.btnArtist.Text = "Artist";
            this.btnArtist.UseVisualStyleBackColor = true;
            this.btnArtist.Click += new System.EventHandler(this.btnArtist_Click);
            this.btnArtist.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.btnArtist_KeyPress);
            // 
            // btnName
            // 
            this.btnName.Location = new System.Drawing.Point(135, 304);
            this.btnName.Name = "btnName";
            this.btnName.Size = new System.Drawing.Size(75, 23);
            this.btnName.TabIndex = 3;
            this.btnName.Text = "Name";
            this.btnName.UseVisualStyleBackColor = true;
            this.btnName.Click += new System.EventHandler(this.btnName_Click);
            this.btnName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.btnName_KeyPress);
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(316, 357);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 4;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            this.btnOK.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.btnOK_KeyPress);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(397, 357);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            this.btnCancel.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.btnCancel_KeyPress);
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(10, 85);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(38, 13);
            this.lblName.TabIndex = 7;
            this.lblName.Text = "Name:";
            // 
            // lblURL
            // 
            this.lblURL.AutoSize = true;
            this.lblURL.Location = new System.Drawing.Point(10, 281);
            this.lblURL.Name = "lblURL";
            this.lblURL.Size = new System.Drawing.Size(32, 13);
            this.lblURL.TabIndex = 10;
            this.lblURL.Text = "URL:";
            // 
            // btnAlbum
            // 
            this.btnAlbum.Location = new System.Drawing.Point(216, 304);
            this.btnAlbum.Name = "btnAlbum";
            this.btnAlbum.Size = new System.Drawing.Size(75, 23);
            this.btnAlbum.TabIndex = 19;
            this.btnAlbum.Text = "Album";
            this.btnAlbum.UseVisualStyleBackColor = true;
            this.btnAlbum.Click += new System.EventHandler(this.btnAlbum_Click);
            this.btnAlbum.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.btnAlbum_KeyPress);
            // 
            // pnlHelp
            // 
            this.pnlHelp.Controls.Add(this.lblInst1);
            this.pnlHelp.Controls.Add(this.label5);
            this.pnlHelp.Controls.Add(this.label4);
            this.pnlHelp.Controls.Add(this.label3);
            this.pnlHelp.Controls.Add(this.label2);
            this.pnlHelp.Controls.Add(this.label1);
            this.pnlHelp.Controls.Add(this.lblInst4);
            this.pnlHelp.Controls.Add(this.lblInst3);
            this.pnlHelp.Controls.Add(this.lblInst2);
            this.pnlHelp.Location = new System.Drawing.Point(1, 108);
            this.pnlHelp.Name = "pnlHelp";
            this.pnlHelp.Size = new System.Drawing.Size(482, 164);
            this.pnlHelp.TabIndex = 20;
            // 
            // lblInst1
            // 
            this.lblInst1.AutoSize = true;
            this.lblInst1.Location = new System.Drawing.Point(9, 8);
            this.lblInst1.Name = "lblInst1";
            this.lblInst1.Size = new System.Drawing.Size(231, 13);
            this.lblInst1.TabIndex = 22;
            this.lblInst1.Text = "1. Perform a search on the site you wish to add.";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(9, 68);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(287, 13);
            this.label5.TabIndex = 30;
            this.label5.Text = "5. Check the \"Remove spaces...\" checkbox as appropriate";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(42, 139);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(308, 13);
            this.label4.TabIndex = 29;
            this.label4.Text = "Highlight \"Johnny%20B.%20Goode\" and click the Name button.";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(25, 109);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(417, 13);
            this.label3.TabIndex = 28;
            this.label3.Text = "For a URL that contained \"Chuck%20Berry%20-%20Johnny%20B.%20Goode%20lyrics\"";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(42, 124);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(262, 13);
            this.label2.TabIndex = 27;
            this.label2.Text = "Highlight \"Chuck%20Berry\" and click the Artist button.";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 94);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 13);
            this.label1.TabIndex = 26;
            this.label1.Text = "Example:";
            // 
            // lblInst4
            // 
            this.lblInst4.AutoSize = true;
            this.lblInst4.Location = new System.Drawing.Point(9, 53);
            this.lblInst4.Name = "lblInst4";
            this.lblInst4.Size = new System.Drawing.Size(443, 13);
            this.lblInst4.TabIndex = 25;
            this.lblInst4.Text = "4. Select the text in the URL that represents the song\'s Name, then click the \"Na" +
    "me\" button.";
            // 
            // lblInst3
            // 
            this.lblInst3.AutoSize = true;
            this.lblInst3.Location = new System.Drawing.Point(9, 38);
            this.lblInst3.Name = "lblInst3";
            this.lblInst3.Size = new System.Drawing.Size(433, 13);
            this.lblInst3.TabIndex = 24;
            this.lblInst3.Text = "3. Select the text in the URL that represents the song\'s Artist, then click the \"" +
    "Artist\" button.";
            // 
            // lblInst2
            // 
            this.lblInst2.AutoSize = true;
            this.lblInst2.Location = new System.Drawing.Point(9, 23);
            this.lblInst2.Name = "lblInst2";
            this.lblInst2.Size = new System.Drawing.Size(341, 13);
            this.lblInst2.TabIndex = 23;
            this.lblInst2.Text = "2. Copy the URL from the results page and paste it into the \"URL\" box.";
            // 
            // btnHelp
            // 
            this.btnHelp.Location = new System.Drawing.Point(449, 12);
            this.btnHelp.Name = "btnHelp";
            this.btnHelp.Size = new System.Drawing.Size(23, 23);
            this.btnHelp.TabIndex = 21;
            this.btnHelp.Text = "?";
            this.btnHelp.UseVisualStyleBackColor = true;
            this.btnHelp.Click += new System.EventHandler(this.btnHelp_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(10, 9);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(204, 13);
            this.label8.TabIndex = 22;
            this.label8.Text = "Enter a name and URL for this Lyrics Site:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(10, 40);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(406, 13);
            this.label9.TabIndex = 23;
            this.label9.Text = "Note: Some sites can be set up to perform an automatic search of the selected son" +
    "g.";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(12, 55);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(332, 13);
            this.label10.TabIndex = 24;
            this.label10.Text = "For information on how to do this, click the \"?\" button at the top right.";
            // 
            // chkRemoveSpaces
            // 
            this.chkRemoveSpaces.AutoSize = true;
            this.chkRemoveSpaces.Location = new System.Drawing.Point(54, 334);
            this.chkRemoveSpaces.Name = "chkRemoveSpaces";
            this.chkRemoveSpaces.Size = new System.Drawing.Size(355, 17);
            this.chkRemoveSpaces.TabIndex = 32;
            this.chkRemoveSpaces.Text = "Remove spaces in Artist, Name and Album fields when using this URL";
            this.chkRemoveSpaces.UseVisualStyleBackColor = true;
            this.chkRemoveSpaces.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.chkRemoveSpaces_KeyPress);
            // 
            // NewSearchProvider
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 388);
            this.Controls.Add(this.chkRemoveSpaces);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.btnHelp);
            this.Controls.Add(this.pnlHelp);
            this.Controls.Add(this.btnAlbum);
            this.Controls.Add(this.lblURL);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnName);
            this.Controls.Add(this.btnArtist);
            this.Controls.Add(this.txtURL);
            this.Controls.Add(this.txtName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "NewSearchProvider";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.TopMost = true;
            this.Load += new System.EventHandler(this.NewSearchProvider_Load);
            this.pnlHelp.ResumeLayout(false);
            this.pnlHelp.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnArtist;
        private System.Windows.Forms.Button btnName;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblURL;
        public System.Windows.Forms.TextBox txtName;
		public System.Windows.Forms.TextBox txtURL;
        private System.Windows.Forms.Button btnAlbum;
        private System.Windows.Forms.Panel pnlHelp;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblInst4;
        private System.Windows.Forms.Label lblInst3;
        private System.Windows.Forms.Label lblInst2;
        private System.Windows.Forms.Label lblInst1;
        private System.Windows.Forms.Button btnHelp;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        public System.Windows.Forms.CheckBox chkRemoveSpaces;
    }
}