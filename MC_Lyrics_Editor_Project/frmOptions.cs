using System;
using System.IO;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Utility.ModifyRegistry;
using MediaCenter;
using DTM.Utilities.SearchProvider;

namespace MC_Lyrics_Editor
{
    public partial class frmOptions : Form
    {

        #region Attributes

        #region Options Variables
        //Keeps track of whether or not we're saving the Updated Status on files
        private bool _saveStatus;
        //Keeps track of whether or not the LTEStatus field exists in the database
        private bool _statusFieldExists;
        //Keeps track of whether or not we're using different colors in the file list
        private bool _useColors;     
        //Stores the color used for files with lyrics
        private Color _hasLyricsColor;
        //Stores the color used for files without lyrics
        private Color _noLyricsColor;
        //Stores the color used for files that have had their lyrics updated in Lyrics Editor
        private Color _updatedLyricsColor;
        //Keeps track of whether or not we're saving status and using colors - is only true
        //if both saveStatus and useColors is true - just makes it easier to test 
        //against one boolean rather than two
        private bool _statusColor;

        private bool _colorLegend;

        private int _indentSize;

        private string _dictionaryFolder;
        private string _dictionaryFile;

        private bool _filterImages;
        private bool _filterVideo;
        private bool _filterUpdated;

        private bool _prompt;
        private bool _remember;
        private bool _useLyricsBrowser;
        private bool _showToolTips;

        private bool _artistReadOnly;
        private bool _albumReadOnly;
        private bool _nameReadOnly;

        private string _instrumental;

        private bool _brackets;
        private bool _braces;
        private bool _parenthesis;

        private string _appPath;

        private string[] _alwaysCapArray;

        private bool _colorsChanged;
        private bool _toolTipsChanged;

        DirectoryInfo dictionaryDir;
        FileInfo[] dictionaryFiles;

        #region AutoCorrect Options

        private bool _cleanSpacing;

        private bool _fixCapitalization;

        private bool _changeIndentation;

        private bool _checkSpelling;

        private bool _fixLF;

        private bool _addHeader;

        private bool _addFooter;

        private bool _fixQuotes;

        private bool _stripBracketedText;

        private CleanSpacingMethods _cleanSpacingMethod;

        private CapitalizationsMethods _capitalizationMethod;

        private IndentationMethods _indentationMethod;

        #endregion

        #region Header Footer

        private string _header;

        private string _footer;

        #endregion

        #region Custom Fields

        private string _custom1;
        private string _custom2;
        private string _custom3;
        private string _custom4;
        private string _custom5;
        private string _custom6;

        private bool _c1ReadOnly;
        private bool _c2ReadOnly;
        private bool _c3ReadOnly;
        private bool _c4ReadOnly;
        private bool _c5ReadOnly;
        private bool _c6ReadOnly;

        #endregion

        #endregion

        private MainInterface refToMainInterface = null;

        private SearchProvider[] _searchProviders;
        public SearchProvider currentSearchProvider;

        #endregion

        #region Form

        public frmOptions(MainInterface refToMainInterface)
        {
            InitializeComponent();
            this.refToMainInterface = refToMainInterface;
            foreach (Label sample in new Label[] { lblHasLyrics, lblNoLyrics, lblLyricsUpdated })
                sample.Tag = SkinnedWindows.ColorSample;
            refToMainInterface.SkinWindow(this);
        }

        private void frmOptions_Load(object sender, EventArgs e)
        {
            ModifyRegistry leRegistry = new ModifyRegistry();
            leRegistry.SubKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

            if (leRegistry.Read("LastOptions") != null)
                switch (leRegistry.Read("LastOptions"))
                {
                    case "ColorStatus":
                        btnColorStatus_Click(sender, e);
                        break;
                    case "AutoCorrect":
                        btnAutoCorrect_Click(sender, e);
                        break;
                    case "Tools":
                        btnTools_Click(sender, e);
                        break;
                    case "Search":
                        btnSearchProviders_Click(sender, e);
                        break;
                    case "Misc":
                        btnMisc_Click(sender, e);
                        break;
                    default:
                        break;
                }

            GetOptions();
            PopulateCustomFields();

            ShowOptions();
            SetOptionsButtons();

            if (_dictionaryFolder != null && Directory.Exists(_dictionaryFolder))
            {
                dictionaryDir = new DirectoryInfo(_dictionaryFolder);
                dictionaryFiles = dictionaryDir.GetFiles("*.dic");

                foreach (FileInfo file in dictionaryFiles)
                {
                    cboChooseDictionary.Items.Add(file.Name);
                }

                if (cboChooseDictionary.Items.Contains("user.dic"))
                    cboChooseDictionary.Items.Remove("user.dic");

                cboChooseDictionary.Text = _dictionaryFile;
            }
            else
                cboChooseDictionary.Enabled = false;

            if (_appPath == "")
                txtLeaveCapped.Enabled = false;

            _colorsChanged = false;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            _instrumental = txtInstrumental.Text;

            SetOptions();
            SaveOptions();
            this.Close();
        }

        private void frmOptions_FormClosed(object sender, FormClosedEventArgs e)
        {
            refToMainInterface.OptionsOpen = false;
            refToMainInterface.OptionsUpdated();
        }

        private void btnColorStatus_Click(object sender, EventArgs e)
        {
            ModifyRegistry leRegistry = new ModifyRegistry();
            leRegistry.SubKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

            leRegistry.Write("LastOptions", "ColorStatus");

            grpAutoCorrect.Visible = false;
            grpTools.Visible = false;
            grpSearchProviders.Visible = false;
            grpMisc.Visible = false;
            grpColorStatus.Visible = true;
        }

        private void btnAutoCorrect_Click(object sender, EventArgs e)
        {
            ModifyRegistry leRegistry = new ModifyRegistry();
            leRegistry.SubKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

            leRegistry.Write("LastOptions", "AutoCorrect");

            grpColorStatus.Visible = false;
            grpTools.Visible = false;
            grpSearchProviders.Visible = false;
            grpMisc.Visible = false;
            grpAutoCorrect.Visible = true;
        }

