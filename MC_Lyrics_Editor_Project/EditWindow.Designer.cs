namespace MC_Lyrics_Editor
{
    partial class EditWindow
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
            this.txtEditWindow = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // txtEditWindow
            // 
            this.txtEditWindow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEditWindow.Location = new System.Drawing.Point(0, 0);
            this.txtEditWindow.Multiline = true;
            this.txtEditWindow.Name = "txtEditWindow";
            this.txtEditWindow.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtEditWindow.Size = new System.Drawing.Size(264, 460);
            this.txtEditWindow.TabIndex = 0;
            this.txtEditWindow.Click += new System.EventHandler(this.txtEditWindow_Click);
            this.txtEditWindow.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtEditWindow_KeyUp);
            this.txtEditWindow.MouseUp += new System.Windows.Forms.MouseEventHandler(this.txtEditWindow_MouseUp);
            // 
            // EditWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(264, 460);
            this.CloseButton = false;
            this.Controls.Add(this.txtEditWindow);
            this.DockableAreas = WeifenLuo.WinFormsUI.DockAreas.Document;
            this.Name = "EditWindow";
            this.ShowHint = WeifenLuo.WinFormsUI.DockState.Document;
            this.TabText = "EditWindow";
            this.Text = "EditWindow";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtEditWindow;
    }
}