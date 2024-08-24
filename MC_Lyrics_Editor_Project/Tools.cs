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
    public partial class Tools : DockContent
    {
        private EditWindow refToLyricsEditor = null;

        public Tools(EditWindow refToLyricsEditor)
        {
            InitializeComponent();
            this.refToLyricsEditor = refToLyricsEditor;
        }

        #region Tools

        #region Tool Buttons

        private void btnAllCap_Click(object sender, EventArgs e)
        {
            refToLyricsEditor.FormText = CapitalizeAll(refToLyricsEditor.FormText);
        }

        private void btnAllLower_Click(object sender, EventArgs e)
        {
            refToLyricsEditor.FormText = LowercaseAll(refToLyricsEditor.FormText);
        }

        private void btnStripLeadingWhiteSpace_Click(object sender, EventArgs e)
        {
            refToLyricsEditor.FormText = StripLeadingSpace(refToLyricsEditor.FormText);
        }

        #endregion

        #region Tool Methods

        private string CapitalizeAll(string testString)
        {
            return testString.ToUpper();
        }

        private string LowercaseAll(string testString)
        {
            return testString.ToLower();
        }

        private string StripLeadingSpace(string testString)
        {
            string fixedString;
            char[] testChar;
            bool nonBlank = false;
            bool foundProblem = false;

            if (testString == "")
                return testString;

            testChar = new char[testString.Length];
            testChar = testString.ToCharArray();

            int i = 0;
            int count = 0;

            while (!nonBlank)
            {
                if (testChar[i] == 32 || testChar[i] == 13 || testChar[i] == 10)
                {
                    count += 1;
                    foundProblem = true;
                }
                else
                    nonBlank = true;
                i += 1;
            }

            if (foundProblem)
            {
                fixedString = testString.Remove(0, count);
                return fixedString;
            }
            else
                return testString;
        }

        #endregion

        #endregion
    }
}