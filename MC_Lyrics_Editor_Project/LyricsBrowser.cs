using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Web;
using DTM.Utilities.SearchProvider;

namespace MC_Lyrics_Editor
{
    public partial class LyricsBrowser : Form
    {
        private MainInterface refToMainInterface = null;
        private SearchProvider[] _searchProviders;

        private string _searchArtist;
        private string _searchName;
        private string _searchAlbum;
      
        public string SearchArtist
        {
            get { return _searchArtist; }
            set { _searchArtist = value; }
        }      

        public string SearchName
        {
            get { return _searchName; }
            set { _searchName = value; }
        }

        public string SearchAlbum
        {
            get { return _searchAlbum; }
            set { _searchAlbum = value; }
        }
       
        public LyricsBrowser(MainInterface refToMainInterface, SearchProvider[] _searchProviders)
        {
            InitializeComponent();
            this.refToMainInterface = refToMainInterface;
            refToMainInterface.SkinWindow(this);
            this._searchProviders = _searchProviders;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            brwsrLyrics.GoBack();
        }

        private void btnForward_Click(object sender, EventArgs e)
        {
            brwsrLyrics.GoForward();
        }

        private void btnUseThese_Click(object sender, EventArgs e)
        {            
            //Late bound so that building doesn't need the Internet Explorer interop library
            dynamic htmlDoc = brwsrLyrics.Document.DomDocument;
            string selectedText = htmlDoc.selection.createRange().text;

            if (!string.IsNullOrEmpty(selectedText))
                refToMainInterface.NewLyrics = selectedText;
            this.Close();
        }

        private void LyricsBrowser_FormClosing(object sender, FormClosingEventArgs e)
        {
            refToMainInterface.BrowserOpen = false;
            refToMainInterface.UpdateLyrics();
        }

        private void brwsrLyrics_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
        {
            btnBack.Enabled = brwsrLyrics.CanGoBack;
            btnForward.Enabled = brwsrLyrics.CanGoForward;

            txtURL.Text = brwsrLyrics.Url.ToString();
        }

        private void btnGo_Click(object sender, EventArgs e)
        {
            brwsrLyrics.Navigate(txtURL.Text);
        }

        private void LyricsBrowser_Resize(object sender, EventArgs e)
        {
            txtURL.Size = new System.Drawing.Size(tlsBrowser.Size.Width - btnGo.Size.Width
                - btnBack.Width - btnForward.Width - btnAddSearchSite.Width - btnUseThese.Width
                - btnSearchSites.Width - toolStripSeparator1.Width - toolStripSeparator2.Width - 10, 25);

            lblInstructions.Location = new Point(((this.Width - lblInstructions.Width) / 2) - 4, lblInstructions.Location.Y);
        }

        private void txtURL_DoubleClick(object sender, EventArgs e)
        {
            txtURL.SelectAll();
        }

        private void btnAddSearchSite_Click(object sender, EventArgs e)
        {
            NewSearchProvider newSearchProvider = new NewSearchProvider(refToMainInterface, this);
            newSearchProvider.txtURL.Text = txtURL.Text;
            newSearchProvider.Text = "New Lyrics Site";
            newSearchProvider.Show();
        }

        private void LyricsBrowser_Load(object sender, EventArgs e)
        {
            SetSearchSites();
        }

        public void GetSearchSites()
        {
            _searchProviders = refToMainInterface.SearchProviders;
        }

        public void SetSearchSites()
        {
            btnSearchSites.DropDownItems.Clear();

            for (int i = 0; i < _searchProviders.Length; i++)
                btnSearchSites.DropDownItems.Add(_searchProviders[i].Name);
        }

        private void btnSearchSites_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            string artistSearch = _searchArtist.ToLower();
            string nameSearch = _searchName.ToLower();
            string albumSearch = _searchAlbum.ToLower();
            SearchProvider currentSearchProvider = new SearchProvider();

            for (int i = 0; i < _searchProviders.Length; i++)
            {
                if (_searchProviders[i].Name == e.ClickedItem.Text)
                    currentSearchProvider = _searchProviders[i];
            }

            if (currentSearchProvider.StripSpaces)
            {
                artistSearch = artistSearch.Replace(" ", "");
                nameSearch = nameSearch.Replace(" ", "");
                albumSearch = albumSearch.Replace(" ", "");
            }

            artistSearch = HtmlEncode(artistSearch);
            nameSearch = HtmlEncode(nameSearch);
            albumSearch = HtmlEncode(albumSearch);

            string searchString = currentSearchProvider.SearchURL.Replace("[Artist]", artistSearch);
            searchString = searchString.Replace("[Name]", nameSearch);
            searchString = searchString.Replace("[Album]", albumSearch);

            searchString = SearchProvider.AddUrlPrefix(searchString);

            if (MainInterface.NeedsOwnBrowser(searchString))
                System.Diagnostics.Process.Start(searchString);
            else
                brwsrLyrics.Url = new Uri(searchString);
        }

        public static string HtmlEncode(string s)
        {
            //MessageBox.Show("DEBUG: HtmlEncode");

            StringBuilder b = new StringBuilder(s.Length * 3 / 2);
            foreach (char c in s)
                // characters above ~ are converted to a hexadecimal entity
                //if (c > '~') b.AppendFormat("&#x{0:x};", (long)c);
                //else 
                switch (c)
                {
                    case '"': b.Append("%22"); break; // double quote
                    case '&': b.Append("%26"); break;
                    case '<': b.Append("%3C"); break;
                    case '>': b.Append("%3E"); break;
                    case ' ': b.Append("+"); break;
                    default: b.Append(c); break;
                }

            //MessageBox.Show("DEBUG: Leaving HtmlEncode");

            return b.ToString();
        }
    }
}