namespace MC_Lyrics_Editor
{
    partial class Tools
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
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.btnStripLeadingWhiteSpace = new System.Windows.Forms.ToolStripButton();
            this.btnAllLower = new System.Windows.Forms.ToolStripButton();
            this.btnAllCap = new System.Windows.Forms.ToolStripButton();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackColor = System.Drawing.SystemColors.Control;
            this.toolStrip1.Dock = System.Windows.Forms.DockStyle.Left;
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnAllCap,
            this.btnAllLower,
            this.btnStripLeadingWhiteSpace});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.toolStrip1.Size = new System.Drawing.Size(109, 124);
            this.toolStrip1.Stretch = true;
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // btnStripLeadingWhiteSpace
            // 
            this.btnStripLeadingWhiteSpace.Image = global::MC_Lyrics_Editor.Properties.Resources.line_spacing24_h;
            this.btnStripLeadingWhiteSpace.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStripLeadingWhiteSpace.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnStripLeadingWhiteSpace.Name = "btnStripLeadingWhiteSpace";
            this.btnStripLeadingWhiteSpace.Size = new System.Drawing.Size(106, 20);
            this.btnStripLeadingWhiteSpace.Text = "Strip Whitespace";
            this.btnStripLeadingWhiteSpace.Click += new System.EventHandler(this.btnStripLeadingWhiteSpace_Click);
            // 
            // btnAllLower
            // 
            this.btnAllLower.Image = global::MC_Lyrics_Editor.Properties.Resources.change_lowercase24_h;
            this.btnAllLower.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAllLower.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnAllLower.Name = "btnAllLower";
            this.btnAllLower.Size = new System.Drawing.Size(106, 20);
            this.btnAllLower.Text = "Lowercase All";
            this.btnAllLower.Click += new System.EventHandler(this.btnAllLower_Click);
            // 
            // btnAllCap
            // 
            this.btnAllCap.Image = global::MC_Lyrics_Editor.Properties.Resources.change_uppercase24_h;
            this.btnAllCap.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAllCap.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnAllCap.Name = "btnAllCap";
            this.btnAllCap.Size = new System.Drawing.Size(106, 20);
            this.btnAllCap.Text = "Capitalize All";
            this.btnAllCap.Click += new System.EventHandler(this.btnAllCap_Click);
            // 
            // Tools
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(115, 124);
            this.CloseButton = false;
            this.Controls.Add(this.toolStrip1);
            this.DockableAreas = ((WeifenLuo.WinFormsUI.DockAreas)(((((WeifenLuo.WinFormsUI.DockAreas.Float | WeifenLuo.WinFormsUI.DockAreas.DockLeft)
                        | WeifenLuo.WinFormsUI.DockAreas.DockRight)
                        | WeifenLuo.WinFormsUI.DockAreas.DockTop)
                        | WeifenLuo.WinFormsUI.DockAreas.DockBottom)));
            this.Name = "Tools";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.TabText = "Tools";
            this.Text = "Tools";
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton btnAllCap;
        private System.Windows.Forms.ToolStripButton btnAllLower;
        private System.Windows.Forms.ToolStripButton btnStripLeadingWhiteSpace;



    }
}