        private void btnTools_Click(object sender, EventArgs e)
        {
            ModifyRegistry leRegistry = new ModifyRegistry();
            leRegistry.SubKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

            leRegistry.Write("LastOptions", "Tools");

            grpColorStatus.Visible = false;
            grpAutoCorrect.Visible = false;
            grpSearchProviders.Visible = false;
            grpMisc.Visible = false;
            grpTools.Visible = true;
        }

        private void btnSearchProviders_Click(object sender, EventArgs e)
        {
            ModifyRegistry leRegistry = new ModifyRegistry();
            leRegistry.SubKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

            leRegistry.Write("LastOptions", "Search");

            grpColorStatus.Visible = false;
            grpAutoCorrect.Visible = false;
            grpTools.Visible = false;
            grpMisc.Visible = false;
            grpSearchProviders.Visible = true;
        }

        private void btnMisc_Click(object sender, EventArgs e)
        {
            ModifyRegistry leRegistry = new ModifyRegistry();
            leRegistry.SubKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

            leRegistry.Write("LastOptions", "Misc");

            grpColorStatus.Visible = false;
            grpAutoCorrect.Visible = false;
            grpTools.Visible = false;
            grpSearchProviders.Visible = false;
            grpMisc.Visible = true;
        }

        #endregion

        #region Options Handoffs

        private void GetOptions()
        {
            _saveStatus = refToMainInterface.SaveStatus;
            _statusFieldExists = refToMainInterface.StatusFieldExists;
            _useColors = refToMainInterface.UseColors;
            _statusColor = refToMainInterface.StatusColor;
            _hasLyricsColor = refToMainInterface.HasLyricsColor;
            _noLyricsColor = refToMainInterface.NoLyricsColor;
            _updatedLyricsColor = refToMainInterface.UpdatedLyricsColor;
            _cleanSpacing = refToMainInterface.CleanSpacing;
            _fixCapitalization = refToMainInterface.FixCapitalization;
            _changeIndentation = refToMainInterface.ChangeIndentation;
            _checkSpelling = refToMainInterface.CheckSpelling;
            _fixLF = refToMainInterface.FixLF;
            _addHeader = refToMainInterface.AddHeader;
            _addFooter = refToMainInterface.AddFooter;
            _fixQuotes = refToMainInterface.FixQuotes;
            _stripBracketedText = refToMainInterface.StripBracketedText;
            _cleanSpacingMethod = refToMainInterface.CleanSpacingMethod;
            _capitalizationMethod = refToMainInterface.CapitalizationMethod;
            _indentationMethod = refToMainInterface.IndentationMethod;
            _header = refToMainInterface.Header;
            _footer = refToMainInterface.Footer;
            _colorLegend = refToMainInterface.ColorLegend;
            _indentSize = refToMainInterface.IndentSize;
            _dictionaryFolder = refToMainInterface.DictionaryFolder;
            _dictionaryFile = refToMainInterface.DictionaryFile;
            _custom1 = refToMainInterface.Custom1;
            _custom2 = refToMainInterface.Custom2;
            _custom3 = refToMainInterface.Custom3;
            _custom4 = refToMainInterface.Custom4;
            _custom5 = refToMainInterface.Custom5;
            _custom6 = refToMainInterface.Custom6;
            _c1ReadOnly = refToMainInterface.C1ReadOnly;
            _c2ReadOnly = refToMainInterface.C2ReadOnly;
            _c3ReadOnly = refToMainInterface.C3ReadOnly;
            _c4ReadOnly = refToMainInterface.C4ReadOnly;
            _c5ReadOnly = refToMainInterface.C5ReadOnly;
            _c6ReadOnly = refToMainInterface.C6ReadOnly;
            _artistReadOnly = refToMainInterface.ArtistReadOnly;
            _albumReadOnly = refToMainInterface.AlbumReadOnly;
            _nameReadOnly = refToMainInterface.NameReadOnly;
            _filterImages = refToMainInterface.FilterImages;
            _filterVideo = refToMainInterface.FilterVideo;
            _filterUpdated = refToMainInterface.FilterUpdated;
            _prompt = refToMainInterface.Prompt;
            _remember = refToMainInterface.Remember;
            _useLyricsBrowser = refToMainInterface.UseLyricsBrowser;
            _showToolTips = refToMainInterface.ShowToolTips;
            _instrumental = refToMainInterface.Instrumental;
            _brackets = refToMainInterface.Brackets;
            _braces = refToMainInterface.Braces;
            _parenthesis = refToMainInterface.Parenthesis;
            _appPath = refToMainInterface.AppPath;
            _alwaysCapArray = refToMainInterface.AlwaysCapArray;
            
            GetSearchProviders();
        }

