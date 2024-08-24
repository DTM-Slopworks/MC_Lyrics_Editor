namespace MC_Lyrics_Editor
{
    partial class BatchProgress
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
            this.lblCurrentFileLabel = new System.Windows.Forms.Label();
            this.lblTotalProgress = new System.Windows.Forms.Label();
            this.prgTotalProgress = new System.Windows.Forms.ProgressBar();
            this.lblCurrentFile = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblCurrentFileLabel
            // 
            this.lblCurrentFileLabel.AutoSize = true;
            this.lblCurrentFileLabel.Location = new System.Drawing.Point(9, 9);
            this.lblCurrentFileLabel.Name = "lblCurrentFileLabel";
            this.lblCurrentFileLabel.Size = new System.Drawing.Size(66, 13);
            this.lblCurrentFileLabel.TabIndex = 0;
            this.lblCurrentFileLabel.Text = "Current File: ";
            // 
            // lblTotalProgress
            // 
            this.lblTotalProgress.AutoSize = true;
            this.lblTotalProgress.Location = new System.Drawing.Point(9, 45);
            this.lblTotalProgress.Name = "lblTotalProgress";
            this.lblTotalProgress.Size = new System.Drawing.Size(75, 13);
            this.lblTotalProgress.TabIndex = 3;
            this.lblTotalProgress.Text = "Total Progress";
            // 
            // prgTotalProgress
            // 
            this.prgTotalProgress.Location = new System.Drawing.Point(12, 61);
            this.prgTotalProgress.Name = "prgTotalProgress";
            this.prgTotalProgress.Size = new System.Drawing.Size(268, 23);
            this.prgTotalProgress.Step = 1;
            this.prgTotalProgress.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prgTotalProgress.TabIndex = 5;
            // 
            // lblCurrentFile
            // 
            this.lblCurrentFile.AutoEllipsis = true;
            this.lblCurrentFile.Location = new System.Drawing.Point(95, 9);
            this.lblCurrentFile.Name = "lblCurrentFile";
            this.lblCurrentFile.Size = new System.Drawing.Size(185, 13);
            this.lblCurrentFile.TabIndex = 6;
            // 
            // BatchProgress
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(292, 96);
            this.ControlBox = false;
            this.Controls.Add(this.lblCurrentFile);
            this.Controls.Add(this.prgTotalProgress);
            this.Controls.Add(this.lblTotalProgress);
            this.Controls.Add(this.lblCurrentFileLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "BatchProgress";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Please Wait...";
            this.TopMost = true;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCurrentFileLabel;
        private System.Windows.Forms.Label lblTotalProgress;
        private System.Windows.Forms.ProgressBar prgTotalProgress;
        private System.Windows.Forms.Label lblCurrentFile;
    }
}