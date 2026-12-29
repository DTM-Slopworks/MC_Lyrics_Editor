using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace MC_Lyrics_Editor
{
    public partial class AddCapWord : Form
    {
        MainInterface refToMainInterface;

        public AddCapWord(MainInterface refToMainInterface)
        {
            InitializeComponent();
            this.refToMainInterface = refToMainInterface;
            refToMainInterface.SkinWindow(this);
        }

        private void AddCapWord_Load(object sender, EventArgs e)
        {
            txtCappedWord.Focus();
            txtCappedWord.SelectAll();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            ArrayList tempArray = new ArrayList(refToMainInterface.AlwaysCapArray);

            tempArray.Add(txtCappedWord.Text);
            refToMainInterface.AlwaysCapArray = new string[tempArray.Count];

            tempArray.CopyTo(refToMainInterface.AlwaysCapArray);
            Array.Sort(refToMainInterface.AlwaysCapArray);

            if (refToMainInterface.AppPath != "")
            {
                FileStream file = new FileStream(refToMainInterface.AppPath + @"\alwayscap.txt", FileMode.Create, FileAccess.Write);
                StreamWriter sw = new StreamWriter(file);

                for (int i = 0; i < refToMainInterface.AlwaysCapArray.Length; i++)
                {
                    sw.WriteLine(refToMainInterface.AlwaysCapArray[i]);
                }

                sw.Flush();
                file.Flush();
                sw.Close();
                file.Close();
            }

            this.Close();
        }
    }
}