        private void SetOptions()
        {
            refToMainInterface.SaveStatus = _saveStatus;
            refToMainInterface.StatusFieldExists = _statusFieldExists;
            refToMainInterface.UseColors = _useColors;
            refToMainInterface.StatusColor = _statusColor;
            refToMainInterface.HasLyricsColor = _hasLyricsColor;
            refToMainInterface.NoLyricsColor = _noLyricsColor;
            refToMainInterface.UpdatedLyricsColor = _updatedLyricsColor;
            refToMainInterface.CleanSpacing = _cleanSpacing;
            refToMainInterface.FixCapitalization = _fixCapitalization;
            refToMainInterface.ChangeIndentation = _changeIndentation;
            refToMainInterface.CheckSpelling = _checkSpelling;
            refToMainInterface.FixLF = _fixLF;
            refToMainInterface.AddHeader = _addHeader;
            refToMainInterface.AddFooter = _addFooter;
            refToMainInterface.FixQuotes = _fixQuotes;
            refToMainInterface.StripBracketedText = _stripBracketedText;
            refToMainInterface.CleanSpacingMethod = _cleanSpacingMethod;
            refToMainInterface.CapitalizationMethod = _capitalizationMethod;
            refToMainInterface.IndentationMethod = _indentationMethod;
            refToMainInterface.Header = _header;
            refToMainInterface.Footer = _footer;
            refToMainInterface.ColorLegend = _colorLegend;
            refToMainInterface.IndentSize = _indentSize;
            refToMainInterface.DictionaryFile = _dictionaryFile;
            refToMainInterface.Custom1 = _custom1;
            refToMainInterface.Custom2 = _custom2;
            refToMainInterface.Custom3 = _custom3;
            refToMainInterface.Custom4 = _custom4;
            refToMainInterface.Custom5 = _custom5;
            refToMainInterface.Custom6 = _custom6;
            refToMainInterface.C1ReadOnly = _c1ReadOnly;
            refToMainInterface.C2ReadOnly = _c2ReadOnly;
            refToMainInterface.C3ReadOnly = _c3ReadOnly;
            refToMainInterface.C4ReadOnly = _c4ReadOnly;
            refToMainInterface.C5ReadOnly = _c5ReadOnly;
            refToMainInterface.C6ReadOnly = _c6ReadOnly;
            refToMainInterface.ArtistReadOnly = _artistReadOnly;
            refToMainInterface.AlbumReadOnly = _albumReadOnly;
            refToMainInterface.NameReadOnly = _nameReadOnly;
            refToMainInterface.Prompt = _prompt;
            refToMainInterface.Remember = _remember;
            refToMainInterface.UseLyricsBrowser = _useLyricsBrowser;
            refToMainInterface.ShowToolTips = _showToolTips;
            refToMainInterface.Instrumental = _instrumental;
            refToMainInterface.Brackets = _brackets;
            refToMainInterface.Braces = _braces;
            refToMainInterface.Parenthesis = _parenthesis;
            refToMainInterface.AlwaysCapArray = _alwaysCapArray;
            refToMainInterface.SearchProviders = _searchProviders;
            refToMainInterface.ColorsChanged = _colorsChanged;
            refToMainInterface.ToolTipsChanged = _toolTipsChanged;

            if ((refToMainInterface.FilterUpdated != _filterUpdated) ||
                (refToMainInterface.FilterImages != _filterImages) ||
                (refToMainInterface.FilterVideo != _filterVideo))
            {
                refToMainInterface.FilterUpdatedChanged = true;
            }
            else
                refToMainInterface.FilterUpdatedChanged = false;

            refToMainInterface.FilterImages = _filterImages;
            refToMainInterface.FilterVideo = _filterVideo;
            refToMainInterface.FilterUpdated = _filterUpdated;
        }

        public void GetSearchProviders()
        {
            _searchProviders = refToMainInterface.SearchProviders;
        }

        #endregion

        #region Options Display

        private void ShowOptions()
        {
            //MessageBox.Show("DEBUG: Entering ShowOptions");

            chkSaveViewedStatus.Checked = _saveStatus;
            chkUseColors.Checked = _useColors;

            if (_useColors)
                chkColorLegend.Enabled = true;
            else
                chkColorLegend.Enabled = false;
            
            chkColorLegend.Checked = _colorLegend;

            chkAddFooter.Checked = _addFooter;
            chkAddHeader.Checked = _addHeader;
            chkCheckSpelling.Checked = _checkSpelling;
            chkFixQuotes.Checked = _fixQuotes;
            chkStripBracketedText.Checked = _stripBracketedText;

            chkCleanSpacing.Checked = _cleanSpacing;
            SetSpacingMethod(_cleanSpacingMethod);

            chkFixCapitalization.Checked = _fixCapitalization;
            SetCapitalizationMethod(_capitalizationMethod);

            chkChangeIndentation.Checked = _changeIndentation;
            SetIndentationMethod(_indentationMethod);

            chkFixLineFeeds.Checked = _fixLF;
            txtFooter.Text = _footer;
            txtHeader.Text = _header;
            udIndent.Value = _indentSize;

            if (cboCustom1.Items.Contains(_custom1))
                cboCustom1.Text = _custom1;
            if (cboCustom2.Items.Contains(_custom2))
                cboCustom2.Text = _custom2;
            if (cboCustom3.Items.Contains(_custom3))
                cboCustom3.Text = _custom3;
            if (cboCustom4.Items.Contains(_custom4))
                cboCustom4.Text = _custom4;
            if (cboCustom5.Items.Contains(_custom5))
                cboCustom5.Text = _custom5;
            if (cboCustom6.Items.Contains(_custom6))
                cboCustom6.Text = _custom6;

            chkC1ReadOnly.Checked = _c1ReadOnly;
            chkC2ReadOnly.Checked = _c2ReadOnly;
            chkC3ReadOnly.Checked = _c3ReadOnly;
            chkC4ReadOnly.Checked = _c4ReadOnly;
            chkC5ReadOnly.Checked = _c5ReadOnly;
            chkC6ReadOnly.Checked = _c6ReadOnly;

            SetFilteringOptions();
            SetOtherOptions();
            SetStaticReadOnlyOptions();

            SetAlwaysCapOptions();
            SetSearchProviders();

            //MessageBox.Show("DEBUG: Leaving ShowOptions");
        }

        private void SetOptionsButtons()
        {
            //MessageBox.Show("DEBUG: Entering SetOptionsButtons");

            if (_saveStatus && !_statusFieldExists)
            {
                btnDatabaseField.Enabled = true;
                btnDatabaseField.Visible = true;
                btnPurge.Enabled = false;
                btnPurge.Visible = false;
                chkUpdatedLyricsFilter.Enabled = false;
            }
            else if (_saveStatus && _statusFieldExists)
            {
                btnDatabaseField.Enabled = false;
                btnDatabaseField.Visible = false;
                btnPurge.Enabled = true;
                btnPurge.Visible = true;
                chkUpdatedLyricsFilter.Enabled = true;
            }

            if (_useColors)
            {
                lblHasLyrics.Enabled = true;
                lblHasLyrics.ForeColor = _hasLyricsColor;
                btnHasLyricsColor.Enabled = true;

                lblNoLyrics.Enabled = true;
                lblNoLyrics.ForeColor = _noLyricsColor;
                btnNoLyricsColor.Enabled = true;
            }
            else
            {
                lblHasLyrics.Enabled = false;
                lblHasLyrics.ForeColor = _hasLyricsColor;
                btnHasLyricsColor.Enabled = false;

                lblNoLyrics.Enabled = false;
                lblNoLyrics.ForeColor = _noLyricsColor;
                btnNoLyricsColor.Enabled = false;
            }

            if (_statusColor)
            {
                lblLyricsUpdated.Enabled = true;
                lblLyricsUpdated.ForeColor = _updatedLyricsColor;
                btnLyricsUpdatedColor.Enabled = true;
            }
            else
            {
                lblLyricsUpdated.Enabled = false;
                lblLyricsUpdated.ForeColor = _updatedLyricsColor;
                btnLyricsUpdatedColor.Enabled = false;
            }

            //MessageBox.Show("DEBUG: Leaving SetOptionsButtons");
        }

