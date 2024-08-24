using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WeifenLuo.WinFormsUI;

namespace MC_Lyrics_Editor
{
    public partial class EditWindow : DockContent
    {
        private MainInterface refToMainInterface = null;

        public string FormText
        {
            get { return txtEditWindow.Text; }
            set { txtEditWindow.Text = value; }
        }

        public int SelectionLength
        {
            get { return txtEditWindow.SelectionLength; }
        }

        public string SelectedText
        {
            get { return txtEditWindow.SelectedText; }
        }

        public EditWindow(MainInterface refToMainInterface)
        {
            InitializeComponent();
            this.refToMainInterface = refToMainInterface;
        }

        public new void Focus()
        {
            txtEditWindow.Focus();
        }

        public void SelectAll()
        {
            txtEditWindow.SelectAll();
        }

        public void Clear()
        {
            txtEditWindow.Clear();
        }

        private void txtEditWindow_MouseUp(object sender, MouseEventArgs e)
        {
            //MessageBox.Show("DEBUG: Entering txtEditWindow_MouseUp");

            if (txtEditWindow.SelectionLength > 0)
                refToMainInterface.btnCopy.Enabled = true;
            else
                refToMainInterface.btnCopy.Enabled = false;

            //MessageBox.Show("DEBUG: Leaving txtEditWindow_MouseUp");
        }

        private void txtEditWindow_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("DEBUG: Entering txtLyrics_Click");

            if (txtEditWindow.SelectionLength > 0)
                refToMainInterface.btnCopy.Enabled = true;
            else
                refToMainInterface.btnCopy.Enabled = false;

            //MessageBox.Show("DEBUG: Leaving txtLyrics_Click");
        }

        private void txtEditWindow_KeyUp(object sender, KeyEventArgs e)
        {
            //MessageBox.Show("DEBUG: Entering txtLyrics_KeyUp");

            if (txtEditWindow.SelectionLength > 0)
                refToMainInterface.btnCopy.Enabled = true;
            else
                refToMainInterface.btnCopy.Enabled = false;

            //MessageBox.Show("DEBUG: Leaving txtLyrics_KeyUp");
        }
    }
}