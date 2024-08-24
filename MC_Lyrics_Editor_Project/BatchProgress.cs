using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MC_Lyrics_Editor
{
    public partial class BatchProgress : Form
    {
        public int totalProgressMaximum
        {
            set { prgTotalProgress.Maximum = value; }
        }

        public int totalProgressCurrent
        {
            get { return prgTotalProgress.Value; }
            set { prgTotalProgress.Value = value; }
        }

        public string currentFile
        {
            set { lblCurrentFile.Text = value; }
        }

        public BatchProgress()
        {
            InitializeComponent();
        }
    }
}