        private void SetSpacingMethod(CleanSpacingMethods method)
        {
            switch (method)
            {
                case CleanSpacingMethods.RemoveAllExtraWhitspace:
                    rdoRemoveAllExtraSpacing.Checked = true;
                    break;
                case CleanSpacingMethods.RemoveExtraWhitespaceLeaveStanzas:
                    rdoRemoveExtraSpacingLeaveStanzas.Checked = true;
                    break;
                default:
                    break;
            }
        }

        private void SetCapitalizationMethod(CapitalizationsMethods method)
        {
            switch (method)
            {
                case CapitalizationsMethods.SentenceCase:
                    rdoSentenceCase.Checked = true;
                    break;
                case CapitalizationsMethods.TitleCase:
                    rdoTitleCase.Checked = true;
                    break;
                case CapitalizationsMethods.CapitalizeAll:
                    rdoCapAll.Checked = true;
                    break;
                case CapitalizationsMethods.LowercaseAll:
                    rdoLowerAll.Checked = true;
                    break;
                default:
                    break;
            }
        }

        private void SetIndentationMethod(IndentationMethods method)
        {
            switch (method)
            {
                case IndentationMethods.Increase:
                    rdoIncreaseIndent.Checked = true;
                    break;
                case IndentationMethods.Decrease:
                    rdoDecreaseIndent.Checked = true;
                    break;
                default:
                    break;
            }
        }

        private void PopulateCustomFields()
        {
            cboCustom1.Items.Add("");
            cboCustom2.Items.Add("");
            cboCustom3.Items.Add("");
            cboCustom4.Items.Add("");
            cboCustom5.Items.Add("");
            cboCustom6.Items.Add("");

            foreach (string field in refToMainInterface.fieldArray)
            {
                cboCustom1.Items.Add(field);
                cboCustom2.Items.Add(field);
                cboCustom3.Items.Add(field);
                cboCustom4.Items.Add(field);
                cboCustom5.Items.Add(field);
                cboCustom6.Items.Add(field);
            }
        }

        private void SetStaticReadOnlyOptions()
        {
            chkArtistReadOnly.Checked = _artistReadOnly;
            chkAlbumReadOnly.Checked = _albumReadOnly;
            chkNameReadOnly.Checked = _nameReadOnly;
        }

        private void SetFilteringOptions()
        {
            chkFilterImages.Checked = _filterImages;
            chkFilterVideo.Checked = _filterVideo;
            chkUpdatedLyricsFilter.Checked = _filterUpdated;
            if (_saveStatus && _statusFieldExists)
                chkUpdatedLyricsFilter.Enabled = true;
            else
                chkUpdatedLyricsFilter.Enabled = false;
        }

        private void SetOtherOptions()
        {
            chkPrompt.Checked = _prompt;
            chkRemember.Checked = _remember;
            chkLyricsBrowser.Checked = _useLyricsBrowser;
            chkToolTips.Checked = _showToolTips;
            txtInstrumental.Text = _instrumental;
            chkBrackets.Checked = _brackets;
            chkBraces.Checked = _braces;
            chkParenthesis.Checked = _parenthesis;
        }

        private void SetAlwaysCapOptions()
        {
            txtLeaveCapped.Text = "";

            for (int i = 0; i < _alwaysCapArray.Length; i++)
                txtLeaveCapped.Text += _alwaysCapArray[i] + "\r\n";
        }

        public void SetSearchProviders()
        {
            lstSearchProviders.Items.Clear();
            for (int i = 0; i < _searchProviders.Length; i++)
            {
                lstSearchProviders.Items.Add(_searchProviders[i].Name);
            }

            if (lstSearchProviders.Items.Count > 0)
                lstSearchProviders.SelectedIndex = 0;
            else
            {
                btnEditSearchProvider.Enabled = false;
                btnDeleteSearchProvider.Enabled = false;
            }
        }

        #endregion

        #region Set Bools

        private void SetSaveStatus(bool TorF)
        {
            //MessageBox.Show("DEBUG: Entering SetSaveStatus");

            _saveStatus = TorF;
            if (_saveStatus && _useColors && _statusFieldExists)
                _statusColor = true;
            else
                _statusColor = false;

            //MessageBox.Show("DEBUG: Leaving SetSaveStatus");
        }

        private void SetUseColors(bool TorF)
        {
            //MessageBox.Show("DEBUG: Entering SetUseColors");

            _useColors = TorF;
            if (_saveStatus && _useColors && _statusFieldExists)
                _statusColor = true;
            else
                _statusColor = false;

            //MessageBox.Show("DEBUG: Leaving SetUseColors");
        }

        private void SetFieldExists(bool TorF)
        {
            //MessageBox.Show("DEBUG: Entering SetFieldExists");

            _statusFieldExists = TorF;
            if (_saveStatus && _useColors && _statusFieldExists)
                _statusColor = true;
            else
                _statusColor = false;

            //MessageBox.Show("DEBUG: Leaving SetFieldExists");
        }

        #endregion

        #region Viewed Status

        private void chkSaveStatus_CheckedChanged(object sender, EventArgs e)
        {
            ////MessageBox.Show("DEBUG: Entering chkSaveStatus_CheckedChanged");

            SetSaveStatus(chkSaveViewedStatus.Checked);

            chkUpdatedLyricsFilter.Enabled = _saveStatus;

            if (_statusColor)
                GetColorOptions();

            SetOptionsButtons();

            //MessageBox.Show("DEBUG: Leaving chkSaveStatus_CheckedChanged");
        }

        private void btnDatabaseField_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("DEBUG: Entering btnDatabaseField_Click");

            IMJFieldsAutomation fields;
            IMJFieldAutomation field;

            fields = refToMainInterface.mediaCenterReference.GetFields();
            field = fields.CreateFieldSimple("LTEStatus", "LTEStatus", 1, 1);

            SetFieldExists(true);

            SetOptionsButtons();

            //MessageBox.Show("DEBUG: Leaving btnDatabaseField_Click");
        }

