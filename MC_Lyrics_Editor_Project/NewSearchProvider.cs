using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using DTM.Utilities.SearchProvider;
using Utility.ModifyRegistry;

namespace MC_Lyrics_Editor
{
    public partial class NewSearchProvider : Form
    {
        private MainInterface refToMainInterface;
        private frmOptions refToOptions;
        private LyricsBrowser refToLyricsBrowser;
        public SearchProvider newSearchProvider;
        private int editIndex;

        private bool addFromOptions;
        private bool addFromLyricsBrowser;
        private bool edit;
        private bool showHelp;
        private bool helpShown = true;
        private int helpSpace;

        public NewSearchProvider(MainInterface refToMainInterface)
        {
            InitializeComponent();
            this.refToMainInterface = refToMainInterface;
            refToMainInterface.SkinWindow(this);
            addFromOptions = false;
            addFromLyricsBrowser = false;
            edit = false;
        }

        public NewSearchProvider(MainInterface refToMainInterface, frmOptions refToOptions)
        {
            InitializeComponent();
            this.refToMainInterface = refToMainInterface;
            refToMainInterface.SkinWindow(this);
            this.refToOptions = refToOptions;
            addFromOptions = true;
            addFromLyricsBrowser = false;
            edit = false;
        }

        public NewSearchProvider(MainInterface refToMainInterface, frmOptions refToOptions, int editIndex)
        {
            InitializeComponent();
            this.refToMainInterface = refToMainInterface;
            refToMainInterface.SkinWindow(this);
            this.refToOptions = refToOptions;
            this.editIndex = editIndex;
            addFromOptions = false;
            addFromLyricsBrowser = false;
            edit = true;
        }

        public NewSearchProvider(MainInterface refToMainInterface, LyricsBrowser refToLyricsBrowser)
        {
            InitializeComponent();
            this.refToMainInterface = refToMainInterface;
            refToMainInterface.SkinWindow(this);
            this.refToLyricsBrowser = refToLyricsBrowser;
            addFromOptions = false;
            addFromLyricsBrowser = true;
            edit = false;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            //if (ValidateURL(txtURL.Text))
            //{
            //    if (ValidateNewSearchProvider(txtName.Text, txtURL.Text))
            //    {

            if (txtName.Text != "" && txtURL.Text == "")
            {
                MessageBox.Show("You must specify a URL for this Lyrics Site.");
                txtURL.Focus();
            }
            if (txtURL.Text != "" && txtName.Text == "")
            {
                MessageBox.Show("You must specify a Name for this Lyrics Site.");
                txtName.Focus();
            }

            if (txtName.Text != "" && txtURL.Text != "")
            {
                newSearchProvider = new SearchProvider(txtName.Text, SearchProvider.AddUrlPrefix(txtURL.Text));
                newSearchProvider.StripSpaces = chkRemoveSpaces.Checked;

                if (!edit)
                {
                    if (!refToMainInterface.AddNewSearchProvider(newSearchProvider))
                    {
                        MessageBox.Show("The name \"" + txtName.Text + "\" is already being used. Please specify a unique name for this site.");
                        txtName.Focus();
                        txtName.SelectAll();
                    }
                    else
                    {
                        refToMainInterface.SetSearchProviders();

                        if (addFromOptions)
                        {
                            refToOptions.GetSearchProviders();
                            refToOptions.SetSearchProviders();
                        }

                        if (addFromLyricsBrowser)
                        {
                            refToLyricsBrowser.GetSearchSites();
                            refToLyricsBrowser.SetSearchSites();
                        }

                        this.Close();
                    }
                }
                else
                {
                    refToMainInterface.EditSearchProvider(newSearchProvider, editIndex);
                    refToOptions.GetSearchProviders();
                    refToOptions.SetSearchProviders();
                    this.Close();
                }
            }
            else
            {
                if (txtName.Text == "" && txtURL.Text == "")
                    this.Close();
            }
            //    }
            //}
            //else
            //    MessageBox.Show("Invalid URL");
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnArtist_Click(object sender, EventArgs e)
        {
            txtURL.SelectedText = "[Artist]";
        }

        private void btnName_Click(object sender, EventArgs e)
        {
            txtURL.SelectedText = "[Name]";
        }

        private void btnAlbum_Click(object sender, EventArgs e)
        {
            txtURL.SelectedText = "[Album]";
        }

        private void txtName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Tab)
                txtURL.Focus();
        }