        private void btnPurge_Click(object sender, EventArgs e)
        {
            ////MessageBox.Show("DEBUG: Entering btnPurge_Click");

            IMJFileAutomation file;
            string fileorFiles;
            int numFilesToPurge = 0;

            for (int i = 0; i < refToMainInterface.filesReference.GetNumberFiles(); i++)
            {
                file = refToMainInterface.filesReference.GetFile(i);
                if (file.Get("LTEStatus", false) != "")
                    numFilesToPurge += 1;
            }

            if (numFilesToPurge == 1)
                fileorFiles = " file.";
            else
                fileorFiles = " files.";

            if (MessageBox.Show("This will purge the status information for " +
                numFilesToPurge.ToString() + fileorFiles +
                "\n\nAre you sure?", "Purge Data?", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
            {
                //BatchProgress frmBatch = new BatchProgress();

                //frmBatch.totalProgressMaximum = refToMainInterface.filesReference.GetNumberFiles();
                //frmBatch.totalProgressCurrent = 0;
                //frmBatch.Show();

                refToMainInterface.prgTotalProgress.Maximum = refToMainInterface.filesReference.GetNumberFiles();
                refToMainInterface.prgTotalProgress.Value = 0;
                refToMainInterface.prgTotalProgress.Visible = true;

                for (int i = 0; i < refToMainInterface.filesReference.GetNumberFiles(); i++)
                {
                    file = refToMainInterface.filesReference.GetFile(i);
                    //frmBatch.currentFile = file.Artist + " - " + file.Name;
                    refToMainInterface.lblStatus.Text = "Purging...";
                    file.Set("LTEStatus", "");
                    //frmBatch.totalProgressCurrent += 1;
                    refToMainInterface.prgTotalProgress.Value += 1;
                }
                //frmBatch.Close();
                refToMainInterface.prgTotalProgress.Visible = false;
                refToMainInterface.lblStatus.Text = "";

                _colorsChanged = true;
            }

            //MessageBox.Show("DEBUG: Leaving btnPurge_Click");
        }

        #endregion

        #region Color Options

        private void chkUseColors_CheckedChanged(object sender, EventArgs e)
        {
            //MessageBox.Show("DEBUG: Entering chkUseColors_CheckedChanged");

            if (chkUseColors.Checked)
            {
                SetUseColors(true);
                GetColorOptions();
                lblHasLyrics.ForeColor = _hasLyricsColor;
                lblNoLyrics.ForeColor = _noLyricsColor;
                lblLyricsUpdated.ForeColor = _updatedLyricsColor;
                chkColorLegend.Enabled = true;
            }
            else
            {
                SetUseColors(false);
                _hasLyricsColor = Color.Black;
                _noLyricsColor = Color.Black;
                _updatedLyricsColor = Color.Black;
                _colorLegend = false;
                chkColorLegend.Enabled = false;
            }

            SetOptionsButtons();

            //MessageBox.Show("DEBUG: Leaving chkUseColors_CheckedChanged");
        }

        private void GetColorOptions()
        {
            //MessageBox.Show("DEBUG: Entering GetColorOptions");

            ModifyRegistry leRegistry = new ModifyRegistry();
            leRegistry.SubKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

            if (leRegistry.Read("HasLyricsColor") != null)
                _hasLyricsColor = Cambia.CoreLib.Snippets00001.HexStringToColor(leRegistry.Read("HasLyricsColor"));
            if (leRegistry.Read("NoLyricsColor") != null)
                _noLyricsColor = Cambia.CoreLib.Snippets00001.HexStringToColor(leRegistry.Read("NoLyricsColor"));

            if (_statusColor)
            {
                if (leRegistry.Read("UpdatedLyricsColor") != null)
                    _updatedLyricsColor = Cambia.CoreLib.Snippets00001.HexStringToColor(leRegistry.Read("UpdatedLyricsColor"));
            }
            else
            {
                _updatedLyricsColor = Color.Black;
            }

            //MessageBox.Show("DEBUG: Leaving GetColorOptions");
        }

        private void btnHasLyricsColor_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("DEBUG: Entering btnHasLyricsColor_Click");

            dlgColor.Color = _hasLyricsColor;
            dlgColor.ShowDialog();

            if (_hasLyricsColor != dlgColor.Color)
                _colorsChanged = true;

            _hasLyricsColor = dlgColor.Color;
            lblHasLyrics.ForeColor = _hasLyricsColor;

            //MessageBox.Show("DEBUG: Leaving btnHasLyricsColor_Click");
        }

        private void btnNoLyricsColor_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("DEBUG: Entering btnNoLyricsColor_Click");

            dlgColor.Color = _noLyricsColor;
            dlgColor.ShowDialog();

            if (_noLyricsColor != dlgColor.Color)
                _colorsChanged = true;

            _noLyricsColor = dlgColor.Color;
            lblNoLyrics.ForeColor = _noLyricsColor;

            //MessageBox.Show("DEBUG: Leaving btnNoLyricsColor_Click");
        }

        private void btnUpdatedLyricsColor_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("DEBUG: Entering btnUpdatedLyricsColor_Click");

            dlgColor.Color = _updatedLyricsColor;
            dlgColor.ShowDialog();

            if (_updatedLyricsColor != dlgColor.Color)
                _colorsChanged = true;

            _updatedLyricsColor = dlgColor.Color;
            lblLyricsUpdated.ForeColor = _updatedLyricsColor;

            //MessageBox.Show("DEBUG: Leaving btnUpdatedLyricsColor_Click");
        }

        private void chkColorLegend_CheckedChanged(object sender, EventArgs e)
        {
            _colorLegend = chkColorLegend.Checked;
        }

        #endregion

        #region AutoCorrect Options

        private void chkCleanSpacing_CheckedChanged(object sender, EventArgs e)
        {
            _cleanSpacing = chkCleanSpacing.Checked;
            rdoRemoveAllExtraSpacing.Enabled = chkCleanSpacing.Checked;
            rdoRemoveExtraSpacingLeaveStanzas.Enabled = chkCleanSpacing.Checked;
        }

        private void chkFixCapitalization_CheckedChanged(object sender, EventArgs e)
        {
            _fixCapitalization = chkFixCapitalization.Checked;
            rdoSentenceCase.Enabled = chkFixCapitalization.Checked;
            rdoTitleCase.Enabled = chkFixCapitalization.Checked;
            rdoCapAll.Enabled = chkFixCapitalization.Checked;
            rdoLowerAll.Enabled = chkFixCapitalization.Checked;
        }

        private void chkChangeIndentation_CheckedChanged(object sender, EventArgs e)
        {
            _changeIndentation = chkChangeIndentation.Checked;
            rdoIncreaseIndent.Enabled = chkChangeIndentation.Checked;
            rdoDecreaseIndent.Enabled = chkChangeIndentation.Checked;
        }

        private void rdoRemoveAllExtraSpacing_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoRemoveAllExtraSpacing.Checked)
                _cleanSpacingMethod = CleanSpacingMethods.RemoveAllExtraWhitspace;
        }

        private void rdoRemoveExtraSpacingLeaveStanzas_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoRemoveExtraSpacingLeaveStanzas.Checked)
                _cleanSpacingMethod = CleanSpacingMethods.RemoveExtraWhitespaceLeaveStanzas;
        }

        private void rdoSentenceCase_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoSentenceCase.Checked)
                _capitalizationMethod = CapitalizationsMethods.SentenceCase;
        }

        private void rdoTitleCase_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoTitleCase.Checked)
                _capitalizationMethod = CapitalizationsMethods.TitleCase;
        }

        private void rdoCapAll_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoCapAll.Checked)
                _capitalizationMethod = CapitalizationsMethods.CapitalizeAll;
        }

        private void rdoLowerAll_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoLowerAll.Checked)
                _capitalizationMethod = CapitalizationsMethods.LowercaseAll;
        }

        private void rdoIncreaseIndent_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoIncreaseIndent.Checked)
                _indentationMethod = IndentationMethods.Increase;
        }

        private void rdoDecreaseIndent_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoDecreaseIndent.Checked)
                _indentationMethod = IndentationMethods.Decrease;
        }

        private void chkCheckSpelling_CheckedChanged(object sender, EventArgs e)
        {
            _checkSpelling = chkCheckSpelling.Checked;
        }

        private void chkFixLineFeeds_CheckedChanged(object sender, EventArgs e)
        {
            _fixLF = chkFixLineFeeds.Checked;
        }

        private void chkAddHeader_CheckedChanged(object sender, EventArgs e)
        {
            _addHeader = chkAddHeader.Checked;
        }

        private void chkAddFooter_CheckedChanged(object sender, EventArgs e)
        {
            _addFooter = chkAddFooter.Checked;
        }

        private void chkFixQuotes_CheckedChanged(object sender, EventArgs e)
        {
            _fixQuotes = chkFixQuotes.Checked;
        }

        private void chkStripBracketedText_CheckedChanged(object sender, EventArgs e)
        {
            _stripBracketedText = chkStripBracketedText.Checked;
        }

        #endregion

        #region Tools Options

        private void udIndent_ValueChanged(object sender, EventArgs e)
        {
            _indentSize = (Int32)udIndent.Value;
        }

        private void cboChooseDictionary_SelectedIndexChanged(object sender, EventArgs e)
        {
            _dictionaryFile = cboChooseDictionary.Text;
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            openFileDialog.ShowDialog();

            if (File.Exists(openFileDialog.FileName))
            {
                FileStream file = new FileStream(openFileDialog.FileName, FileMode.Open, FileAccess.Read);
                StreamReader sr = new StreamReader(file);

                ArrayList tempArray = new ArrayList(_alwaysCapArray);

                while (!sr.EndOfStream)
                    tempArray.Add(sr.ReadLine());

                sr.Close();
                file.Close();

                _alwaysCapArray = new string[tempArray.Count];
                tempArray.CopyTo(_alwaysCapArray);

                Array.Sort(_alwaysCapArray);

                SetAlwaysCapOptions();
            }
        }

        private void chkBrackets_CheckedChanged(object sender, EventArgs e)
        {
            _brackets = chkBrackets.Checked;
        }

        private void chkBraces_CheckedChanged(object sender, EventArgs e)
        {
            _braces = chkBraces.Checked;
        }

        private void chkParenthesis_CheckedChanged(object sender, EventArgs e)
        {
            _parenthesis = chkParenthesis.Checked;
        }

        #endregion

        #region SearchProvider Options

        private void btnNewSearchProvider_Click(object sender, EventArgs e)
        {
            NewSearchProvider newProvider = new NewSearchProvider(refToMainInterface, this);
            newProvider.Text = "New Lyrics Site";

            newProvider.Show();
            
            _searchProviders = refToMainInterface.SearchProviders;
            SetSearchProviders();
        }

        private void btnEditSearchProvider_Click(object sender, EventArgs e)
        {
            NewSearchProvider editProvider = new NewSearchProvider(refToMainInterface, this, lstSearchProviders.SelectedIndex);
            editProvider.Text = "Edit Lyrics Site";
            editProvider.txtName.Text = currentSearchProvider.Name;
            editProvider.txtURL.Text = currentSearchProvider.SearchURL;
            editProvider.chkRemoveSpaces.Checked = currentSearchProvider.StripSpaces;

            editProvider.Show();
        }

        private void lstSearchProviders_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstSearchProviders.SelectedItems.Count > 0)
            {
                currentSearchProvider = _searchProviders[lstSearchProviders.SelectedIndex];
                btnEditSearchProvider.Enabled = true;
                btnDeleteSearchProvider.Enabled = true;
            }
            else
            {
                btnDeleteSearchProvider.Enabled = false;
                btnEditSearchProvider.Enabled = false;
            }
        }

        private void btnDeleteSearchProvider_Click(object sender, EventArgs e)
        {
            int tempIndex = lstSearchProviders.SelectedIndex;

            ModifyRegistry leRegistry = new ModifyRegistry();
            leRegistry.SubKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

            if (leRegistry.Read("Search") == _searchProviders[lstSearchProviders.SelectedIndex].Name)
                leRegistry.Write("Search", "");

            ArrayList tempArray = new ArrayList(_searchProviders);
            tempArray.RemoveAt(lstSearchProviders.SelectedIndex);
            _searchProviders = new SearchProvider[tempArray.Count];
            tempArray.CopyTo(_searchProviders);
            Array.Sort(_searchProviders);

            refToMainInterface.SearchProviders = _searchProviders;

            SetSearchProviders();

            if (tempIndex > 0)
                lstSearchProviders.SelectedIndex = tempIndex - 1;
        }

        private void lstSearchProviders_DoubleClick(object sender, EventArgs e)
        {
            if (lstSearchProviders.SelectedItems.Count > 0)
                btnEditSearchProvider_Click(sender, e);
        }

        #endregion

        #region Misc Options

        private void cboCustom1_SelectedIndexChanged(object sender, EventArgs e)
        {
            _custom1 = cboCustom1.Text;
            if (cboCustom1.Text == "")
            {
                chkC1ReadOnly.Checked = false;
                chkC1ReadOnly.Enabled = false;
            }
            else
            {
                chkC1ReadOnly.Enabled = true;

                //lblCustom2.Enabled = true;
                //cboCustom2.Enabled = true;
                //chkC2ReadOnly.Enabled = true;
            }
        }

        private void cboCustom2_SelectedIndexChanged(object sender, EventArgs e)
        {
            _custom2 = cboCustom2.Text;
            if (cboCustom2.Text == "")
            {
                chkC2ReadOnly.Checked = false;
                chkC2ReadOnly.Enabled = false;
            }
            else
            {
                chkC2ReadOnly.Enabled = true;

                //lblCustom3.Enabled = true;
                //cboCustom3.Enabled = true;
                //chkC3ReadOnly.Enabled = true;
            }
        }

        private void cboCustom3_SelectedIndexChanged(object sender, EventArgs e)
        {
            _custom3 = cboCustom3.Text;
            if (cboCustom3.Text == "")
            {
                chkC3ReadOnly.Checked = false;
                chkC3ReadOnly.Enabled = false;
            }
            else
            {
                chkC3ReadOnly.Enabled = true;

                //lblCustom4.Enabled = true;
                //cboCustom4.Enabled = true;
                //chkC4ReadOnly.Enabled = true;
            }
        }

        private void cboCustom4_SelectedIndexChanged(object sender, EventArgs e)
        {
            _custom4 = cboCustom4.Text;
            if (cboCustom4.Text == "")
            {
                chkC4ReadOnly.Checked = false;
                chkC4ReadOnly.Enabled = false;
            }
            else
            {
                chkC4ReadOnly.Enabled = true;

                //lblCustom5.Enabled = true;
                //cboCustom5.Enabled = true;
                //chkC5ReadOnly.Enabled = true;
            }
        }

        private void cboCustom5_SelectedIndexChanged(object sender, EventArgs e)
        {
            _custom5 = cboCustom5.Text;
            if (cboCustom5.Text == "")
            {
                chkC5ReadOnly.Checked = false;
                chkC5ReadOnly.Enabled = false;
            }
            else
            {
                chkC5ReadOnly.Enabled = true;

                //lblCustom6.Enabled = true;
                //cboCustom6.Enabled = true;
                //chkC6ReadOnly.Enabled = true;
            }
        }

        private void cboCustom6_SelectedIndexChanged(object sender, EventArgs e)
        {
            _custom6 = cboCustom6.Text;
            if (cboCustom6.Text == "")
            {
                chkC6ReadOnly.Checked = false;
                chkC6ReadOnly.Enabled = false;
            }
            else
                chkC6ReadOnly.Enabled = true;
        }

        private void chkC1ReadOnly_CheckedChanged(object sender, EventArgs e)
        {
            _c1ReadOnly = chkC1ReadOnly.Checked;
        }

        private void chkC2ReadOnly_CheckedChanged(object sender, EventArgs e)
        {
            _c2ReadOnly = chkC2ReadOnly.Checked;
        }

        private void chkC3ReadOnly_CheckedChanged(object sender, EventArgs e)
        {
            _c3ReadOnly = chkC3ReadOnly.Checked;
        }

        private void chkC4ReadOnly_CheckedChanged(object sender, EventArgs e)
        {
            _c4ReadOnly = chkC4ReadOnly.Checked;
        }

        private void chkC5ReadOnly_CheckedChanged(object sender, EventArgs e)
        {
            _c5ReadOnly = chkC5ReadOnly.Checked;
        }

        private void chkC6ReadOnly_CheckedChanged(object sender, EventArgs e)
        {
            _c6ReadOnly = chkC6ReadOnly.Checked;
        }

        private void chkFilterImages_CheckedChanged(object sender, EventArgs e)
        {
            _filterImages = chkFilterImages.Checked;
        }

        private void chkFilterVideo_CheckedChanged(object sender, EventArgs e)
        {
            _filterVideo = chkFilterVideo.Checked;
        }
        
        private void chkUpdatedLyricsFilter_CheckedChanged(object sender, EventArgs e)
        {
            _filterUpdated = chkUpdatedLyricsFilter.Checked;
        }

        private void chkPrompt_CheckedChanged(object sender, EventArgs e)
        {
            _prompt = chkPrompt.Checked;
        }

        private void chkRemember_CheckedChanged(object sender, EventArgs e)
        {
            _remember = chkRemember.Checked;
        }


        private void chkLyricsBrowser_CheckedChanged(object sender, EventArgs e)
        {
            _useLyricsBrowser = chkLyricsBrowser.Checked;
        }

        private void chkToolTips_CheckedChanged(object sender, EventArgs e)
        {
            _showToolTips = chkToolTips.Checked;

            if (_showToolTips != refToMainInterface.ShowToolTips)
                _toolTipsChanged = true;
            else
                _toolTipsChanged = false;
        }

        private void chkArtistReadOnly_CheckedChanged(object sender, EventArgs e)
        {
            _artistReadOnly = chkArtistReadOnly.Checked;
        }

        private void chkAlbumReadOnly_CheckedChanged(object sender, EventArgs e)
        {
            _albumReadOnly = chkAlbumReadOnly.Checked;
        }

        private void chkNameReadOnly_CheckedChanged(object sender, EventArgs e)
        {
            _nameReadOnly = chkNameReadOnly.Checked;
        }

        #endregion

        #region Save Options

        private void SaveOptions()
        {
            ModifyRegistry leRegistry = new ModifyRegistry();
            leRegistry.SubKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

            SaveColorOptions(leRegistry);
            SaveViewedStatusOptions(leRegistry);
            SaveAutoCorrectOptions(leRegistry);
            SaveHeaderFooterOptions(leRegistry);
            SaveIndentOptions(leRegistry);
            SaveLegendOptions(leRegistry);
            SaveDictionaryOptions(leRegistry);
            SaveCustomFieldsOptions(leRegistry);
            SaveStaticReadOnlyOptions(leRegistry);
            SaveFilteringOptions(leRegistry);
            SaveOtherOptions(leRegistry);
            SaveStripBracketedTextOptions(leRegistry);
            SaveAlwaysCappedOptions();
            //SaveSearchProvidersOptions();
        }

        private void SaveColorOptions(ModifyRegistry regOptions)
        {
            regOptions.Write("UseColors", _useColors.ToString());

            if (_useColors)
            {
                regOptions.Write("HasLyricsColor", Cambia.CoreLib.Snippets00002.ColorToHexString(_hasLyricsColor));
                regOptions.Write("NoLyricsColor", Cambia.CoreLib.Snippets00002.ColorToHexString(_noLyricsColor));
                if(_statusColor)
                    regOptions.Write("UpdatedLyricsColor", Cambia.CoreLib.Snippets00002.ColorToHexString(_updatedLyricsColor));
            }
        }

        private void SaveViewedStatusOptions(ModifyRegistry regOptions)
        {
            regOptions.Write("SaveStatus", _saveStatus.ToString());
        }

        private void SaveAutoCorrectOptions(ModifyRegistry regOptions)
        {
            regOptions.Write("CleanSpacing", _cleanSpacing.ToString());
            regOptions.Write("CleanSpacingMethod", _cleanSpacingMethod.ToString());
            regOptions.Write("FixCapitalization", _fixCapitalization.ToString());
            regOptions.Write("CapitalizationMethod", _capitalizationMethod.ToString());
            regOptions.Write("ChangeIndentation", _changeIndentation.ToString());
            regOptions.Write("IndentationMethod", _indentationMethod.ToString());
            regOptions.Write("CheckSpelling", _checkSpelling.ToString());
            regOptions.Write("FixLF", _fixLF.ToString());
            regOptions.Write("AddHeader", _addHeader.ToString());
            regOptions.Write("AddFooter", _addFooter.ToString());
            regOptions.Write("FixQuotes", _fixQuotes.ToString());
            regOptions.Write("StripBracketedText", _stripBracketedText.ToString());
        }

        private void SaveHeaderFooterOptions(ModifyRegistry regOptions)
        {
            regOptions.Write("Header", txtHeader.Text);
            regOptions.Write("Footer", txtFooter.Text);
        }

        private void SaveIndentOptions(ModifyRegistry regOptions)
        {
            regOptions.Write("IndentSize", _indentSize.ToString());
        }

        private void SaveLegendOptions(ModifyRegistry regOptions)
        {
            if(_useColors)
                regOptions.Write("ShowLegend", _colorLegend.ToString());
        }

        private void SaveDictionaryOptions(ModifyRegistry regOptions)
        {
            regOptions.Write("DictionaryFile", _dictionaryFile);
        }

        private void SaveCustomFieldsOptions(ModifyRegistry regOptions)
        {
            regOptions.Write("Custom1", _custom1);
            regOptions.Write("Custom2", _custom2);
            regOptions.Write("Custom3", _custom3);
            regOptions.Write("Custom4", _custom4);
            regOptions.Write("Custom5", _custom5);
            regOptions.Write("Custom6", _custom6);
            regOptions.Write("Custom1ReadOnly", _c1ReadOnly);
            regOptions.Write("Custom2ReadOnly", _c2ReadOnly);
            regOptions.Write("Custom3ReadOnly", _c3ReadOnly);
            regOptions.Write("Custom4ReadOnly", _c4ReadOnly);
            regOptions.Write("Custom5ReadOnly", _c5ReadOnly);
            regOptions.Write("Custom6ReadOnly", _c6ReadOnly);
        }

        private void SaveStaticReadOnlyOptions(ModifyRegistry regOptions)
        {
            regOptions.Write("ArtistReadOnly", _artistReadOnly.ToString());
            regOptions.Write("AlbumReadOnly", _albumReadOnly.ToString());
            regOptions.Write("NameReadOnly", _nameReadOnly.ToString());
        }

        private void SaveFilteringOptions(ModifyRegistry regOptions)
        {
            regOptions.Write("FilterImages", _filterImages);
            regOptions.Write("FilterVideo", _filterVideo);
            regOptions.Write("FilterUpdated", _filterUpdated);
        }

        private void SaveOtherOptions(ModifyRegistry regOptions)
        {
            regOptions.Write("Prompt", _prompt);
            regOptions.Write("Remember", _remember);
            regOptions.Write("UseLyricsBrowser", _useLyricsBrowser);
            regOptions.Write("ShowToolTips", _showToolTips);
            regOptions.Write("Instrumental", _instrumental);
        }

        private void SaveStripBracketedTextOptions(ModifyRegistry regOptions)
        {
            regOptions.Write("Brackets", _brackets);
            regOptions.Write("Braces", _braces);
            regOptions.Write("Parenthesis", _parenthesis);
        }

        private void SaveAlwaysCappedOptions()
        {
            if (_appPath != "")
            {
                FileStream file = new FileStream(_appPath + @"\alwayscap.txt", FileMode.Create, FileAccess.Write);
                StreamWriter sw = new StreamWriter(file);
                sw.Write(txtLeaveCapped.Text);
                sw.Flush();
                file.Flush();
                sw.Close();
                file.Close();
            }

            GetAlwaysCapOptions();
        }

        private void GetAlwaysCapOptions()
        {
            if (File.Exists(_appPath + @"\alwayscap.txt"))
            {

                FileStream file = new FileStream(_appPath + @"\alwayscap.txt", FileMode.Open, FileAccess.Read);
                StreamReader sr = new StreamReader(file);

                ArrayList tempArray = new ArrayList();

                while (!sr.EndOfStream)
                    tempArray.Add(sr.ReadLine());

                sr.Close();
                file.Close();

                _alwaysCapArray = new string[tempArray.Count];
                tempArray.CopyTo(_alwaysCapArray);

                Array.Sort(_alwaysCapArray);
            }
            else
                _alwaysCapArray = new string[0];
        }

        #endregion
    }
}