        private void txtURL_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Tab)
                btnArtist.Focus();
        }

        private void btnArtist_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Tab)
                btnName.Focus();
        }

        private void btnName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Tab)
                btnAlbum.Focus();
        }

        private void btnAlbum_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Tab)
                chkRemoveSpaces.Focus();
        }

        private void chkRemoveSpaces_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Tab)
                btnOK.Focus();
        }

        private void btnOK_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Tab)
                btnCancel.Focus();
        }

        private void btnCancel_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Tab)
                txtName.Focus();
        }

        private void SetLayout(bool showHelp)
        {
            //The designer's layout has the help in it. Without it, everything below moves up into its place.
            //Distances come from the controls, because Windows' display scaling has changed them by now.
            if (showHelp == helpShown)
                return;

            if (!showHelp)
                helpSpace = txtURL.Top - pnlHelp.Top;
            int move = showHelp ? helpSpace : -helpSpace;

            pnlHelp.Visible = showHelp;
            foreach (Control control in new Control[] { lblURL, txtURL, btnArtist, btnName, btnAlbum, chkRemoveSpaces, btnOK, btnCancel })
                control.Top += move;
            this.Height += move;
            helpShown = showHelp;
        }

        private void NewSearchProvider_Load(object sender, EventArgs e)
        {
            ModifyRegistry leRegistry = new ModifyRegistry();
            leRegistry.SubKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

            if (leRegistry.Read("ShowALSHelp") != null)
                showHelp = bool.Parse(leRegistry.Read("ShowALSHelp"));
            else
                showHelp = false;

            SetLayout(showHelp);
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            ModifyRegistry leRegistry = new ModifyRegistry();
            leRegistry.SubKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

            showHelp = !showHelp;

            leRegistry.Write("ShowALSHelp", showHelp);

            SetLayout(showHelp);
        }

        #region Old Code
        //private bool ValidateNewSearchProvider(string name, string url)
        //{
        //    bool soFarSoGood = false;

        //    if (name != "")
        //    {
        //        if (editMode == 0)
        //        {
        //            if (refToOptions.lstSearchProviders.Items.Contains(name))
        //            {
        //                MessageBox.Show("The name \"" + name + "\" is already being used. Please specify a unique name for this search provider.");
        //                return false;
        //            }
        //            else
        //                soFarSoGood = true;
        //        }
        //        else
        //            soFarSoGood = true;
        //    }
        //    else
        //    {
        //        MessageBox.Show("You must specify a name for this search provider.");
        //        return false;
        //    }


        //    if (url != "")
        //    {
        //        if (!url.Contains("[Artist]"))
        //        {
        //            MessageBox.Show("You must specify a section of the URL as the [Artist] field.");
        //            return false;
        //        }
        //        else
        //        {
        //            if (!url.Contains("[Name]"))
        //            {
        //                MessageBox.Show("You must specify a section of the URL as the [Name] field.");
        //                return false;
        //            }
        //            else
        //                soFarSoGood = true;
        //        }
        //    }
        //    else
        //    {
        //        MessageBox.Show("You must specify a URL for this search provider.");
        //        return false;
        //    }
            
        //    return soFarSoGood;
        //}

        //private bool ValidateURL(string url)
        //{
        //    System.Globalization.CompareInfo cmpUrl = System.Globalization.CultureInfo.InvariantCulture.CompareInfo;
        //    if (cmpUrl.IsPrefix(url, "http://") == false)
        //    {
        //        url = "http://" + url;
        //    }
        //    Regex RgxUrl = new Regex(@"^((ht|f)tp(s?)\:\/\/|~/|/)?([\w]+:\w+@)?([a-zA-Z]{1}([\w\-]+\.)+([\w]{2,5}))(:[\d]{1,5})?((/?\w+/)+|/?)(\w+\.[\w]{3,4})?((\?\w+=\w+)?(&\w+=\w+)*)?");
        //    if (RgxUrl.IsMatch(url))
        //        return true;
        //    else
        //        return false;
        //}
        #endregion
    }
}