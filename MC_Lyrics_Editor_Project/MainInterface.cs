#region Description
/*
 * Description: Aids in the review and editing of lyrics in songs added to Media Center's Library
 *
 * Author: DTM Slopworks
 *
 * Plugin Creation Date:
 * 05/05/2006
 * Version Number:
 * 2.1
 * Template Created by Mr ChriZ
 */

/*
 * Note - I use calls to MessageBox.Show in order to aid in debugging. I put one at the
 * beginning and end of every method so I can see which methods are causing problems.
 * Then I comment them out so they don't drive me nuts. ;) I use the "DEBUG:" text
 * in them all so I can easily do a search and replace to turn them all on or off at will.
 */
#endregion

using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Web;
using MediaCenter;
using DTM.Utilities.Playlist;
using DTM.Utilities.Undo;
using DTM.Utilities.SearchProvider;
using Utility.ModifyRegistry;
using NetSpell.SpellChecker;
using Cambia.CoreLib;

namespace MC_Lyrics_Editor
{
    #region Interop Program ID Registration

    /* 
     * The interop services allow the plugin to be registered with a CLSID so Media Center
     * can find it. The Prog ID must match with that in the registry in order for 
     * MC to be able to pick up the plugin.
     */
    [System.Runtime.InteropServices.ProgId ( "LyricsEditor_MCPlugin.CSLyricsEditor" )]
    //A fixed CLSID. Without this it changes with every build, leaving old registrations behind.
    [System.Runtime.InteropServices.Guid ( "EF4F7E27-9226-4D41-8A05-D790315F7B30" )]
    
    #endregion

    public partial class MainInterface : UserControl
    {
        #region Attributes

            #region Media Center References

            //These are the Interfaces to Media Center
            //These are set when Media Center calls the Init Method       
            public IMJAutomation mediaCenterReference;
            public IMJFilesAutomation filesReference;
            public IMJFileAutomation fileReference;

            #endregion

            #region Options Variables

            //Keeps track of whether or not we're saving the Updated Status on files
            private bool _saveStatus;

            //Keeps track of whether or not the LTEStatus field exists in the database
            private bool _statusFieldExists;

            //Keeps track of whether or not we're using different colors in the file list
            private bool _useColors;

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
            private bool _filterUpdatedChanged;

            private bool _prompt;
            private bool _remember;
            private bool _useLyricsBrowser;
            private bool _showToolTips;

            private string _instrumental;

            private bool _brackets;
            private bool _braces;
            private bool _parenthesis;

            private bool _artistReadOnly;
            private bool _albumReadOnly;
            private bool _nameReadOnly;

            public string[] fieldArray;

            private SearchProvider currentSearchProvider;

            #region Color Variables

            //Stores the color used for files with lyrics
            private Color _hasLyricsColor;

            //Stores the color used for files without lyrics
            private Color _noLyricsColor;

            //Stores the color used for files that have had their lyrics updated in Lyrics Editor
            private Color _updatedLyricsColor;

            #endregion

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

            #region Undo Redo
            
            private ArrayList undoArray;
            private int undoPointer;
            private int redoPointer;
            private string curAction;
            private string prevAction;
            private bool opening;
            //Save the line breaks even if nothing else changed
            private bool fixLineBreaks;

            #endregion

            #endregion

            #region File Preview

            //Global storage used to keep track of previous playback state when user uses the Preview feature
            //Stores the previous contents of Playing Now before Preview wipes it all out
            private IMJFilesAutomation previousPlayingNow;

            //The Playing Now index of the song previously referenced by Playing Now
            private int previousSongIndex;

            //The position the previous song was in when we used Preview
            private int previousSongPosition;

            //The previous state of playback (playing, paused, or stopped)
            private int previousPlaybackState;

            //Global flag used to keep track of whether or not we're currently previewing a track so even if the
            //File List gets redrawn, the "Return" button will maintain the correct state
            private bool previewing;

            #endregion

            #region File List

            //Global storage used to keep track of previously selected file during list refreshes
            private int selectedFileIndex;

            //Global flag that keeps track of whether or not a file is selected. Used to pass into the
            //lstvFileList_SelectedIndexChanged event handler so we'll know if the selection is changing to
            //a selected state or an unselected state
            private bool fileSelected;

            //The ListView Column definitions and variablesused to make sure the columns are put back
            //in the proper order when the plugin restarts
            private System.Windows.Forms.ColumnHeader artistColumn;
            private System.Windows.Forms.ColumnHeader nameColumn;
            private int artistPosition;
            private int namePosition;

            //Used to time 5 seconds after which time ListView Column sizes and positions can be saved
            //This is a hack to work around the fact that the Column Resized and Repositioned events get
            //triggered when they're created, overwriting their values in the registry
            private int timerTicks;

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

            #region Other

            //Global flag used to keep track of whether or not a file should be updated when changing selection
            //in the List View. Really only used for the "Next (No Save)" button
            private bool updateFile;

            //Our Options Form
            private frmOptions optionsForm;

            //Global array of playlists
            private Playlist[] playlistsArray;

            //Global flag used to keep track of whether or not a file has changed
            private bool fileChanged;

            private string lastPlaylist;

            private string _appPath;

            private string[] _alwaysCapArray;

            private int lastSpacingCommand; //0 - open menu, 1 - remove all, 2 - remove leave
            private int lastCapCommand; //0 - open menu, 1 - sentence, 2 - title, 3 - cap all, 4 - lower all
            private int lastHeaderFooterCommand; //0 - open menu, 1 - header, 2 - footer, 3 - header & footer
            private int lastInstrumentalCommand; //0 - open menu, 1 - file, 2 - all

            private bool _colorsChanged;
            private bool _toolTipsChanged;

            private int sortedColumn;
            private bool sortedAscending;
   
            private string _newLyrics;

            private bool _optionsOpen;
            private bool _browserOpen;
            private bool leaving;

            private SearchProvider[] _searchProviders;

        #endregion

        #endregion                              

        #region Properties

            #region Options Variables

            public bool SaveStatus
            {
                get { return _saveStatus; }
                set { _saveStatus = value; }
            }

            public bool StatusFieldExists
            {
                get { return _statusFieldExists; }
                set { _statusFieldExists = value; }
            }

            public bool UseColors
            {
                get { return _useColors; }
                set { _useColors = value; }
            }

            public bool StatusColor
            {
                get { return _statusColor; }
                set { _statusColor = value; }
            }

            public bool ColorLegend
            {
                get { return _colorLegend; }
                set { _colorLegend = value; }
            }

            public int IndentSize
            {
                get { return _indentSize; }
                set { _indentSize = value; }
            }

            public string DictionaryFolder
            {
                get { return _dictionaryFolder; }
                set { _dictionaryFolder = value; }
            }

            public string DictionaryFile
            {
                get { return _dictionaryFile; }
                set { _dictionaryFile = value; }
            }

            public bool FilterImages
            {
                get { return _filterImages; }
                set { _filterImages = value; }
            }

            public bool FilterVideo
            {
                get { return _filterVideo; }
                set { _filterVideo = value; }
            }

            public bool FilterUpdated
            {
                get { return _filterUpdated; }
                set { _filterUpdated = value; }
            }

            public bool FilterUpdatedChanged
            {
                set { _filterUpdatedChanged = value; }
            }

            public bool Prompt
            {
                get { return _prompt; }
                set { _prompt = value; }
            }

            public bool Remember
            {
                get { return _remember; }
                set { _remember = value; }
            }

            public string Instrumental
            {
                get { return _instrumental; }
                set { _instrumental = value; }
            }

            public bool Brackets
            {
                get { return _brackets; }
                set { _brackets = value; }
            }

            public bool Braces
            {
                get { return _braces; }
                set { _braces = value; }
            }

            public bool Parenthesis
            {
                get { return _parenthesis; }
                set { _parenthesis = value; }
            }

            public bool ArtistReadOnly
            {
                get { return _artistReadOnly; }
                set { _artistReadOnly = value; }
            }

            public bool AlbumReadOnly
            {
                get { return _albumReadOnly; }
                set { _albumReadOnly = value; }
            }

            public bool NameReadOnly
            {
                get { return _nameReadOnly; }
                set { _nameReadOnly = value; }
            }

            public bool ShowToolTips
            {
                get { return _showToolTips; }
                set { _showToolTips = value; }
            }

            public bool UseLyricsBrowser
            {
                get { return _useLyricsBrowser; }
                set { _useLyricsBrowser = value; }
            }

            #endregion

            #region Color Variables

            public Color HasLyricsColor
            {
                get { return _hasLyricsColor; }
                set { _hasLyricsColor = value; }
            }

            public Color NoLyricsColor
            {
                get { return _noLyricsColor; }
                set { _noLyricsColor = value; }
            }

            public Color UpdatedLyricsColor
            {
                get { return _updatedLyricsColor; }
                set { _updatedLyricsColor = value; }
            }

            #endregion

            #region AutoCorrect Options

            public bool CleanSpacing
            {
                get { return _cleanSpacing; }
                set { _cleanSpacing = value; }
            }

            public bool FixCapitalization
            {
                get { return _fixCapitalization; }
                set { _fixCapitalization = value; }
            }

            public bool ChangeIndentation
            {
                get { return _changeIndentation; }
                set { _changeIndentation = value; }
            }

            public bool CheckSpelling
            {
                get { return _checkSpelling; }
                set { _checkSpelling = value; }
            }

            public bool FixLF
            {
                get { return _fixLF; }
                set { _fixLF = value; }
            }

            public bool AddHeader
            {
                get { return _addHeader; }
                set { _addHeader = value; }
            }

            public bool AddFooter
            {
                get { return _addFooter; }
                set { _addFooter = value; }
            }

            public bool FixQuotes
            {
                get { return _fixQuotes; }
                set { _fixQuotes = value; }
            }

            public bool StripBracketedText
            {
                get { return _stripBracketedText; }
                set { _stripBracketedText = value; }
            }

            public CleanSpacingMethods CleanSpacingMethod
            {
                get { return _cleanSpacingMethod; }
                set { _cleanSpacingMethod = value; }
            }

            public CapitalizationsMethods CapitalizationMethod
            {
                get { return _capitalizationMethod; }
                set { _capitalizationMethod = value; }
            }

            public IndentationMethods IndentationMethod
            {
                get { return _indentationMethod; }
                set { _indentationMethod = value; }
            }

            #endregion

            #region Header Footer

            public string Header
            {
                get { return _header; }
                set { _header = value; }
            }



            public string Footer
            {
                get { return _footer; }
                set { _footer = value; }
            }

            #endregion

            #region Custom Fields

            public string Custom1
            {
                get { return _custom1; }
                set { _custom1 = value; }
            }

            public string Custom2
            {
                get { return _custom2; }
                set { _custom2 = value; }
            }

            public string Custom3
            {
                get { return _custom3; }
                set { _custom3 = value; }
            }

            public string Custom4
            {
                get { return _custom4; }
                set { _custom4 = value; }
            }

            public string Custom5
            {
                get { return _custom5; }
                set { _custom5 = value; }
            }

            public string Custom6
            {
                get { return _custom6; }
                set { _custom6 = value; }
            }

            public bool C1ReadOnly
            {
                get { return _c1ReadOnly; }
                set { _c1ReadOnly = value; }
            }

            public bool C2ReadOnly
            {
                get { return _c2ReadOnly; }
                set { _c2ReadOnly = value; }
            }

            public bool C3ReadOnly
            {
                get { return _c3ReadOnly; }
                set { _c3ReadOnly = value; }
            }

            public bool C4ReadOnly
            {
                get { return _c4ReadOnly; }
                set { _c4ReadOnly = value; }
            }

            public bool C5ReadOnly
            {
                get { return _c5ReadOnly; }
                set { _c5ReadOnly = value; }
            }

            public bool C6ReadOnly
            {
                get { return _c6ReadOnly; }
                set { _c6ReadOnly = value; }
            }

            #endregion

            #region Other

            public string AppPath
            {
                get { return _appPath; }
                set { _appPath = value; }
            }

            public string[] AlwaysCapArray
            {
                get { return _alwaysCapArray; }
                set { _alwaysCapArray = value; }
            }

            public bool ColorsChanged
            {
                get { return _colorsChanged; }
                set { _colorsChanged = value; }
            }

            public bool ToolTipsChanged
            {
                get { return _toolTipsChanged; }
                set { _toolTipsChanged = value; }
            }

            public bool OptionsOpen
            {
                get { return _optionsOpen; }
                set { _optionsOpen = value; }
            }

            public bool BrowserOpen
            {
                get { return _browserOpen; }
                set { _browserOpen = value; }
            }

            public string NewLyrics
            {
                get { return _newLyrics; }
                set { _newLyrics = value; }
            }

            public SearchProvider[] SearchProviders
            {
                get { return _searchProviders; }
                set { _searchProviders = value; }
            }

            #endregion

        #endregion

        #region Constructor
        /// <summary>
        /// This is the main constructor for the plugin
        /// </summary>
        public MainInterface ( )
        {
            
        }
        #endregion

        #region Form
        /// <summary>
        /// After the plugin has been created Media Center 
        /// will call the following method, giving us a reference
        /// to the Media Center interface.
        /// </summary>
        /// <param name="MediaJukebox">
        /// Media Center Reference
        /// </param>        
        public void Init ( object mediaCenterRef )
        {
            //MessageBox.Show("DEBUG: Entering Init");

            //Get our MJAutomation Interface
            
            try
            {
                //this.mediaCenterReference = mediaCenterReference;
                this.mediaCenterReference = new IMJAutomation(mediaCenterRef);
                //Media Center's own skinning stays off, so that SkinTheme alone colors the plugin and
                //the windows and menus it opens later. This may also affect Media Center's own windows.
                this.mediaCenterReference.EnableSkinning(0);
                InitializeComponent();
                hostBack = this.BackColor;
                hostText = this.ForeColor;
                ScaleLayout();
                SetUpFileList();
                ApplyTheme();
            }
            catch (Exception e)
            {
                MessageBox.Show("A Fatal error has occured while creating CS Template plugin:-" + e.Message +
                                 "\n The Failure Occured" +
                                 "\n In Class Object " + e.Source +
                                 "\n when calling Method " + e.TargetSite +
                                 "\n \n The following Inner Exception was caused" + e.InnerException +
                                 "\n \n The Stack Trace Follows: \n\n" + e.StackTrace);
                this.Enabled = false;
            }

            undoArray = new ArrayList();

            leaving = true;

            //Get our timer started
            timerTicks = 0;
            tmrColumns.Interval = 1000;
            tmrColumns.Start();

            this.artistColumn = new System.Windows.Forms.ColumnHeader();
            this.nameColumn = new System.Windows.Forms.ColumnHeader();
            
            //Retrieve Options
            GetOptions();

            updateFile = true;

            previewing = false;

            //Get our list of playlists and populate the combobox
            fileSelected = false;
            selectedFileIndex = -1;
            fileChanged = false;
            LoadPlaylists(ref cboPlaylists);
            if (cboPlaylists.Items.Contains(lastPlaylist))
                cboPlaylists.SelectedItem = lastPlaylist;
            else
                cboPlaylists.SelectedItem = "Playing Now";

            //Make sure the options controls reflect their settings
            ShowOptions();
            ShowFormToolTips();

            //MessageBox.Show("DEBUG: Leaving Init");
        }

        private void MainInterface_VisibleChanged(object sender, EventArgs e)
        {
            //The skin may have changed while another view was open
            if (Visible && theme != null)
                ApplyTheme();

            if (leaving)
            {
                UpdateFile(ref fileReference);
                SaveSearchProvidersOptions();
            }
        }

        private void ShowFormToolTips()
        {
            tltpLyricsEditor.SetToolTip(btnRefresh, "Refresh playlists");
            tltpLyricsEditor.SetToolTip(btnPreview, "Play this track");
            tltpLyricsEditor.SetToolTip(btnReturn, "Continue previous Playing Now");
            tltpLyricsEditor.SetToolTip(btnNext, "Move to next track and save changes");
            tltpLyricsEditor.SetToolTip(btnPrevious, "Move to previous track and save changes");
            tltpLyricsEditor.SetToolTip(btnNextNoSave, "Move to next track and discard changes");
            tltpLyricsEditor.SetToolTip(btnPrevNoSave, "Move to previous track and discard changes");
            tltpLyricsEditor.SetToolTip(btnCopyArtist, "Copy current track Artist to clipboard");
            tltpLyricsEditor.SetToolTip(btnCopyName, "Copy current track Name to clipboard");
            tltpLyricsEditor.SetToolTip(btnCopyAlbum, "Copy current track Album to clipboard");
            tltpLyricsEditor.SetToolTip(btnCopyArtistName, "Copy current track Artist and Name to clipboard");
            tltpLyricsEditor.SetToolTip(btnSearch, "Search for this track on the currently selected search site.\n\nRight click to choose search site");
            tltpLyricsEditor.SetToolTip(btnOptions, "Change options");
        }

        #endregion

        #region Select Source

        private void LoadPlaylists(ref SkinComboBox playlistsComboBox)
        {
            /*
             * Method gets a list of playlists from Media Center and populates a combobox
             * with there names. It adds Playing Now manually as the first item in the list.
             * 
             * Takes a reference to a combobox.
             * Returns nothing.
             */

            //MessageBox.Show("DEBUG: Entering LoadPlaylists");

            lblStatus.Text = "Loading playlists...";

            //Some Media Center references we'll need to use in this method
            IMJPlaylistsAutomation playlistsReference = mediaCenterReference.GetPlaylists();
            IMJPlaylistAutomation playlistReference;
            playlistsArray = new Playlist[playlistsReference.GetNumberPlaylists()];

            for (int i = 0; i < playlistsReference.GetNumberPlaylists(); i++)
            {
                playlistReference = playlistsReference.GetPlaylist(i);
                playlistsArray[i] = new Playlist();
                playlistsArray[i].Name = playlistReference.Name;
                playlistsArray[i].Index = i;
            }

            Array.Sort(playlistsArray);

            //Disables repaints of the combobox while items are added to help maintain performance
            playlistsComboBox.BeginUpdate();

            playlistsComboBox.Items.Clear();

            //Add Playing Now manually since it won't be returned with the rest of the list of playlists
            playlistsComboBox.Items.Add("Playing Now");
            for (int i = 0; i < playlistsReference.GetNumberPlaylists(); i++)
            {
                //Add the playlist to the combobox
                playlistsComboBox.Items.Add(playlistsArray[i].Name);

                /*
                 * From here on out, the index # assigned to the playlist by the combobox will be one higher
                 * than the actual array index of the playlist. This is due to adding Playing Now
                 * manually to the combobox and giving it the index of '0'
                 */
            }

            //Enable painting of the combobox so the items will actually display
            playlistsComboBox.EndUpdate();

            lblStatus.Text = "";

            //MessageBox.Show("DEBUG: Leaving LoadPlaylists");
        }

        private void cboPlaylists_SelectedIndexChanged(object sender, EventArgs e)
        {
            /*
             * Event handler that's called when a playlist is selected from the Playlist combobox.
             * Adds all of the files in the selected playlist to the global IMJFilesAutomation reference
             * then calls PopulateList to add them all to the ListView.
             */

            int fileCount;

            //MessageBox.Show("DEBUG: Entering cboPlaylists_SelectedIndexChanged");

            fileCount = GetList(cboPlaylists);

            if (_remember)
            {
                ModifyRegistry leRegistry = new ModifyRegistry();
                leRegistry.SubKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

                leRegistry.Write("LastPlaylist", cboPlaylists.SelectedItem.ToString());
            }

            lastPlaylist = cboPlaylists.SelectedItem.ToString();

            filesReference = SortFiles(filesReference, sortedColumn, sortedAscending);

            //Call PopulateList to add the list of files to our ListView
            PopulateList(filesReference, ref lstvFileList);
            //Now we call UpdateGroupFileListCount and pass it FileCount
            //so it can update the file count on the GroupBox
            UpdateGroupFileListCount(ref grpFileList, fileCount);

            SetButtons(lstvFileList);

            if (lstvFileList.Items.Count == 0)
                //If there aren't any files to select then we'll have to clear all the fields on the form
                ClearFields();

            //MessageBox.Show("DEBUG: Leaving cboPlaylists_SelectedIndexChanged");
        }

        private int GetList(ComboBox playlistComboBox)
        {
            //Some Media Center references we'll need to use in this function
            IMJCurPlaylistAutomation playingNow;
            IMJPlaylistsAutomation playlists;
            IMJPlaylistAutomation playlist;
            IMJFileAutomation file;

            lblStatus.Text = "Getting file list...";

            if (fileReference != null)
                UpdateFile(ref fileReference);

            //Variable to track how many files are loaded from the selected playlist
            int fileCount = 0;

            //Make sure our IMJFilesAutomation isn't currently referencing anything
            filesReference = null;

            //Since Playing Now isn't treated the same as other playlists by Media Center we need to
            //handle it differently then we would the others
            if (playlistComboBox.SelectedIndex == 0)
            {
                //Get the current contents of Playing Now
                playingNow = mediaCenterReference.GetCurPlaylist();

                //Get an empty IMJFilesAutomation reference to store all of our file references in
                try
                {
                    filesReference = mediaCenterReference.CreateFiles();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.ToString() + "\n\nIf you're tired of seeing this message, please ask J.River" +
                        "\nto correct the bug in their CreateFiles() routine.", "Stupid Media Center bug");
                }

                //Update our FileCount variable
                fileCount = playingNow.GetNumberFiles();

                //Run through Playing Now
                for (int i = 0; i < playingNow.GetNumberFiles(); i++)
                {
                    //Get each file
                    file = playingNow.GetFile(i);
                    //And add it to our IMJFilesAutomation reference
                    filesReference.AddFile(file.Filename);
                }
            }
            //All other playlists have a more direct way of populating an IMJFilesAutomation reference
            else
            {
                playlists = mediaCenterReference.GetPlaylists();
                //First get a reference to the playlist
                playlist = playlists.GetPlaylist(playlistsArray[(playlistComboBox.SelectedIndex - 1)].Index);
                //Then copy all of the files in it to our IMJFilesAutomation reference
                filesReference = playlist.GetFiles();
                //Update our FileCount variable
                fileCount = filesReference.GetNumberFiles();
            }

            if (_filterImages || _filterVideo || _filterUpdated)
                lblStatus.Text = "Filtering...";
            if (_filterImages)
                filesReference.Filter("-[Media Type]=[Image]");
            if (_filterVideo)
                filesReference.Filter("-[Media Type]=[Video]");
            if (_filterUpdated && _saveStatus)
                filesReference.Filter("[LTEStatus]=[]");

            lblStatus.Text = "";

            return fileCount;
        }

        private IMJFilesAutomation SortFiles(IMJFilesAutomation files, int column, bool asc)
        {
            lblStatus.Text = "Sorting file list...";

            if (column == 0)
            {
                if (asc)
                    files = SortByArtistAsc(files);
                else
                    files = SortByArtistDes(files);
            }
            else
            {
                if (asc)
                    files = SortByNameAsc(files);
                else
                    files = SortByNameDes(files);
            }

            lblStatus.Text = "";

            return files;
        }

        private void PopulateList(IMJFilesAutomation files, ref ListView list)
        {
            /*
             * Method that adds a list of files stored in an IMJFilesAutomation and populates a
             * ListView with their Artist and Name information.
             * 
             * Takes an IMJFilesAutomation object and a reference to a ListView.
             * Returns nothing.
             * 
             * Note - This method calls the AddFile method to actually add files to the ListView.
             * If PopulateList is to be used in another plugin, AddFile needs to be written to handle
             * the actual file addition in order to assure it's added the way it should be for your
             * particular needs.
             */

            //MessageBox.Show("DEBUG: Entering PopulateList");

            lblStatus.Text = "Populating file list...";
            
            //An IMJFileAutomation reference that we'll use while populating the ListView
            IMJFileAutomation file;

            //Clear out all of the old files in the ListView
            list.Items.Clear();
            fileSelected = false;
            
            //Step through the files in the chosen playlist
            for (int i = 0; i < filesReference.GetNumberFiles(); i++)
            {
                //Get the next file
                file = files.GetFile(i);
                //Call AddFile to actually add the file to the ListView because it contains the code
                //that actually understands the methodology we want to use to add files to the ListView
                AddFile(file, ref lstvFileList);
            }

            //MessageBox.Show("DEBUG: List Contains: " + list.Items.Count);
            //MessageBox.Show("DEBUG: Index 0: " + list.Items[0].Text);
            if (list.Items.Count > 0)
            {
                selectedFileIndex = 0;
                list.Items[0].Selected = true;
                list.SelectedItems[0].EnsureVisible();
            }

            lblStatus.Text = "";

            //MessageBox.Show("DEBUG: Leaving PopulateList");
        }

        private void AddFile(IMJFileAutomation file, ref ListView list)
        {
            //MessageBox.Show("DEBUG: Entering AddFile");

            /*
             * Method that adds a file to a ListView.
             * 
             * Takes a reference to a ListView and an IMJFileAutomation object.
             * Returns nothing.
             */

            //Add the file to the ListView, calling GetColor for each file to determine
            //which color to render it in

            list.Items.Add(MakeListItem(file));

            //MessageBox.Show("DEBUG: Leaving AddFile");
        }

        private ListViewItem MakeListItem(IMJFileAutomation file)
        {
            /*
             * Takes an IMJFileAutomation object.
             * Returns the row that shows it in the file list.
             */

            Color useColor = new Color();
            useColor = GetColor(file);

            ListViewItem listViewItem1;
            ListViewItem.ListViewSubItem listViewSubItem1;

            if (lstvFileList.Columns[0].Text == "Artist")
            {
                listViewItem1 = new ListViewItem(new string[] { file.Artist }, -1, useColor, Color.Empty, null);
                listViewSubItem1 = new ListViewItem.ListViewSubItem(listViewItem1, file.Name, useColor, Color.Empty, null);
            }
            else
            {
                listViewItem1 = new ListViewItem(new string[] { file.Name }, -1, useColor, Color.Empty, null);
                listViewSubItem1 = new ListViewItem.ListViewSubItem(listViewItem1, file.Artist, useColor, Color.Empty, null);
            }

            string fileAlbum;

            if (file.Album == "")
                fileAlbum = "<unknown album>";
            else
                fileAlbum = file.Album;

            string filePath;
            string driveLetter;

            filePath = file.GetAvailableFilename();
            driveLetter = filePath.Substring(0, 1);
            driveLetter = driveLetter.ToUpper();
            filePath.Remove(0, 1);
            filePath.Insert(0, driveLetter);

            if (_showToolTips)
            {
                listViewItem1.ToolTipText = file.Name + " (" + file.GetFormattedDuration() + ")" +
                    "\n" + file.Artist + " - " + fileAlbum +
                    "\n" + file.Filetype.ToUpper() + " - " + file.Bitrate + " kbps - " + file.GetFormattedFileSize() +
                    "\n" + filePath;
            }

            listViewItem1.SubItems.Add(listViewSubItem1);

            return listViewItem1;
        }

        private IMJFileAutomation GetFile(IMJFilesAutomation files, int fileIndex)
        {
            /*
             * Takes an IMJFilesAutomation object and a file index.
             * Returns an IMJFileAutomation object.
             */

            //MessageBox.Show("DEBUG: GetFile");

            //MessageBox.Show("DEBUG: Leaving GetFile");            
            return files.GetFile(fileIndex);
        }

        private Color GetColor(IMJFileAutomation file)
        {
            /*
             * Method that determines which color to render a file in inside a ListView based
             * on criteria set elsewhere in the plugin's options.
             * 
             * Takes an IMJFileAutomation object.
             * Returns a Color.
             */

            //MessageBox.Show("DEBUG: Entering GetColor");

            //First determine if we're even using different colors
            if (_useColors == false)
            {
                //If not, just return black.
                //MessageBox.Show("DEBUG: Leaving GetColor: Returning Color.Black");
                return Color.Black;
            }
            else
            {
                //Define a new Color
                //Color useColor = new Color();

                //Now determine if File has lyrics
                if (file.Lyrics != "")
                {
                    //It does so now we have to determine if we're also saving the Updated Status
                    if (_saveStatus)
                    {
                        //We are, so now we have to determine if the LTEStatus field has text in it
                        //indicating that it's been updated by Lyrics Editor in the past
                        if (file.Get("LTEStatus", false) != "")
                        {
                            //It has so use the updatedLyricsColor to differentiate it from other files
                            //MessageBox.Show("DEBUG: Leaving GetColor: Returning updatedLyricsColor (1)");
                            return _updatedLyricsColor;
                        }
                        else
                        {
                            //It hasn't so it just gets the standard hasLyricsColor
                            //MessageBox.Show("DEBUG: Leaving GetColor: Returning hasLyricsColor (1)");
                            return _hasLyricsColor;
                        }
                    }
                    else
                    {
                        //We're not saving the Updated Status so just use the standard hasLyricsColor
                        //MessageBox.Show("DEBUG: Leaving GetColor: Returning hasLyricsColor (2)");
                        return _hasLyricsColor;
                    }
                }
                else
                {
                    //No lyrics so now determine if we're saving the Updated Status
                    if (_saveStatus)
                    {
                        //We are, so now we have to determine if the LTEStatus field has text in it
                        //indicating that it's been updated by Lyrics Editor in the past
                        if (file.Get("LTEStatus", false) != "")
                        {
                            //It has so use the updatedLyricsColor to differentiate it from other files
                            //MessageBox.Show("DEBUG: Leaving GetColor: Returning updatedLyricsColor (2)");
                            return _updatedLyricsColor;
                        }
                        else
                        {
                            //It hasn't so it just gets the standard noLyricsColor
                            //MessageBox.Show("DEBUG: Leaving GetColor: Returning noLyricsColor (1)");
                            return _noLyricsColor;
                        }
                    }
                    else
                    {
                        //We're not saving the Updated Status so just use the standard noLyricsColor
                        //MessageBox.Show("DEBUG: Leaving GetColor: Returning noLyricsColor (2)");
                        return _noLyricsColor;
                    }
                }
            }
        }

        private void UpdateGroupFileListCount(ref GroupBox group, int numberFiles)
        {
            /*
             * Method that sets the text of a GroupBox to indicate how many files are listed
             * in a ListView or ListBox that resides within the GroupBox.
             * 
             * Takes a reference to a GroupBox and an integer representing the number of files.
             * Returns nothing.
             */

            //MessageBox.Show("DEBUG: Entering UpdateGroupFileListCount");

            //A string variable that we'll use to format the word "file" correctly depending on
            //whether or not there are more than file in the list
            string fileOrFiles = "";

            //Test for the number of files and format the string appropriately
            if (numberFiles == 1)
                fileOrFiles = "file";
            else
                fileOrFiles = "files";

            //Update the text for the group box so the user can see a count of the number of files
            group.Text = "File List (" + numberFiles.ToString() + " " + fileOrFiles + ")";

            //MessageBox.Show("DEBUG: Leaving UpdateGroupFileListCount");
        }

        private void PopulateFields(IMJFileAutomation file)
        {
            /*
             * Method that populates all of the controls in our plugin with the
             * proper information.
             * 
             * Takes an IMJFileAutomation object.
             * Returns nothing.
             */

            //MessageBox.Show("DEBUG: Entering PopulateFields");

            //Define a string that'll contain the Artist and Name of the file
            //This will be used on the btnCopyArtistName button
            string artistNameString = file.Artist + " - \r\n" + file.Name;
            //If there are any "&" characters in the Artist or Name field, they'll need to
            //be replaced with "&&" in order to show up properly on the button
            artistNameString = artistNameString.Replace("&", "&&");

            opening = true;

            //Now let's fill in the textbox controls on the form with the field data
            txtArtist.Text = file.Artist;
            tltpLyricsEditor.SetToolTip(txtArtist, txtArtist.Text);

            txtAlbum.Text = file.Album;
            tltpLyricsEditor.SetToolTip(txtAlbum, txtAlbum.Text);

            txtName.Text = file.Name;
            tltpLyricsEditor.SetToolTip(txtName, txtName.Text);

            ShowLyrics(file);

            opening = false;

            txtCustom1.Text = file.Get(_custom1, true);
            tltpLyricsEditor.SetToolTip(txtCustom1, txtCustom1.Text);
            txtCustom2.Text = file.Get(_custom2, true);
            tltpLyricsEditor.SetToolTip(txtCustom2, txtCustom2.Text);
            txtCustom3.Text = file.Get(_custom3, true);
            tltpLyricsEditor.SetToolTip(txtCustom3, txtCustom3.Text);
            txtCustom4.Text = file.Get(_custom4, true);
            tltpLyricsEditor.SetToolTip(txtCustom4, txtCustom4.Text);
            txtCustom5.Text = file.Get(_custom5, true);
            tltpLyricsEditor.SetToolTip(txtCustom5, txtCustom5.Text);
            txtCustom6.Text = file.Get(_custom6, true);
            tltpLyricsEditor.SetToolTip(txtCustom6, txtCustom6.Text);

            strRating.Stars = file.Rating;

            //Now give btnCopyArtistName it's text
            btnCopyArtistName.Text = artistNameString;

            if (file.Get("LTEStatus", true) != "")
            {
                string updatedOn = file.Get("LTEStatus", true).Replace("Lyrics Updated on ", "");
                lblLastUpdated.Text = "Last updated: " + updatedOn;
            }
            else
                lblLastUpdated.Text = "Last updated: Never";

            BeginUndoBuffer(txtLyricsEditor.Text, btnUndo, btnRedo);

            //MessageBox.Show("DEBUG: Leaving PopulateFields");
        }

        private void ShowLyrics(IMJFileAutomation file)
        {
            //A text box only shows Windows' own line breaks, and files can have any kind
            txtLyricsEditor.Text = FixLineFeeds(file.Lyrics);
            fixLineBreaks = false;
        }

        private bool LyricsChanged(IMJFileAutomation file)
        {
            //Other kinds of line breaks in the file aren't a change, unless the user asked to fix them
            string lyrics = file.Lyrics ?? "";
            return (fixLineBreaks ? lyrics : FixLineFeeds(lyrics)) != txtLyricsEditor.Text;
        }

        private void ClearFields()
        {
            /*
             * Method that clears all the form controls of any text relating to a file.
             * 
             * Takes nothing.
             * Returns nothing.
             */

            //MessageBox.Show("DEBUG: ClearFields");

            //Clear out all of the form controls
            txtArtist.Text = "";
            txtAlbum.Text = "";
            txtName.Text = "";
            txtLyricsEditor.Text = "";
            btnCopyArtistName.Text = "";
            fixLineBreaks = false;

            txtCustom1.Text = "";
            txtCustom2.Text = "";
            txtCustom3.Text = "";
            txtCustom4.Text = "";
            txtCustom5.Text = "";
            txtCustom6.Text = "";

            lblLastUpdated.Text = "Last updated: ";

            strRating.Stars = 0;

            BeginUndoBuffer(txtLyricsEditor.Text, btnUndo, btnRedo);

            //MessageBox.Show("DEBUG: Leaving ClearFields");
        }
        
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            /*
             * Method that refreshes all the filelist in case the selected playlist
             * was updated outside of the plugin - this button could potentially go
             * away if Media Center would broadcast events when things like files or
             * playlists changed.
             * 
             * Takes nothing.
             * Returns nothing.
             */

            //MessageBox.Show("DEBUG: btnRefresh_Click");

            //Pretty simple. It just fires off the same event that gets called when the
            //user chooses something in the playlist combobox
            //cboPlaylists_SelectedIndexChanged(sender, e);

            LoadPlaylists(ref cboPlaylists);
            if (cboPlaylists.Items.Contains(lastPlaylist))
                cboPlaylists.SelectedItem = lastPlaylist;
            else
                cboPlaylists.SelectedItem = "Playing Now";

            //MessageBox.Show("DEBUG: Leaving btnRefresh_Click");
        }

        #endregion

        #region File List

        private void lstvFileList_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            ModifyRegistry leRegistry = new ModifyRegistry();
            leRegistry.SubKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

            if (e.Column == 0)
            {
                sortedColumn = 0;
                if (sortedAscending)
                    sortedAscending = false;
                else
                    sortedAscending = true;
            }
            else
            {
                sortedColumn = 1;
                if (sortedAscending)
                    sortedAscending = false;
                else
                    sortedAscending = true;
            }

            filesReference = SortFiles(filesReference, sortedColumn, sortedAscending);

            PopulateList(filesReference, ref lstvFileList);

            leRegistry.Write("SortColumn", e.Column.ToString());
            leRegistry.Write("SortOrder", sortedAscending.ToString());
        }

        private IMJFilesAutomation SortByArtistAsc(IMJFilesAutomation files)
        {
            MCFileA[] filesArray = new MCFileA[files.GetNumberFiles()];
            IMJFileAutomation file;
            IMJFilesAutomation newFiles;

            for (int i = 0; i < files.GetNumberFiles(); i++)
            {
                file = files.GetFile(i);
                filesArray[i] = new MCFileA();
                filesArray[i].Artist = file.Artist;
                filesArray[i].Name = file.Name;
                filesArray[i].Filename = file.Filename;
            }

            Array.Sort(filesArray);

            ArrayList myarray = new ArrayList();

            try
            {
                newFiles = mediaCenterReference.CreateFiles();

                for (int i = 0; i < files.GetNumberFiles(); i++)
                {
                    newFiles.AddFile(filesArray[i].Filename);
                }

                return newFiles;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.ToString() + "\n\nIf you're tired of seeing this message, please ask J.River" +
                    "\nto correct the bug in their CreateFiles() routine.", "Stupid Media Center bug");

                return null;
            }
        }

        private IMJFilesAutomation SortByArtistDes(IMJFilesAutomation files)
        {
            MCFileA[] filesArray = new MCFileA[files.GetNumberFiles()];
            IMJFileAutomation file;
            IMJFilesAutomation newFiles;

            for (int i = 0; i < files.GetNumberFiles(); i++)
            {
                file = files.GetFile(i);
                filesArray[i] = new MCFileA();
                filesArray[i].Artist = file.Artist;
                filesArray[i].Name = file.Name;
                filesArray[i].Filename = file.Filename;
            }

            Array.Sort(filesArray);

            ArrayList myarray = new ArrayList();

            try
            {
                newFiles = mediaCenterReference.CreateFiles();

                for (int i = files.GetNumberFiles() - 1; i >= 0; i--)
                {
                    newFiles.AddFile(filesArray[i].Filename);
                }

                return newFiles;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.ToString() + "\n\nIf you're tired of seeing this message, please ask J.River" +
                    "\nto correct the bug in their CreateFiles() routine.", "Stupid Media Center bug");

                return null;
            }
        }

        private IMJFilesAutomation SortByNameAsc(IMJFilesAutomation files)
        {
            MCFileN[] filesArray = new MCFileN[files.GetNumberFiles()];
            IMJFileAutomation file;
            IMJFilesAutomation newFiles;

            for (int i = 0; i < files.GetNumberFiles(); i++)
            {
                file = files.GetFile(i);
                filesArray[i] = new MCFileN();
                filesArray[i].Artist = file.Artist;
                filesArray[i].Name = file.Name;
                filesArray[i].Filename = file.Filename;
            }

            Array.Sort(filesArray);

            try
            {
                newFiles = mediaCenterReference.CreateFiles();

                for (int i = 0; i < files.GetNumberFiles(); i++)
                {
                    newFiles.AddFile(filesArray[i].Filename);
                }

                return newFiles;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.ToString() + "\n\nIf you're tired of seeing this message, please ask J.River" +
                    "\nto correct the bug in their CreateFiles() routine.", "Stupid Media Center bug");

                return null;
            }
        }

        private IMJFilesAutomation SortByNameDes(IMJFilesAutomation files)
        {
            MCFileN[] filesArray = new MCFileN[files.GetNumberFiles()];
            IMJFileAutomation file;
            IMJFilesAutomation newFiles;

            for (int i = 0; i < files.GetNumberFiles(); i++)
            {
                file = files.GetFile(i);
                filesArray[i] = new MCFileN();
                filesArray[i].Artist = file.Artist;
                filesArray[i].Name = file.Name;
                filesArray[i].Filename = file.Filename;
            }

            Array.Sort(filesArray);

            try
            {
                newFiles = mediaCenterReference.CreateFiles();

                for (int i = files.GetNumberFiles() - 1; i >= 0; i--)
                {
                    newFiles.AddFile(filesArray[i].Filename);
                }

                return newFiles;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.ToString() + "\n\nIf you're tired of seeing this message, please ask J.River" +
                    "\nto correct the bug in their CreateFiles() routine.", "Stupid Media Center bug");

                return null;
            }
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            /*
             * Event handler that stores the contents and current state of Playing Now,
             * then plays the selected song so the user can determine if the lyrics being
             * displayed are correct.
             * 
             * Takes nothing.
             * Returns nothing.
             */

            //MessageBox.Show("DEBUG: btn_Preview_Click");

            //First make sure that something is actually selected
            if (lstvFileList.SelectedItems.Count > 0)
            {
                //Create a playback reference
                IMJPlaybackAutomation playback = mediaCenterReference.GetPlayback();
                //Create a file reference
                IMJFileAutomation file;
                //Create a reference to Playing Now
                IMJCurPlaylistAutomation playingNow;

                //Store the current playback state
                switch (playback.State)
                {
                    case MJPlaybackStates.PLAYSTATE_STOPPED:
                        previousPlaybackState = 0;
                        break;
                    case MJPlaybackStates.PLAYSTATE_PLAYING:
                        previousPlaybackState = 1;
                        break;
                    case MJPlaybackStates.PLAYSTATE_PAUSED:
                        previousPlaybackState = 2;
                        break;
                    default:
                        previousPlaybackState = 1;
                        break;
                }
                        
                //Get the current Playing Now contents
                playingNow = mediaCenterReference.GetCurPlaylist();

                //Get an IMJFilesAutomation instance for previousPN
                previousPlayingNow = mediaCenterReference.CreateFiles();

                //Step through PlayingNow and copy each file to previousPN
                for (int i = 0; i < playingNow.GetNumberFiles(); i++)
                {
                    file = playingNow.GetFile(i);
                    previousPlayingNow.AddFile(file.Filename);
                }

                previousSongIndex = playingNow.Position;
                previousSongPosition = playback.Position;

                playingNow.RemoveAllFiles();
                playingNow.AddFile(filesReference.GetFile(lstvFileList.SelectedIndices[0]).Filename, 0);
                playingNow.Position = 0;
                playback.Play();
                previewing = true;

                btnPreview.Enabled = false;
                if (previousPlayingNow.GetNumberFiles() > 0)
                    btnReturn.Enabled = true;
            }
            else
                MessageBox.Show("Nothing selected to preview.");
            //MessageBox.Show("DEBUG: Leaving btn_Preview_Click");
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("DEBUG: btnReturn_Click");
            IMJFileAutomation file;
            IMJCurPlaylistAutomation playingNow = mediaCenterReference.GetCurPlaylist();
            IMJPlaybackAutomation playback = mediaCenterReference.GetPlayback();

            playingNow.RemoveAllFiles();

            previewing = false;

            for (int i = 0; i < previousPlayingNow.GetNumberFiles(); i++)
            {
                file = previousPlayingNow.GetFile(i);
                playingNow.AddFile(file.Filename, i);
            }
            playingNow.Position = previousSongIndex;
            
            switch (previousPlaybackState)
            {
                case 0:
                    break;
                case 1:
                    playback.Play();
                    playback.Position = previousSongPosition;
                    break;
                case 2:
                    playback.Play();
                    playback.Position = previousSongPosition;
                    playback.Pause();
                    break;
            }

            btnPreview.Enabled = true;
            btnReturn.Enabled = false;
            //MessageBox.Show("DEBUG: Leaving btnReturn_Click");
        }

        private void RepaintFile(ref ListView list, IMJFileAutomation file, int fileIndex)
        {
            //MessageBox.Show("DEBUG: Entering RepaintFile");

            if (fileIndex < 0 || fileIndex >= list.Items.Count)
                return;

            //Change the row where it is. Taking it out and putting it back changes the selection,
            //which calls this again, and never finishes if the list is being cleared.
            ListViewItem row = list.Items[fileIndex];
            ListViewItem updated = MakeListItem(file);
            for (int i = 0; i < updated.SubItems.Count; i++)
            {
                row.SubItems[i].Text = updated.SubItems[i].Text;
                row.SubItems[i].ForeColor = updated.SubItems[i].ForeColor;
            }
            row.ToolTipText = updated.ToolTipText;
            list.Invalidate();

            //MessageBox.Show("DEBUG: Leaving RepaintFile");
        }

        #region ListView Columns

        private void lstvFileList_ColumnWidthChanged(object sender, ColumnWidthChangedEventArgs e)
        {
            //MessageBox.Show("DEBUG: Entering lstvFileList_ColumnWidthChanged");

            if (timerTicks >= 5)
            {
                ModifyRegistry leRegistry = new ModifyRegistry();
                leRegistry.SubKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

                leRegistry.Write("NameColumnWidth", this.nameColumn.Width.ToString());
                leRegistry.Write("ArtistColumnWidth", this.artistColumn.Width.ToString());
            }

            //MessageBox.Show("DEBUG: Leaving lstvFileList_ColumnWidthChanged");
        }

        private void lstvFileList_ColumnReordered(object sender, ColumnReorderedEventArgs e)
        {
            //MessageBox.Show("DEBUG: Entering lstvFileList_ColumnReordered");

            if (timerTicks >= 5)
            {
                if (artistPosition == 0)
                {
                    artistPosition = 1;
                    namePosition = 0;
                }
                else
                {
                    artistPosition = 0;
                    namePosition = 1;
                }

                ModifyRegistry leRegistry = new ModifyRegistry();
                leRegistry.SubKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

                leRegistry.Write("ArtistColumnPosition", artistPosition.ToString());
                leRegistry.Write("NameColumnPosition", namePosition.ToString());

                //MessageBox.Show("DEBUG: Leaving lstvFileList_ColumnReordered");
            }
        }

        #endregion

        #endregion

        #region Fields

        private void txtArtist_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (fileReference.Artist != txtArtist.Text && DoPrompt())
                {
                    fileReference.Artist = txtArtist.Text;
                    if (lstvFileList.SelectedItems.Count > 0)
                    {
                        int selectedFileIndex = lstvFileList.SelectedIndices[0];
                        RepaintFile(ref lstvFileList, fileReference, selectedFileIndex);
                        lstvFileList.Items[selectedFileIndex].Selected = true;
                    }
                    else
                        PopulateList(filesReference, ref lstvFileList);
                }
                    
                e.Handled = true;
            }
        }

        private void txtName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (fileReference.Name != txtName.Text && DoPrompt())
                {
                    fileReference.Name = txtName.Text;
                    if (lstvFileList.SelectedItems.Count > 0)
                    {
                        int selectedFileIndex = lstvFileList.SelectedIndices[0];
                        RepaintFile(ref lstvFileList, fileReference, selectedFileIndex);
                        lstvFileList.Items[selectedFileIndex].Selected = true;
                    }
                    else
                        PopulateList(filesReference, ref lstvFileList);
                }
                    
                e.Handled = true;
            }
        }

        private void txtAlbum_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (fileReference.Album != txtAlbum.Text && DoPrompt())
                {
                    fileReference.Album = txtAlbum.Text;
                    if (lstvFileList.SelectedItems.Count > 0)
                    {
                        int selectedFileIndex = lstvFileList.SelectedIndices[0];
                        RepaintFile(ref lstvFileList, fileReference, selectedFileIndex);
                        lstvFileList.Items[selectedFileIndex].Selected = true;
                    }
                    else
                        PopulateList(filesReference, ref lstvFileList);
                }
                    
                e.Handled = true;
            }
        }

        private void txtCustom1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                 UpdateCustom1();
                 e.Handled = true;
            }
        }

        private void UpdateCustom1()
        {
            if (fileReference.Get(lblCustom1.Text, true) != txtCustom1.Text && DoPrompt())
                if (lblCustom1.Text != "Date")
                    fileReference.Set(lblCustom1.Text, txtCustom1.Text);
                else
                    SetDate(ref txtCustom1);
        }

        private void txtCustom2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                UpdateCustom2();
                e.Handled = true;
            }
        }

        private void UpdateCustom2()
        {
            if (fileReference.Get(lblCustom2.Text, true) != txtCustom2.Text && DoPrompt())
                if (lblCustom2.Text != "Date")
                    fileReference.Set(lblCustom2.Text, txtCustom2.Text);
                else
                    SetDate(ref txtCustom2);
        }

        private void txtCustom3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                UpdateCustom3();
                e.Handled = true;
            }
        }

        private void UpdateCustom3()
        {
            if (fileReference.Get(lblCustom3.Text, true) != txtCustom3.Text && DoPrompt())
                if (lblCustom3.Text != "Date")
                    fileReference.Set(lblCustom3.Text, txtCustom3.Text);
                else
                    SetDate(ref txtCustom3);
        }

        private void txtCustom4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                UpdateCustom4();
                e.Handled = true;
            }
        }

        private void UpdateCustom4()
        {
            if (fileReference.Get(lblCustom4.Text, true) != txtCustom4.Text && DoPrompt())
                if (lblCustom4.Text != "Date")
                    fileReference.Set(lblCustom4.Text, txtCustom4.Text);
                else
                    SetDate(ref txtCustom4);
        }

        private void txtCustom5_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                UpdateCustom5();
                e.Handled = true;
            }
        }

        private void UpdateCustom5()
        {
            if (fileReference.Get(lblCustom5.Text, true) != txtCustom5.Text && DoPrompt())
                if (lblCustom5.Text != "Date")
                    fileReference.Set(lblCustom5.Text, txtCustom5.Text);
                else
                    SetDate(ref txtCustom5);
        }

        private void txtCustom6_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                UpdateCustom6();
                e.Handled = true;
            }
        }

        private void UpdateCustom6()
        {
            if (fileReference.Get(lblCustom6.Text, true) != txtCustom6.Text && DoPrompt())
                if (lblCustom6.Text != "Date")
                    fileReference.Set(lblCustom6.Text, txtCustom6.Text);
                else
                    SetDate(ref txtCustom6);            
        }

        private void SetDate(ref TextBox dateTextBox)
        {
            DateTime myDate = new DateTime();

            if (ParseDate(dateTextBox.Text, ref myDate) == 1)
            {
                fileReference.Set("Date", DMYToExcelSerialDate(myDate.Day, myDate.Month, myDate.Year).ToString());
            }
            else
            {
                dateTextBox.Text = "";
                fileReference.Set("Date", "");
            }
        }

        #endregion

        #region Lyrics Editor

        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("DEBUG: btnSelectAll_Click");

            txtLyricsEditor.Focus();
            txtLyricsEditor.SelectAll();

            if (txtLyricsEditor.SelectionLength > 0)
                btnCopy.Enabled = true;
            else
                btnCopy.Enabled = false;

            //MessageBox.Show("DEBUG: Leaving btnSelectAll_Click");
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("DEBUG: btnCopy_Click");

            txtLyricsEditor.Copy();

            btnPaste.Enabled = Clipboard.ContainsText();

            //MessageBox.Show("DEBUG: Leaving btnCopy_Click");
        }

        private void btnPaste_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("DEBUG: btnPaste_Click");

            curAction = "Paste";
            txtLyricsEditor.Paste();

            btnCopy.Enabled = (txtLyricsEditor.SelectionLength > 0);
            
            //MessageBox.Show("DEBUG: Leaving btnPaste_Click");
        }

        private void btnClear_ButtonClick(object sender, EventArgs e)
        {
            //MessageBox.Show("DEBUG: btnClear_Click");

            if (btnClear.ButtonSelected)
            {
                curAction = "Clear";
                if (txtLyricsEditor.SelectionLength > 0)
                    txtLyricsEditor.SelectedText = "";
                else
                    txtLyricsEditor.Clear();
            }

            //MessageBox.Show("DEBUG: Leaving btnClear_Click");
        }

        private void mnuClearFile_Click(object sender, EventArgs e)
        {
            curAction = "Clear";
            if (txtLyricsEditor.SelectionLength > 0)
                txtLyricsEditor.SelectedText = "";
            else
                txtLyricsEditor.Clear();
        }

        private void mnuClearAll_Click(object sender, EventArgs e)
        {
            IMJFileAutomation file;
            string fileorFiles;

            if (filesReference.GetNumberFiles() == 1)
                fileorFiles = " file ";
            else
                fileorFiles = " files ";

            if (MessageBox.Show("This will clear the Lyrics field for " +
                filesReference.GetNumberFiles().ToString() + fileorFiles +
                "to " + _instrumental + "\n\nAre you sure?", "Clear Lyrics?", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
            {
                //BatchProgress frmBatch = new BatchProgress();

                //frmBatch.totalProgressMaximum = filesReference.GetNumberFiles();
                //frmBatch.totalProgressCurrent = 0;
                //frmBatch.Show();

                lblStatus.Text = "Clearing...";

                prgTotalProgress.Maximum = filesReference.GetNumberFiles();
                prgTotalProgress.Value = 0;
                prgTotalProgress.Visible = true;

                for (int i = 0; i < filesReference.GetNumberFiles(); i++)
                {
                    file = filesReference.GetFile(i);

                    if (_saveStatus)
                    {
                        string oldLyrics = file.Lyrics;
                        file.Lyrics = "";
                        if (file.Lyrics != oldLyrics)
                        {
                            file.Set("LTEStatus", "Lyrics Updated on " + System.DateTime.Now.ToString());
                        }
                    }
                    else
                        file.Lyrics = "";

                    //frmBatch.totalProgressCurrent += 1;
                    prgTotalProgress.Value += 1;
                }

                prgTotalProgress.Visible = false;
                lblStatus.Text = "";

                //frmBatch.Close();

                if (lstvFileList.SelectedItems.Count > 0)
                {
                    selectedFileIndex = lstvFileList.SelectedIndices[0];
                    PopulateList(filesReference, ref lstvFileList);
                    lstvFileList.Items[selectedFileIndex].Selected = true;
                }
                else
                    PopulateList(filesReference, ref lstvFileList);
            }
        }

        private void btnReloadLyrics_Click(object sender, EventArgs e)
        {
            curAction = "Reload";
            ShowLyrics(fileReference);
        }

        private void ctxtLyricsEdit_Opening(object sender, CancelEventArgs e)
        {
            undoToolStripMenuItem.Enabled = btnUndo.Enabled;
            redoToolStripMenuItem.Enabled = btnRedo.Enabled;
            cutToolStripMenuItem.Enabled = btnCut.Enabled;
            copyToolStripMenuItem.Enabled = btnCopy.Enabled;
            pasteToolStripMenuItem.Enabled = btnPaste.Enabled;
            deleteToolStripMenuItem.Enabled = btnClear.Enabled;
            selectAllToolStripMenuItem.Enabled = btnSelectAll.Enabled;
            alwaysCapitalizeThisToolStripMenuItem.Enabled = btnCopy.Enabled;
        }

        private void undoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Undo(txtLyricsEditor, btnUndo, btnRedo);
        }

        private void redoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Redo(txtLyricsEditor, btnUndo, btnRedo);
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtLyricsEditor.Copy();

            btnPaste.Enabled = Clipboard.ContainsText();
        }

        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtLyricsEditor.Cut();

            btnPaste.Enabled = Clipboard.ContainsText();
        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            curAction = "Paste";
            txtLyricsEditor.Paste();

            btnCopy.Enabled = (txtLyricsEditor.SelectionLength > 0);
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            curAction = "Clear";
            if (txtLyricsEditor.SelectionLength > 0)
                txtLyricsEditor.SelectedText = "";
            else
                txtLyricsEditor.Clear();
        }

        private void selectAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtLyricsEditor.Focus();
            txtLyricsEditor.SelectAll();

            if (txtLyricsEditor.SelectionLength > 0)
                btnCopy.Enabled = true;
            else
                btnCopy.Enabled = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("DEBUG: btnSave_Click");
            int fileIndex = selectedFileIndex;

            UpdateFile(ref fileReference);
            if (fileChanged)
            {
                RepaintFile(ref lstvFileList, fileReference, fileIndex);
                fileChanged = false;
            }

            //MessageBox.Show("DEBUG: Leaving btnSave_Click");
        }

        private void alwaysCapitalizeThisToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddCapWord newAlwaysCappedWord = new AddCapWord(this);

            newAlwaysCappedWord.txtCappedWord.Text = txtLyricsEditor.SelectedText.Trim();
            newAlwaysCappedWord.Show();
        }

        private void txtLyricsEditor_MouseUp(object sender, MouseEventArgs e)
        {
            //MessageBox.Show("DEBUG: Entering txtEditWindow_MouseUp");

            btnCopy.Enabled = (txtLyricsEditor.SelectionLength > 0);
            btnCut.Enabled = (txtLyricsEditor.SelectionLength > 0);
            btnPaste.Enabled = Clipboard.ContainsText();

            cutToolStripMenuItem.Enabled = (txtLyricsEditor.SelectionLength > 0);
            copyToolStripMenuItem.Enabled = (txtLyricsEditor.SelectionLength > 0);
            alwaysCapitalizeThisToolStripMenuItem.Enabled = (txtLyricsEditor.SelectionLength > 0);
            deleteToolStripMenuItem.Enabled = (txtLyricsEditor.SelectionLength > 0);

            //MessageBox.Show("DEBUG: Leaving txtEditWindow_MouseUp");
        }

        private void txtLyricsEditor_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("DEBUG: Entering txtLyrics_Click");

            btnCopy.Enabled = (txtLyricsEditor.SelectionLength > 0);
            btnCut.Enabled = (txtLyricsEditor.SelectionLength > 0);
            btnPaste.Enabled = Clipboard.ContainsText();

            cutToolStripMenuItem.Enabled = (txtLyricsEditor.SelectionLength > 0);
            copyToolStripMenuItem.Enabled = (txtLyricsEditor.SelectionLength > 0);
            alwaysCapitalizeThisToolStripMenuItem.Enabled = (txtLyricsEditor.SelectionLength > 0);
            deleteToolStripMenuItem.Enabled = (txtLyricsEditor.SelectionLength > 0);

            //MessageBox.Show("DEBUG: Leaving txtLyrics_Click");
        }

        private void txtLyricsEditor_KeyUp(object sender, KeyEventArgs e)
        {
            //MessageBox.Show("DEBUG: Entering txtLyrics_KeyUp");

            btnCopy.Enabled = (txtLyricsEditor.SelectionLength > 0);
            btnCut.Enabled = (txtLyricsEditor.SelectionLength > 0);
            btnPaste.Enabled = Clipboard.ContainsText();

            cutToolStripMenuItem.Enabled = (txtLyricsEditor.SelectionLength > 0);
            copyToolStripMenuItem.Enabled = (txtLyricsEditor.SelectionLength > 0);
            alwaysCapitalizeThisToolStripMenuItem.Enabled = (txtLyricsEditor.SelectionLength > 0);
            deleteToolStripMenuItem.Enabled = (txtLyricsEditor.SelectionLength > 0);

            //MessageBox.Show("DEBUG: Leaving txtLyrics_KeyUp");
        }

        #region Tools

        #region Tool Button Event Handlers

        private void btnAutoCorrect_Click(object sender, EventArgs e)
        {
            curAction = "AutoCorrect";
            fixLineBreaks = fixLineBreaks || _fixLF;
            txtLyricsEditor.Text = AutoCorrect(txtLyricsEditor.Text);
        }

        private void btnBatchCorrect_Click(object sender, EventArgs e)
        {
            if (filesReference.GetNumberFiles() > 0)
            {
                string fileorFiles;

                if (filesReference.GetNumberFiles() == 1)
                    fileorFiles = " file.";
                else
                    fileorFiles = " files.";

                if (MessageBox.Show("This will alter the Lyrics field for " +
                    filesReference.GetNumberFiles().ToString() + fileorFiles +
                    "\n\nAre you sure?", "Change Lyrics?", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
                {
                    UpdateFile(ref fileReference);

                    //BatchProgress frmBatch = new BatchProgress();

                    //frmBatch.totalProgressMaximum = filesReference.GetNumberFiles();
                    //frmBatch.totalProgressCurrent = 0;
                    //frmBatch.Show();

                    lblStatus.Text = "Updating...";

                    prgTotalProgress.Maximum = filesReference.GetNumberFiles();
                    prgTotalProgress.Value = 0;
                    prgTotalProgress.Visible = true;

                    IMJFileAutomation file;

                    for (int i = 0; i < filesReference.GetNumberFiles(); i++)
                    {
                        file = filesReference.GetFile(i);

                        //frmBatch.currentFile = file.Artist + " - " + file.Name;
                        if (file.Lyrics != "")
                        {
                            if (_saveStatus)
                            {
                                string oldLyrics = file.Lyrics;
                                file.Lyrics = BatchAutoCorrect(oldLyrics);
                                if (file.Lyrics != oldLyrics)
                                {
                                    file.Set("LTEStatus", "Lyrics Updated on " + System.DateTime.Now.ToString());
                                }
                            }
                            else
                                file.Lyrics = BatchAutoCorrect(file.Lyrics);
                        }
                        //frmBatch.totalProgressCurrent += 1;
                        prgTotalProgress.Value += 1;
                    }

                    prgTotalProgress.Visible = false;
                    lblStatus.Text = "";

                    //frmBatch.Close();

                    if (_filterUpdated)
                    {
                        int fileCount = GetList(cboPlaylists);
                        UpdateGroupFileListCount(ref grpFileList, fileCount);
                        PopulateList(filesReference, ref lstvFileList);
                    }
                    else
                        PopulateList(filesReference, ref lstvFileList);
                }
            }
        }

        private void mnuSentenceCase_Click(object sender, EventArgs e)
        {
            ModifyRegistry leRegistry = new ModifyRegistry();
            leRegistry.SubKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

            curAction = "Sentence Case";

            if (txtLyricsEditor.SelectionLength > 0)
            {
                int selectionStart = txtLyricsEditor.SelectionStart;
                int selectionLength = txtLyricsEditor.SelectionLength;
                txtLyricsEditor.SelectedText = ToSentenceCase(txtLyricsEditor.SelectedText);
                txtLyricsEditor.Select(selectionStart, selectionLength);
            }
            else
                txtLyricsEditor.Text = ToSentenceCase(txtLyricsEditor.Text);


            btnCapitalization.Image = mnuSentenceCase.Image;
            btnCapitalization.ImageTransparentColor = mnuSentenceCase.ImageTransparentColor;
            btnCapitalization.ToolTipText = mnuSentenceCase.ToolTipText;
            lastCapCommand = 1;
            leRegistry.Write("LastCapCommand", lastCapCommand.ToString());
        }

        private void mnuTitleCase_Click(object sender, EventArgs e)
        {
            ModifyRegistry leRegistry = new ModifyRegistry();
            leRegistry.SubKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

            curAction = "Title Case";

            if (txtLyricsEditor.SelectionLength > 0)
            {
                int selectionStart = txtLyricsEditor.SelectionStart;
                int selectionLength = txtLyricsEditor.SelectionLength;
                txtLyricsEditor.SelectedText = TitleCase(txtLyricsEditor.SelectedText);
                txtLyricsEditor.Select(selectionStart, selectionLength);
            }
            else
                txtLyricsEditor.Text = TitleCase(txtLyricsEditor.Text);

            btnCapitalization.Image = mnuTitleCase.Image;
            btnCapitalization.ImageTransparentColor = mnuTitleCase.ImageTransparentColor;
            btnCapitalization.ToolTipText = mnuTitleCase.ToolTipText;
            lastCapCommand = 2;
            leRegistry.Write("LastCapCommand", lastCapCommand.ToString());
        }

        private void mnuCapAll_Click(object sender, EventArgs e)
        {
            ModifyRegistry leRegistry = new ModifyRegistry();
            leRegistry.SubKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

            curAction = "All Capitalized";

            if (txtLyricsEditor.SelectionLength > 0)
            {
                int selectionStart = txtLyricsEditor.SelectionStart;
                int selectionLength = txtLyricsEditor.SelectionLength;
                txtLyricsEditor.SelectedText = CapitalizeAll(txtLyricsEditor.SelectedText);
                txtLyricsEditor.Select(selectionStart, selectionLength);
            }
            else
                txtLyricsEditor.Text = CapitalizeAll(txtLyricsEditor.Text);

            btnCapitalization.Image = mnuCapAll.Image;
            btnCapitalization.ImageTransparentColor = mnuCapAll.ImageTransparentColor;
            btnCapitalization.ToolTipText = mnuCapAll.ToolTipText;
            lastCapCommand = 3;
            leRegistry.Write("LastCapCommand", lastCapCommand.ToString());
        }

        private void mnuLowAll_Click(object sender, EventArgs e)
        {
            ModifyRegistry leRegistry = new ModifyRegistry();
            leRegistry.SubKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

            curAction = "All Lowercase";

            if (txtLyricsEditor.SelectionLength > 0)
            {
                int selectionStart = txtLyricsEditor.SelectionStart;
                int selectionLength = txtLyricsEditor.SelectionLength;
                txtLyricsEditor.SelectedText = LowercaseAll(txtLyricsEditor.SelectedText);
                txtLyricsEditor.Select(selectionStart, selectionLength);
            }
            else
                txtLyricsEditor.Text = LowercaseAll(txtLyricsEditor.Text);

            btnCapitalization.Image = mnuLowAll.Image;
            btnCapitalization.ImageTransparentColor = mnuLowAll.ImageTransparentColor;
            btnCapitalization.ToolTipText = mnuLowAll.ToolTipText;
            lastCapCommand = 4;
            leRegistry.Write("LastCapCommand", lastCapCommand.ToString());
        }

        private void mnuRemoveAllExtraSpacing_Click(object sender, EventArgs e)
        {
            ModifyRegistry leRegistry = new ModifyRegistry();
            leRegistry.SubKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

            curAction = "Remove All Extra Spacing";

            if (txtLyricsEditor.SelectionLength > 0)
            {
                int selectionStart = txtLyricsEditor.SelectionStart;
                int selectionLength = txtLyricsEditor.SelectionLength;
                txtLyricsEditor.SelectedText = RemoveAllExtraSpacing(txtLyricsEditor.SelectedText);
                txtLyricsEditor.Select(selectionStart, selectionLength);
            }
            else
                txtLyricsEditor.Text = RemoveAllExtraSpacing(txtLyricsEditor.Text);

            btnSpacing.Image = mnuRemoveAllExtraSpacing.Image;
            btnSpacing.ImageTransparentColor = mnuRemoveAllExtraSpacing.ImageTransparentColor;
            btnSpacing.ToolTipText = mnuRemoveAllExtraSpacing.ToolTipText;
            lastSpacingCommand = 1;
            leRegistry.Write("LastSpacingCommand", lastSpacingCommand.ToString());
        }

        private void mnuRemoveExtraSpacingPreserveStanzas_Click(object sender, EventArgs e)
        {
            ModifyRegistry leRegistry = new ModifyRegistry();
            leRegistry.SubKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

            curAction = "Remove Extra Spacing Preserve Stanzas";

            if (txtLyricsEditor.SelectionLength > 0)
            {
                int selectionStart = txtLyricsEditor.SelectionStart;
                int selectionLength = txtLyricsEditor.SelectionLength;
                txtLyricsEditor.SelectedText = RemoveExtraSpacingPreserveStanzas(txtLyricsEditor.SelectedText);
                txtLyricsEditor.Select(selectionStart, selectionLength);
            }
            else
                txtLyricsEditor.Text = RemoveExtraSpacingPreserveStanzas(txtLyricsEditor.Text);

            btnSpacing.Image = mnuRemoveExtraSpacingPreserveStanzas.Image;
            btnSpacing.ImageTransparentColor = mnuRemoveExtraSpacingPreserveStanzas.ImageTransparentColor;
            btnSpacing.ToolTipText = mnuRemoveExtraSpacingPreserveStanzas.ToolTipText;
            lastSpacingCommand = 2;
            leRegistry.Write("LastSpacingCommand", lastSpacingCommand.ToString());
        }       

        private void btnFixLineFeeds_Click(object sender, EventArgs e)
        {
            curAction = "Fix Line Feeds";
            fixLineBreaks = true;

            if (txtLyricsEditor.SelectionLength > 0)
            {
                int selectionStart = txtLyricsEditor.SelectionStart;
                int selectionLength = txtLyricsEditor.SelectionLength;
                txtLyricsEditor.SelectedText = FixLineFeeds(txtLyricsEditor.SelectedText);
                txtLyricsEditor.Select(selectionStart, selectionLength);
            }
            else
                txtLyricsEditor.Text = FixLineFeeds(txtLyricsEditor.Text);
        }

        private void btnIncreaseIndent_Click(object sender, EventArgs e)
        {
            curAction = "Increase Indent";

            if (txtLyricsEditor.SelectionLength > 0)
            {
                int selectionStart = txtLyricsEditor.SelectionStart;
                string newText = IncreaseIndent(txtLyricsEditor.SelectedText, _indentSize);
                int newTextLength = newText.Length;
                txtLyricsEditor.SelectedText = newText;
                txtLyricsEditor.Select(selectionStart, newTextLength);
            }
            else
                txtLyricsEditor.Text = IncreaseIndent(txtLyricsEditor.Text, _indentSize);
        }

        private void btnDecreaseIndent_Click(object sender, EventArgs e)
        {
            curAction = "Decrease Indent";

            if (txtLyricsEditor.SelectionLength > 0)
            {
                int selectionStart = txtLyricsEditor.SelectionStart;
                string newText = DecreaseIndent(txtLyricsEditor.SelectedText, _indentSize);
                int newTextLength = newText.Length;
                txtLyricsEditor.SelectedText = newText;
                txtLyricsEditor.Select(selectionStart, newTextLength);
            }
            else
                txtLyricsEditor.Text = DecreaseIndent(txtLyricsEditor.Text, _indentSize);
        }

        private void mnuInsertHeader_Click(object sender, EventArgs e)
        {
            ModifyRegistry leRegistry = new ModifyRegistry();
            leRegistry.SubKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

            curAction = "Insert Header";

            txtLyricsEditor.Text = InsertHeader(txtLyricsEditor.Text, _header);

            btnHeaderFooter.Image = mnuInsertHeader.Image;
            btnHeaderFooter.ImageTransparentColor = mnuInsertHeader.ImageTransparentColor;
            btnHeaderFooter.ToolTipText = mnuInsertHeader.ToolTipText;
            lastHeaderFooterCommand = 1;
            leRegistry.Write("LastHeaderFooterCommand", lastHeaderFooterCommand.ToString());
        }

        private void mnuInsertFooter_Click(object sender, EventArgs e)
        {
            ModifyRegistry leRegistry = new ModifyRegistry();
            leRegistry.SubKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

            curAction = "Insert Footer";

            txtLyricsEditor.Text = InsertFooter(txtLyricsEditor.Text, _footer);

            btnHeaderFooter.Image = mnuInsertFooter.Image;
            btnHeaderFooter.ImageTransparentColor = mnuInsertFooter.ImageTransparentColor;
            btnHeaderFooter.ToolTipText = mnuInsertFooter.ToolTipText;
            lastHeaderFooterCommand = 2;
            leRegistry.Write("LastHeaderFooterCommand", lastHeaderFooterCommand.ToString());
        }

        private void mnuInsertHeaderFooter_Click(object sender, EventArgs e)
        {
            ModifyRegistry leRegistry = new ModifyRegistry();
            leRegistry.SubKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

            curAction = "Insert Header And Footer";

            txtLyricsEditor.Text = InsertHeader(txtLyricsEditor.Text, _header);
            txtLyricsEditor.Text = InsertFooter(txtLyricsEditor.Text, _footer);

            btnHeaderFooter.Image = mnuInsertHeaderFooter.Image;
            btnHeaderFooter.ImageTransparentColor = mnuInsertHeaderFooter.ImageTransparentColor;
            btnHeaderFooter.ToolTipText = mnuInsertHeaderFooter.ToolTipText;
            lastHeaderFooterCommand = 3;
            leRegistry.Write("LastHeaderFooterCommand", lastHeaderFooterCommand.ToString());
        }

        private void btnFixQuotes_Click(object sender, EventArgs e)
        {
            curAction = "Fix Quotes";

            txtLyricsEditor.Text = DoFixQuotes(txtLyricsEditor.Text);
        }

        private void btnStripBrackets_Click(object sender, EventArgs e)
        {
            curAction = "Strip Brackets";

            txtLyricsEditor.Text = DoStripBracketedText(txtLyricsEditor.Text);
        }

        private void btnSpellCheck_Click(object sender, EventArgs e)
        {
            curAction = "Spell Check";

            if (!File.Exists(SpellCheckingDictionary.DictionaryFolder + SpellCheckingDictionary.DictionaryFile))
            {
                MessageBox.Show("Dictionary file not found. Spellchecking is unavailable.");
                btnSpellCheck.Enabled = false;
            }
            else
                SpellCheck(txtLyricsEditor.Text);
        }

        private void btnCapitalization_ButtonClick(object sender, EventArgs e)
        {
            if (btnCapitalization.ButtonSelected)
                switch (lastCapCommand)
                {
                    case 0:
                        btnCapitalization.ShowDropDown();
                        break;
                    case 1:
                        mnuSentenceCase_Click(sender, e);
                        break;
                    case 2:
                        mnuTitleCase_Click(sender, e);
                        break;
                    case 3:
                        mnuCapAll_Click(sender, e);
                        break;
                    case 4:
                        mnuLowAll_Click(sender, e);
                        break;
                    default:
                        break;
                }
        }

        private void btnSpacing_ButtonClick(object sender, EventArgs e)
        {
            if (btnSpacing.ButtonSelected)
                switch (lastSpacingCommand)
                {
                    case 0:
                        btnSpacing.ShowDropDown();
                        break;
                    case 1:
                        mnuRemoveAllExtraSpacing_Click(sender, e);
                        break;
                    case 2:
                        mnuRemoveExtraSpacingPreserveStanzas_Click(sender, e);
                        break;
                    default:
                        break;
                }
        }

        private void btnHeaderFooter_ButtonClick(object sender, EventArgs e)
        {
            if (btnHeaderFooter.ButtonSelected)
                switch (lastHeaderFooterCommand)
                {
                    case 0:
                        btnHeaderFooter.ShowDropDown();
                        break;
                    case 1:
                        mnuInsertHeader_Click(sender, e);
                        break;
                    case 2:
                        mnuInsertFooter_Click(sender, e);
                        break;
                    case 3:
                        mnuInsertHeaderFooter_Click(sender, e);
                        break;
                    default:
                        break;
                }
        }

        private void btnInstrumental_ButtonClick(object sender, EventArgs e)
        {
            if (btnInstrumental.ButtonSelected)
                switch (lastInstrumentalCommand)
                {
                    case 0:
                        btnInstrumental.ShowDropDown();
                        break;
                    case 1:
                        mnuSetThisInstrumental_Click(sender, e);
                        break;
                    case 2:
                        mnuSetAllInstrumental_Click(sender, e);
                        break;
                    default:
                        break;
                }
        }

        private void mnuSetThisInstrumental_Click(object sender, EventArgs e)
        {
            ModifyRegistry leRegistry = new ModifyRegistry();
            leRegistry.SubKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

            curAction = "Instrumental";

            txtLyricsEditor.Text = SetInstrumental();

            btnInstrumental.Image = mnuSetThisInstrumental.Image;
            btnInstrumental.ImageTransparentColor = mnuSetThisInstrumental.ImageTransparentColor;
            btnInstrumental.ToolTipText = mnuSetThisInstrumental.ToolTipText;
            lastInstrumentalCommand = 1;
            leRegistry.Write("LastInstrumentalCommand", lastInstrumentalCommand.ToString());
        }

        private void mnuSetAllInstrumental_Click(object sender, EventArgs e)
        {

            ModifyRegistry leRegistry = new ModifyRegistry();
            leRegistry.SubKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

            IMJFileAutomation file;
            string fileorFiles;

            if (filesReference.GetNumberFiles() == 1)
                fileorFiles = " file ";
            else
                fileorFiles = " files ";

            if (MessageBox.Show("This will set the Lyrics field for " +
                filesReference.GetNumberFiles().ToString() + fileorFiles +
                "to " + _instrumental + "\n\nAre you sure?", "Change Lyrics?", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
            {
                //BatchProgress frmBatch = new BatchProgress();

                //frmBatch.totalProgressMaximum = filesReference.GetNumberFiles();
                //frmBatch.totalProgressCurrent = 0;
                //frmBatch.Show();

                lblStatus.Text = "Updating...";

                prgTotalProgress.Maximum = filesReference.GetNumberFiles();
                prgTotalProgress.Value = 0;
                prgTotalProgress.Visible = true;

                for (int i = 0; i < filesReference.GetNumberFiles(); i++)
                {
                    file = filesReference.GetFile(i);

                    if (_saveStatus)
                    {
                        string oldLyrics = file.Lyrics;
                        
                        file.Lyrics = SetInstrumental();
                        if (file.Lyrics != oldLyrics)
                        {
                            file.Set("LTEStatus", "Lyrics Updated on " + System.DateTime.Now.ToString());
                        }
                    }
                    else
                        file.Lyrics = SetInstrumental();

                    prgTotalProgress.Value += 1;
                }

                lblStatus.Text = "";
                prgTotalProgress.Visible = false;
                //frmBatch.Close();

                if (lstvFileList.SelectedItems.Count > 0)
                {
                    selectedFileIndex = lstvFileList.SelectedIndices[0];
                    PopulateList(filesReference, ref lstvFileList);
                    lstvFileList.Items[selectedFileIndex].Selected = true;
                }
                else
                    PopulateList(filesReference, ref lstvFileList);
            }

            btnInstrumental.Image = mnuSetAllInstrumental.Image;
            btnInstrumental.ImageTransparentColor = mnuSetAllInstrumental.ImageTransparentColor;
            btnInstrumental.ToolTipText = mnuSetAllInstrumental.ToolTipText;
            lastInstrumentalCommand = 2;
            leRegistry.Write("LastInstrumentalCommand", lastInstrumentalCommand.ToString());

        }
        
        #endregion

        #region Lyric Editing Methods

        private string AutoCorrect(string testString)
        {
            #region Fix LF
            if (_fixLF)
                testString = FixLineFeeds(testString);
            #endregion            

            #region Fix Quotes
            if (_fixQuotes)
                testString = DoFixQuotes(testString);
            #endregion

            #region Clean Spacing
            if (_cleanSpacing)
            {
                switch (_cleanSpacingMethod)
                {
                    case CleanSpacingMethods.RemoveAllExtraWhitspace:
                        testString = RemoveAllExtraSpacing(testString);
                        break;
                    case CleanSpacingMethods.RemoveExtraWhitespaceLeaveStanzas:
                        testString = RemoveExtraSpacingPreserveStanzas(testString);
                        break;
                    default:
                        break;
                }
            }
            #endregion

            #region Fix Capitalization
            if (_fixCapitalization)
            {
                switch (_capitalizationMethod)
                {
                    case CapitalizationsMethods.SentenceCase:
                        testString = ToSentenceCase(testString);
                        break;
                    case CapitalizationsMethods.TitleCase:
                        testString = TitleCase(testString);
                        break;
                    case CapitalizationsMethods.CapitalizeAll:
                        testString = CapitalizeAll(testString);
                        break;
                    case CapitalizationsMethods.LowercaseAll:
                        testString = LowercaseAll(testString);
                        break;
                    default:
                        break;
                }
            }
            #endregion

            #region Change Indentation
            if (_changeIndentation)
            {
                switch (_indentationMethod)
                {
                    case IndentationMethods.Increase:
                        testString = IncreaseIndent(testString, _indentSize);
                        break;
                    case IndentationMethods.Decrease:
                        testString = DecreaseIndent(testString, _indentSize);
                        break;
                    default:
                        break;
                }
            }
            #endregion

            #region Header Footer
            if (_addHeader)
                testString = InsertHeader(testString, _header);

            if (_addFooter)
                testString = InsertFooter(testString, _footer);
            #endregion

            #region Strip Bracketed Text
            if (_stripBracketedText)
                testString = DoStripBracketedText(testString);
            #endregion

            #region Check Spelling
            if (_checkSpelling)
                SpellCheck(testString);
            #endregion

            return testString;
        }

        private string BatchAutoCorrect(string testString)
        {
            #region Fix LF
            if (_fixLF)
            {
                testString = FixLineFeeds(testString);
            }
            #endregion

            #region Fix Quotes
            if (_fixQuotes)
                testString = DoFixQuotes(testString);
            #endregion

            #region Clean Spacing
            if (_cleanSpacing)
            {
                switch (_cleanSpacingMethod)
                {
                    case CleanSpacingMethods.RemoveAllExtraWhitspace:
                        testString = RemoveAllExtraSpacing(testString);
                        break;
                    case CleanSpacingMethods.RemoveExtraWhitespaceLeaveStanzas:
                        testString = RemoveExtraSpacingPreserveStanzas(testString);
                        break;
                    default:
                        break;
                }
            }
            #endregion

            #region Fix Capitalization
            if (_fixCapitalization)
            {
                switch (_capitalizationMethod)
                {
                    case CapitalizationsMethods.SentenceCase:
                        testString = ToSentenceCase(testString);
                        break;
                    case CapitalizationsMethods.TitleCase:
                        testString = TitleCase(testString);
                        break;
                    case CapitalizationsMethods.CapitalizeAll:
                        testString = CapitalizeAll(testString);
                        break;
                    case CapitalizationsMethods.LowercaseAll:
                        testString = LowercaseAll(testString);
                        break;
                    default:
                        break;
                }
            }
            #endregion

            #region Change Indentation
            if (_changeIndentation)
            {
                switch (_indentationMethod)
                {
                    case IndentationMethods.Increase:
                        testString = IncreaseIndent(testString, _indentSize);
                        break;
                    case IndentationMethods.Decrease:
                        testString = DecreaseIndent(testString, _indentSize);
                        break;
                    default:
                        break;
                }
            }
            #endregion

            #region Header Footer
            if (_addHeader)
            {
                testString = InsertHeader(testString, _header);
            }

            if (_addFooter)
            {
                testString = InsertFooter(testString, _footer);
            }
            #endregion

            #region Strip Bracketed Text
            if (_stripBracketedText)
                testString = DoStripBracketedText(testString);
            #endregion

            return testString;
        }

        private string RemoveAllExtraSpacing(string testString)
        {
            testString = FixLineFeeds(testString);
            testString = testString.Trim();
            testString = RemoveMultipleSpaces(testString);
            testString = RemoveLeadingSpaces(testString);
            testString = RemoveTrailingSpaces(testString);
            testString = RemoveAllMultipleLines(testString);

            return testString;
        }

        private string RemoveExtraSpacingPreserveStanzas(string testString)
        {
            testString = FixLineFeeds(testString);
            testString = testString.Trim();
            testString = RemoveMultipleSpaces(testString);
            testString = RemoveLeadingSpaces(testString);
            testString = RemoveTrailingSpaces(testString);
            testString = RemoveMultipleLines(testString);

            return testString;
        }

        private CleanSpacingMethods ParseSpacingMethod(string method)
        {
            switch (method.ToLower())
            {
                case "removeextrawhitespaceleavestanzas":
                    return CleanSpacingMethods.RemoveExtraWhitespaceLeaveStanzas;
                case "removeallextrawhitspace":
                    return CleanSpacingMethods.RemoveAllExtraWhitspace;
                default:
                    return CleanSpacingMethods.RemoveAllExtraWhitspace;
            }
        }

        private string RemoveAllMultipleLines(string testString)
        {
            if (testString == "")
                return testString;

            string fixedString = testString;
            string tempString = null;

            while (tempString != fixedString)
            {
                tempString = fixedString;
                fixedString = fixedString.Replace("\r\n\r\n", "\r\n");
            }

            return fixedString;
        }

        private string RemoveMultipleLines(string testString)
        {
            if (testString == "")
                return testString;

            string fixedString = testString;
            string tempString = null;

            while (tempString != fixedString)
            {
                tempString = fixedString;
                fixedString = fixedString.Replace("\r\n\r\n\r\n", "\r\n\r\n");
            }

            return fixedString;
        }

        private string RemoveMultipleSpaces(string testString)
        {
            if (testString == "")
                return testString;

            string fixedString = testString;
            string tempString = null;

            while (tempString != fixedString)
            {
                tempString = fixedString;
                fixedString = fixedString.Replace("  ", " ");
            }

            return fixedString;

        }

        private string RemoveLeadingSpaces(string testString)
        {
            if (testString == "")
                return testString;

            string fixedString = testString;
            string tempString = null;

            while (tempString != fixedString)
            {
                tempString = fixedString;
                fixedString = fixedString.Replace("\r\n ", "\r\n");
                fixedString = fixedString.Replace("\r\n\t", "\r\n");
            }

            return fixedString;
        }

        private string RemoveTrailingSpaces(string testString)
        {
            if (testString == "")
                return testString;

            string fixedString = testString;
            string tempString = null;

            while (tempString != fixedString)
            {
                tempString = fixedString;
                fixedString = fixedString.Replace(" \r\n", "\r\n");
                fixedString = fixedString.Replace("\t\r\n", "\r\n");
            }

            return fixedString;
        }

        private string FixLineFeeds(string testString)
        {
            return Regex.Replace(testString ?? "", "\r\n|\r|\n", "\r\n");
        }

        private string IncreaseIndent(string testString, int indent)
        {
            if (testString == "")
                return testString;

            string spaces = "";

            spaces = spaces.PadLeft(indent, ' ');

            testString = testString.Insert(0, spaces);
            return testString.Replace("\r\n", "\r\n" + spaces);
        }

        private string DecreaseIndent(string testString, int indent)
        {
            if (testString == "")
                return testString;

            string spaces = "";

            spaces = spaces.PadLeft(indent, ' ');

            if (testString.StartsWith(spaces))
                testString = testString.Remove(0, indent);
            return testString.Replace("\r\n" + spaces, "\r\n");
        }

        private IndentationMethods ParseIndentMethod(string method)
        {
            switch (method.ToLower())
            {
                case "increase":
                    return IndentationMethods.Increase;
                case "decrease":
                    return IndentationMethods.Decrease;
                default:
                    return IndentationMethods.Increase;
            }
        }

        private string CapitalizeAll(string testString)
        {
            if (testString == "")
                return testString;

            return testString.ToUpper();
        }

        private string LowercaseAll(string testString)
        {
            if (testString == "")
                return testString;

            return testString.ToLower();
        }

        private string TitleCase(string testString)
        {
            if (testString == "")
                return testString;

            return System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(testString.ToLower());

        }

        private string ToSentenceCase(string testString)
        {
            if (testString == "")
                return testString;

            string tempString = null;
            char[] lyrics = testString.ToLower().ToCharArray();

            int h = 0;
            while (h < lyrics.Length && !(((lyrics[h] >= 65) && (lyrics[h] <= 90)) || ((lyrics[h] >= 97) && (lyrics[h] <= 122))))
                h++;

            //Nothing to capitalize, such as lyrics in Japanese
            if (h == lyrics.Length)
                return testString;

            lyrics[h] = Char.ToUpper(lyrics[h]);

            for (int i = 0; i < testString.Length; i++)
            {
                if (lyrics[i] == '.' || lyrics[i] == ':' || lyrics[i] == '\n' || lyrics[i] == '!' || lyrics[i] == '?' || lyrics[i] == ')' || lyrics[i] == ']' || lyrics[i] == '}' || lyrics[i] == '"' || lyrics[i] == '\u201d')
                {
                    if (i < testString.Length - 1)
                    {
                        if (lyrics[i] == '\n')
                        {
                            int j = i + 1;
                            while (lyrics[j] == ' ' || lyrics[j] == '"' || lyrics[j] == '\u201c' || lyrics[j] == '\'' || lyrics[j] == '\u2018' || lyrics[j] == '-' || lyrics[j] == '(' || lyrics[j] == '[' || lyrics[j] == '{')
                            {
                                if (j == testString.Length - 1)
                                    break;
                                j++;
                            }
                            lyrics[j] = Char.ToUpper(lyrics[j]);
                        }
                        else
                        {
                            int j = i + 1;
                            while (lyrics[j] == ' ' || lyrics[j] == '"' || lyrics[j] == '\u201c' || lyrics[j] == '\'' || lyrics[j] == '\u2018' || lyrics[j] == '-' || lyrics[j] == '(' || lyrics[j] == '[' || lyrics[j] == '{')
                            {
                                if (j == testString.Length - 1)
                                    break;
                                j++;
                            }
                            lyrics[j] = Char.ToUpper(lyrics[j]);
                        }
                    }
                }
            }

            tempString = new string(lyrics);

            //tempString = FixI(tempString);
            tempString = CapWords(tempString);

            return tempString;
        }

        private string CapWords(string testString)
        {
            foreach (string testWord in _alwaysCapArray)
            {
                Regex capWord = new Regex(@"\b" + testWord + @"\b", RegexOptions.IgnoreCase);
                testString = capWord.Replace(testString, testWord);
            }

            return testString;
        }

        private CapitalizationsMethods ParseCapitalizationMethod(string method)
        {
            switch (method.ToLower())
            {
                case "sentencecase":
                    return CapitalizationsMethods.SentenceCase;
                case "titlecase":
                    return CapitalizationsMethods.TitleCase;
                case "capitalizeall":
                    return CapitalizationsMethods.CapitalizeAll;
                case "lowercaseall":
                    return CapitalizationsMethods.LowercaseAll;
                default:
                    return CapitalizationsMethods.SentenceCase;
            }
        }

        private string InsertHeader(string testString, string header)
        {
            if (testString == "")
                return testString;

            return testString.Insert(0, header);
        }

        private string InsertFooter(string testString, string footer)
        {
            if (testString == "")
                return testString;

            return testString.Insert(testString.Length, footer);
        }

        private string DoFixQuotes(string testString)
        {
            testString = testString.Replace("&quot;", "\"");
            testString = testString.Replace("\u201c", "\"");
            testString = testString.Replace("\u201d", "\"");
            testString = testString.Replace("\u2019", "\'");
            testString = testString.Replace("`", "\'");

            return testString;
        }

        private string DoStripBracketedText(string testString)
        {
            if (_brackets)
                testString = StripPairs(testString, @"\[[^\[\]\r\n]*\]");

            if (_braces)
                testString = StripPairs(testString, @"\{[^{}\r\n]*\}");

            if (_parenthesis)
                testString = StripPairs(testString, @"\([^()\r\n]*\)");

            return testString;
        }

        private static string StripPairs(string testString, string pairPattern)
        {
            /*
             * Removes each bracketed section, leaving the text around it alone. Lines that
             * held nothing but bracketed text are removed entirely.
             */

            //Lines are at the even positions, with the line break that followed each one after it
            string[] parts = Regex.Split(testString, "(\r\n|\r|\n)");
            StringBuilder result = new StringBuilder();
            bool firstLine = true;

            for (int i = 0; i < parts.Length; i += 2)
            {
                string line = parts[i];
                string stripped = line;
                string previous;

                //Repeat so that nested brackets are removed from the inside out
                do
                {
                    previous = stripped;
                    stripped = Regex.Replace(stripped, pairPattern, "");
                }
                while (stripped != previous);

                if (stripped == line || stripped.Trim() != "")
                {
                    if (!firstLine)
                        result.Append(parts[i - 1]);

                    result.Append(stripped);
                    firstLine = false;
                }
            }

            return result.ToString();
        }

        private string SetInstrumental()
        {
            return _instrumental;
        }

        public void SpellCheck(string testString)
        {
            SkinWindow(SpellChecker.SuggestionForm);
            SpellChecker.SuggestionForm.HighlightColor = theme.Warning;
            SpellChecker.Text = testString;
            SpellChecker.SpellCheck();
        }

        private void SpellChecker_DeletedWord(object sender, NetSpell.SpellChecker.SpellingEventArgs e)
        {
            int start = this.txtLyricsEditor.SelectionStart;
            int length = this.txtLyricsEditor.SelectionLength;

            this.txtLyricsEditor.Select(e.TextIndex, e.Word.Length);
            this.txtLyricsEditor.SelectedText = "";

            if (start > this.txtLyricsEditor.Text.Length)
                start = this.txtLyricsEditor.Text.Length;

            if ((start + length) > this.txtLyricsEditor.Text.Length)
                length = 0;

            this.txtLyricsEditor.Select(start, length);
        }

        private void SpellChecker_ReplacedWord(object sender, NetSpell.SpellChecker.ReplaceWordEventArgs e)
        {
            int start = this.txtLyricsEditor.SelectionStart;
            int length = this.txtLyricsEditor.SelectionLength;

            this.txtLyricsEditor.Select(e.TextIndex, e.Word.Length);
            this.txtLyricsEditor.SelectedText = e.ReplacementWord;

            if (start > this.txtLyricsEditor.Text.Length)
                start = this.txtLyricsEditor.Text.Length;

            if ((start + length) > this.txtLyricsEditor.Text.Length)
                length = 0;

            this.txtLyricsEditor.Select(start, length);

        }

        #endregion

        #endregion

        #endregion

        #region Search Aids

        private void btnCopyArtist_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("DEBUG: btnCopyArtist_Click");

            if (txtArtist.Text != "")
                Clipboard.SetText(txtArtist.Text);

            //MessageBox.Show("DEBUG: Leaving btnCopyArtist_Click");
        }

        private void btnCopyAlbum_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("DEBUG: btnCopyAlbum_Click");

            if (txtAlbum.Text != "")
                Clipboard.SetText(txtAlbum.Text);

            //MessageBox.Show("DEBUG: Leaving btnCopyAlbum_Click");
        }

        private void btnCopyName_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("DEBUG: btnCopyName_Click");

            if (txtName.Text != "")
                Clipboard.SetText(txtName.Text);

            //MessageBox.Show("DEBUG: Leaving btnCopyName_Click");
        }

        private void btnCopyArtistName_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("DEBUG: btnCopyArtistName_Click");

            if (txtArtist.Text != "" && txtName.Text != "")
                Clipboard.SetText(txtArtist.Text + " - " + txtName.Text);

            //MessageBox.Show("DEBUG: Leaving btnCopyArtistName_Click");
        }

        private void btnSearch_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                ctxtChooseSearch.Show(btnSearch, e.X, e.Y);
        }

        private void ctxtChooseSearch_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            for (int i = 0; i < _searchProviders.Length; i++)
            {
                if (_searchProviders[i].Name == e.ClickedItem.Text)
                {
                    currentSearchProvider = _searchProviders[i];
                    btnSearch.Text = "Search " + currentSearchProvider.Name;

                    ModifyRegistry leRegistry = new ModifyRegistry();
                    leRegistry.SubKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

                    leRegistry.Write("SearchProvider", currentSearchProvider.Name);
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("DEBUG: btnGoogle_Click");

            if (currentSearchProvider != null)
            {
                string artistSearch = txtArtist.Text.ToLower();
                string nameSearch = txtName.Text.ToLower();
                string albumSearch = txtAlbum.Text.ToLower();

                if (currentSearchProvider.StripSpaces)
                {
                    artistSearch = artistSearch.Replace(" ", "");
                    nameSearch = nameSearch.Replace(" ", "");
                    albumSearch = albumSearch.Replace(" ", "");
                }

                artistSearch = artistSearch.Replace("&", "and");
                nameSearch = nameSearch.Replace("&", "and");
                albumSearch = albumSearch.Replace("&", "and");

                artistSearch = HtmlEncode(artistSearch);
                nameSearch = HtmlEncode(nameSearch);
                albumSearch = HtmlEncode(albumSearch);

                string searchString = currentSearchProvider.SearchURL.Replace("[Artist]", artistSearch);
                searchString = searchString.Replace("[Name]", nameSearch);
                searchString = searchString.Replace("[Album]", albumSearch);

                searchString = SearchProvider.AddUrlPrefix(searchString);

                if (_useLyricsBrowser && !NeedsOwnBrowser(searchString))
                {
                    if (!_browserOpen)
                    {
                        LyricsBrowser browser = new LyricsBrowser(this, _searchProviders);

                        System.Uri searchURL = new Uri(searchString);

                        browser.brwsrLyrics.Url = searchURL;
                        browser.Text += ": " + fileReference.Artist + " - " + fileReference.Name;
                        browser.SearchArtist = txtArtist.Text;
                        browser.SearchName = txtName.Text;
                        browser.SearchAlbum = txtAlbum.Text;

                        _browserOpen = true;
                        _newLyrics = txtLyricsEditor.Text;

                        browser.Show();
                    }
                }
                else
                    System.Diagnostics.Process.Start(searchString);
            }
            else
                ctxtChooseSearch.Show(MousePosition.X, MousePosition.Y);

            //MessageBox.Show("DEBUG: Leaving btnGoogle_Click");
        }

        //Google refuses to search in the lyrics browser, which is Internet Explorer underneath
        public static bool NeedsOwnBrowser(string url)
        {
            return Regex.IsMatch(url, @"^https?://([^/]+\.)?google\.[a-z.]+(/|$)", RegexOptions.IgnoreCase);
        }

        public void UpdateLyrics()
        {
            txtLyricsEditor.Text = FixLineFeeds(_newLyrics);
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

        public bool AddNewSearchProvider(SearchProvider newSearchProvider)
        {
            for (int i = 0; i < _searchProviders.Length; i++)
            {
                if (newSearchProvider.Name == _searchProviders[i].Name)
                    return false;
            }

            ArrayList tempArray = new ArrayList(_searchProviders);

            tempArray.Add(newSearchProvider);
            _searchProviders = new SearchProvider[tempArray.Count];
            tempArray.CopyTo(_searchProviders);
            Array.Sort(_searchProviders);

            return true;
        }

        public void EditSearchProvider(SearchProvider searchProvider, int index)
        {
            _searchProviders[index] = searchProvider;
            Array.Sort(_searchProviders);
        }

        private void SaveSearchProvidersOptions()
        {
            if (_appPath != "")
            {
                FileStream file = new FileStream(_appPath + @"\search.txt", FileMode.Create, FileAccess.Write);
                StreamWriter sw = new StreamWriter(file);

                for (int i = 0; i < _searchProviders.Length; i++)
                {
                    sw.WriteLine(_searchProviders[i].Name);
                    sw.WriteLine(_searchProviders[i].SearchURL);
                    sw.WriteLine(_searchProviders[i].StripSpaces.ToString());
                }

                sw.Flush();
                file.Flush();
                sw.Close();
                file.Close();
            }
        }

        #endregion

        #region Navigation

        private void btnNext_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("DEBUG: btnNext_Click");

            updateFile = true;
            lstvFileList.Items[(lstvFileList.SelectedIndices[0] + 1)].Selected = true;

            //MessageBox.Show("DEBUG: Leaving btnNext_Click");
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("DEBUG: btnPrevious_Click");

            updateFile = true;
            lstvFileList.Items[(lstvFileList.SelectedIndices[0] - 1)].Selected = true;

            //MessageBox.Show("DEBUG: Leaving btnPrevious_Click");
        }

        private void btnPrevNoSave_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("DEBUG: btnPrevNoSave_Click");

            updateFile = false;
            lstvFileList.Items[(lstvFileList.SelectedIndices[0] - 1)].Selected = true;
            //Only this move skips saving
            updateFile = true;

            //MessageBox.Show("DEBUG: Leaving btnPrevNoSave_Click");
        }

        private void btnNextNoSave_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("DEBUG: Entering btnNextNoSave_Click");

            updateFile = false;
            lstvFileList.Items[(lstvFileList.SelectedIndices[0] + 1)].Selected = true;
            //Only this move skips saving
            updateFile = true;

            //MessageBox.Show("DEBUG: Leaving btnNextNoSave_Click");
        }

        private void lstvFileList_SelectedIndexChanged(object sender, EventArgs e)
        {
            //MessageBox.Show("DEBUG: Entering lstvFileList_SelectedIndexChanged");

            if (fileSelected)
            {
                if (fileReference != null)
                {
                    if (updateFile)
                    {
                        UpdateFile(ref fileReference);
                        if (fileChanged)
                        {
                            RepaintFile(ref lstvFileList, fileReference, selectedFileIndex);
                            fileChanged = false;
                        }
                    }
                }
                fileSelected = false;
                fileReference = null;
                ClearFields();
                SetButtons(lstvFileList);
                selectedFileIndex = -1;
            }
            else
            {
                selectedFileIndex = lstvFileList.SelectedIndices[0];
                fileReference = GetFile(filesReference, lstvFileList.SelectedIndices[0]);
                PopulateFields(fileReference);
                SetButtons(lstvFileList);
                lstvFileList.SelectedItems[0].EnsureVisible();
                fileSelected = true;
            }

            //MessageBox.Show("DEBUG: Leaving lstvFileList_SelectedIndexChanged");
        }

        private void UpdateFile(ref IMJFileAutomation file)
        {
            //MessageBox.Show("DEBUG: Entering updateFile");

            if (file != null && FileChanged(file))
            {
                if (DoPrompt())
                {
                    DoUpdate(ref file);
                }
            }

            //MessageBox.Show("DEBUG: Leaving updateFile");
        }

        private bool DoPrompt()
        {
            if (!_prompt)
                return true;
            else
            {
                if (MessageBox.Show("File data has changed.\n\nDo you want to save changes?",
                            "Save Changes?", MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
                    return true;
                else
                    return false;
            }
        }

        private bool FileChanged(IMJFileAutomation file)
        {
            if (LyricsChanged(file))
                return true;
            if (file.Artist != txtArtist.Text)
                return true;
            if (file.Album != txtAlbum.Text)
                return true;
            if (file.Name != txtName.Text)
                return true;
            if (file.Get(_custom1, true) != txtCustom1.Text)
                return true;
            if (file.Get(_custom2, true) != txtCustom2.Text)
                return true;
            if (file.Get(_custom3, true) != txtCustom3.Text)
                return true;
            if (file.Get(_custom4, true) != txtCustom4.Text)
                return true;
            if (file.Get(_custom5, true) != txtCustom5.Text)
                return true;
            if (file.Get(_custom6, true) != txtCustom6.Text)
                return true;
            if (file.Rating != strRating.Stars)
                return true;
            return false;
        }

        private void DoUpdate(ref IMJFileAutomation file)
        {
            lblStatus.Text = "Updating...";

            if (_saveStatus && _statusFieldExists)
            {
                if (LyricsChanged(file))
                {
                    file.Set("LTEStatus", "Lyrics Updated on " + System.DateTime.Now.ToString());
                    fileChanged = true;
                }
                else
                    fileChanged = false;
            }
            else
            {
                if (LyricsChanged(file))
                {
                    fileChanged = true;
                }
                else
                    fileChanged = false;
            }
            if (fileChanged)
                file.Lyrics = txtLyricsEditor.Text;
            fixLineBreaks = false;

            if (file.Artist != txtArtist.Text)
            {
                file.Artist = txtArtist.Text;
                fileChanged = true;
            }
            if (file.Name != txtName.Text)
            {
                file.Name = txtName.Text;
                fileChanged = true;
            }
            if (file.Album != txtAlbum.Text)
            {
                file.Album = txtAlbum.Text;
                fileChanged = true;
            }

            TextBox[] boxes = CustomBoxes();
            string[] fields = CustomFields();
            for (int i = 0; i < fields.Length; i++)
            {
                if (fields[i] != "" && file.Get(fields[i], true) != boxes[i].Text)
                {
                    if (fields[i] == "Date")
                        SetDate(ref boxes[i]);
                    else
                        file.Set(fields[i], boxes[i].Text);
                }
            }

            lblStatus.Text = "";
        }

        private void SetButtons(ListView list)
        {
            //MessageBox.Show("DEBUG: Entering SetButtons");

            if (list.Items.Count == 0)
            {
                btnNext.Enabled = false;
                btnPrevious.Enabled = false;
                btnPrevNoSave.Enabled = false;
                btnNextNoSave.Enabled = false;
                btnPreview.Enabled = false;
                btnCopyArtist.Enabled = false;
                txtArtist.Enabled = false;
                btnCopyAlbum.Enabled = false;
                txtAlbum.Enabled = false;
                btnCopyName.Enabled = false;
                txtName.Enabled = false;
                btnCopyArtistName.Enabled = false;
                btnSearch.Enabled = false;
                btnCopy.Enabled = false;
                btnPaste.Enabled = false;
                btnSelectAll.Enabled = false;
                btnClear.Enabled = false;
                btnSave.Enabled = false;
                strRating.Enabled = false;
                btnAutoCorrect.Enabled = false;
                btnBatchCorrect.Enabled = false;
                btnSpacing.Enabled = false;
                btnCapitalization.Enabled = false;
                btnDecreaseIndent.Enabled = false;
                btnFixLineFeeds.Enabled = false;
                btnStripBrackets.Enabled = false;
                btnHeaderFooter.Enabled = false;
                btnFixQuotes.Enabled = false;
                btnIncreaseIndent.Enabled = false;
                btnInstrumental.Enabled = false;
                btnReloadLyrics.Enabled = false;
                btnSpellCheck.Enabled = false;
                lblCustom1.Enabled = false;
                txtCustom1.Enabled = false;
                lblCustom2.Enabled = false;
                txtCustom2.Enabled = false;
                lblCustom3.Enabled = false;
                txtCustom3.Enabled = false;
                lblCustom4.Enabled = false;
                txtCustom4.Enabled = false;
                lblCustom5.Enabled = false;
                txtCustom5.Enabled = false;
                lblCustom6.Enabled = false;
                txtCustom6.Enabled = false;
            }
            else
            {
                if (list.SelectedItems.Count == 0)
                {
                    btnNext.Enabled = false;
                    btnPrevious.Enabled = false;
                    btnPrevNoSave.Enabled = false;
                    btnNextNoSave.Enabled = false;
                    btnPreview.Enabled = false;
                    btnCopyArtist.Enabled = false;
                    txtArtist.Enabled = false;
                    btnCopyAlbum.Enabled = false;
                    txtAlbum.Enabled = false;
                    btnCopyName.Enabled = false;
                    txtName.Enabled = false;
                    btnCopyArtistName.Enabled = false;
                    btnSearch.Enabled = false;
                    btnCopy.Enabled = false;
                    btnPaste.Enabled = false;
                    btnSelectAll.Enabled = false;
                    btnClear.Enabled = false;
                    btnSave.Enabled = true;
                    strRating.Enabled = false;
                    btnAutoCorrect.Enabled = false;
                    btnSpacing.Enabled = false;
                    btnCapitalization.Enabled = false;
                    btnDecreaseIndent.Enabled = false;
                    btnFixLineFeeds.Enabled = false;
                    btnStripBrackets.Enabled = false;
                    btnHeaderFooter.Enabled = false;
                    btnFixQuotes.Enabled = false;
                    btnIncreaseIndent.Enabled = false;
                    btnInstrumental.Enabled = false;
                    btnReloadLyrics.Enabled = false;
                    btnSpellCheck.Enabled = false;
                    lblCustom1.Enabled = false;
                    txtCustom1.Enabled = false;
                    lblCustom2.Enabled = false;
                    txtCustom2.Enabled = false;
                    lblCustom3.Enabled = false;
                    txtCustom3.Enabled = false;
                    lblCustom4.Enabled = false;
                    txtCustom4.Enabled = false;
                    lblCustom5.Enabled = false;
                    txtCustom5.Enabled = false;
                    lblCustom6.Enabled = false;
                    txtCustom6.Enabled = false;
                }
                else
                {
                    btnPreview.Enabled = true;
                    btnCopyArtist.Enabled = true;
                    txtArtist.Enabled = true;
                    btnCopyAlbum.Enabled = true;
                    txtAlbum.Enabled = true;
                    btnCopyName.Enabled = true;
                    txtName.Enabled = true;
                    btnCopyArtistName.Enabled = true;
                    btnSearch.Enabled = _searchProviders.Length > 0;
                    btnPrevNoSave.Enabled = true;               
                    btnSelectAll.Enabled = true;
                    btnClear.Enabled = true;
                    btnSave.Enabled = true;
                    strRating.Enabled = true;
                    btnAutoCorrect.Enabled = true;
                    btnBatchCorrect.Enabled = true;
                    btnSpacing.Enabled = true;
                    btnCapitalization.Enabled = true;
                    btnDecreaseIndent.Enabled = true;
                    btnFixLineFeeds.Enabled = true;
                    btnHeaderFooter.Enabled = true;
                    btnFixQuotes.Enabled = true;
                    btnIncreaseIndent.Enabled = true;
                    btnInstrumental.Enabled = true;
                    btnReloadLyrics.Enabled = true;
                    btnSpellCheck.Enabled = true;

                    PopulateCustomFields();

                    if (!_brackets && !_braces && !_parenthesis)
                        btnStripBrackets.Enabled = false;
                    else
                        btnStripBrackets.Enabled = true;

                    if (Clipboard.GetText() != "")
                        btnPaste.Enabled = true;

                    if ((list.Items.Count - 1) == list.SelectedIndices[0])
                    {
                        btnNext.Enabled = false;
                        btnNextNoSave.Enabled = false;
                    }
                    else
                    {
                        btnNext.Enabled = true;
                        btnNextNoSave.Enabled = true;
                    }

                    if (list.SelectedIndices[0] == 0)
                    {
                        btnPrevious.Enabled = false;
                        btnPrevNoSave.Enabled = false;
                    }
                    else
                    {
                        btnPrevious.Enabled = true;
                        btnPrevNoSave.Enabled = true;
                    }
                }
            }

            if (previewing)
                btnReturn.Enabled = true;
            else
                btnReturn.Enabled = false;

            //MessageBox.Show("DEBUG: Leaving setButtons");
        }

        #endregion

        #region Options

        private void SetDefaultOptions()
        {
            _appPath = "";

            _useColors = false;
            _hasLyricsColor = Color.Black;
            _noLyricsColor = Color.Black;
            _updatedLyricsColor = Color.Black;
            _colorLegend = false;

            _saveStatus = false;
            _statusFieldExists = false;
            _statusColor = false;

            _cleanSpacing = true;
            _cleanSpacingMethod = CleanSpacingMethods.RemoveExtraWhitespaceLeaveStanzas;

            _fixCapitalization = true;
            _capitalizationMethod = CapitalizationsMethods.SentenceCase;

            _fixLF = true;
            _fixQuotes = false;
            _stripBracketedText = false;

            _changeIndentation = false;
            _indentationMethod = IndentationMethods.Increase;
            _indentSize = 5;

            _checkSpelling = true;

            _addHeader = false;
            _header = "[Begin Lyrics]\r\n";
            _addFooter = false;
            _footer = "\r\n[End Lyrics]";

            _instrumental = "[Instrumental]";

            _brackets = true;
            _braces = false;
            _parenthesis = false;

            _dictionaryFile = "en-US.dic";

            _custom1 = "";
            _custom2 = "";
            _custom3 = "";
            _custom4 = "";
            _custom5 = "";
            _custom6 = "";

            _c1ReadOnly = false;
            _c2ReadOnly = false;
            _c3ReadOnly = false;
            _c4ReadOnly = false;
            _c5ReadOnly = false;
            _c6ReadOnly = false;

            _artistReadOnly = false;
            _albumReadOnly = false;
            _nameReadOnly = false;

            _filterImages = false;
            _filterVideo = false;
            _filterUpdated = false;
            
            _remember = true;
            _prompt = false;
            _useLyricsBrowser = true;
            _showToolTips = true;

            lastCapCommand = 0;
            lastSpacingCommand = 0;
            lastHeaderFooterCommand = 0;
            lastInstrumentalCommand = 0;

            sortedColumn = 0;
            sortedAscending = true;
        }

        private void btnOptions_Click(object sender, EventArgs e)
        {
            if (!_optionsOpen)
            {

                IMJFieldsAutomation fieldsReference;
                IMJFieldAutomation fieldReference;

                fieldsReference = mediaCenterReference.GetFields();
                fieldArray = new string[fieldsReference.GetNumberFields()];

                for (int i = 0; i < fieldsReference.GetNumberFields(); i++)
                {
                    fieldReference = fieldsReference.GetField(i);
                    fieldArray[i] = fieldReference.GetName(false);
                }

                Array.Sort(fieldArray);

                optionsForm = new frmOptions(this);
                _optionsOpen = true;
                optionsForm.Show();
            }
            else
                optionsForm.Focus();
        }

        private void GetOptions()
        {
            //MessageBox.Show("DEBUG: Entering GetOptions");

            ModifyRegistry leRegistry = new ModifyRegistry();
            leRegistry.SubKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

            SetDefaultOptions();

            GetAppPath(leRegistry);

            SetFieldExists(TestForStatusField());

            SetColumnNames();
            SetColumnPositions(leRegistry);
            SetColumnWidths(leRegistry);

            //Save Status            
            GetSaveStatusOptions(leRegistry);

            //Use Colors
            GetUseColorsOptions(leRegistry);

            //Dictionary Location
            GetDictionaryOptions(leRegistry);

            GetSpacingOptions(leRegistry);
            GetCapitalizationOptions(leRegistry);
            GetIndentOptions(leRegistry);
            GetSpellingOptions(leRegistry);
            GetFixLFOptions(leRegistry);
            GetFixQuotesOptions(leRegistry);
            GetStripBracketedTextOptions(leRegistry);

            GetLegendOptions(leRegistry);

            GetHeaderFooterOptions(leRegistry);

            GetCustomFieldsOptions(leRegistry);
            GetStaticReadOnlyOptions(leRegistry);

            GetFilteringOptions(leRegistry);
            GetOtherOptions(leRegistry);

            GetAlwaysCapOptions();

            GetSearchProviders();
            AddDefaultSite(leRegistry);
            currentSearchProvider = GetLastSearchProvider(leRegistry, _searchProviders);

            GetSortOptions(leRegistry);

            GetLastCommandOptions(leRegistry);

            //MessageBox.Show("DEBUG: Leaving GetOptions");
        }

        private void GetAppPath(ModifyRegistry regOptions)
        {
            _appPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\Lyrics Editor";

            try
            {
                Directory.CreateDirectory(_appPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not create " + _appPath + ". Lyrics sites and capitalized words won't be saved." +
                    "\n\nError: " + ex.Message, "Lyrics Editor Error");
                _appPath = "";
            }
        }

        private bool TestForStatusField()
        {
            //MessageBox.Show("DEBUG: Entering TestForStatusField");

            IMJFieldsAutomation fields;
            IMJFieldAutomation field;
            bool foundStatusField = false;

            fields = mediaCenterReference.GetFields();

            for (int i = 0; i < fields.GetNumberFields(); i++)
            {
                field = fields.GetField(i);
                if (field.GetName(true) == "LTEStatus")
                {
                    foundStatusField = true;
                }
            }

            //MessageBox.Show("DEBUG: Leaving TestForStatusField");

            return foundStatusField;
        }

        private void GetSaveStatusOptions(ModifyRegistry regOptions)
        {
            if (regOptions.Read("SaveStatus") != null)
                SetSaveStatus(bool.Parse(regOptions.Read("SaveStatus")));
        }

        private void GetUseColorsOptions(ModifyRegistry regOptions)
        {
            if (regOptions.Read("UseColors") != null)
                SetUseColors(bool.Parse(regOptions.Read("UseColors")));

            if (_useColors)
                GetColorOptions(regOptions);
        }

        private void GetColorOptions(ModifyRegistry regOptions)
        {
            //MessageBox.Show("DEBUG: Entering GetColorOptions");

            if (regOptions.Read("HasLyricsColor") != null)
                _hasLyricsColor = Cambia.CoreLib.Snippets00001.HexStringToColor(regOptions.Read("HasLyricsColor"));

            if (regOptions.Read("NoLyricsColor") != null)
                _noLyricsColor = Cambia.CoreLib.Snippets00001.HexStringToColor(regOptions.Read("NoLyricsColor"));

            if (_statusColor)
                if (regOptions.Read("UpdatedLyricsColor") != null)
                    _updatedLyricsColor = Cambia.CoreLib.Snippets00001.HexStringToColor(regOptions.Read("UpdatedLyricsColor"));

            //MessageBox.Show("DEBUG: Leaving GetColorOptions");
        }

        private void SetColumnNames()
        {
            this.artistColumn.Text = "Artist";
            this.nameColumn.Text = "Name";
        }

        private void SetColumnPositions(ModifyRegistry regOptions)
        {
            //MessageBox.Show("DEBUG: Entering SetColumnPositions");

            if (regOptions.Read("ArtistColumnPosition") != null)
                artistPosition = int.Parse(regOptions.Read("ArtistColumnPosition"));
            else
            {
                artistPosition = 0;
                namePosition = 1;
            }

            if (regOptions.Read("NameColumnPosition") != null)
                namePosition = int.Parse(regOptions.Read("NameColumnPosition"));
            else
            {
                artistPosition = 0;
                namePosition = 1;
            }

            if (artistPosition > namePosition)
                this.lstvFileList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                    this.nameColumn,
                    this.artistColumn});
            else
                this.lstvFileList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                    this.artistColumn,
                    this.nameColumn});

            //MessageBox.Show("DEBUG: Leaving SetColumnPositions");
        }

        private void SetColumnWidths(ModifyRegistry regOptions)
        {
            //MessageBox.Show("DEBUG: Entering SetColumnWidths");

            if (regOptions.Read("NameColumnWidth") != null)
                this.nameColumn.Width = int.Parse(regOptions.Read("NameColumnWidth"));
            else
                this.nameColumn.Width = Scaled(110);

            if (regOptions.Read("ArtistColumnWidth") != null)
                this.artistColumn.Width = int.Parse(regOptions.Read("ArtistColumnWidth"));
            else
                this.artistColumn.Width = Scaled(90);

            FillLastColumn();

            //MessageBox.Show("DEBUG: Leaving SetColumnWidths");
        }

        private void GetDictionaryOptions(ModifyRegistry regOptions)
        {
            if (regOptions.Read("DictionaryFile") != null)
                _dictionaryFile = regOptions.Read("DictionaryFile");

            //Use the user's own dictionaries if there are any, otherwise the ones installed with the plugin
            string installedFolder = Path.GetDirectoryName(typeof(MainInterface).Assembly.Location) + @"\Dictionary\";
            string userFolder = _appPath + @"\Dictionary\";

            if (_appPath != "" && File.Exists(userFolder + _dictionaryFile))
                _dictionaryFolder = userFolder;
            else
                _dictionaryFolder = installedFolder;

            SpellCheckingDictionary.DictionaryFolder = _dictionaryFolder;
            SpellCheckingDictionary.DictionaryFile = _dictionaryFile;

            if (!File.Exists(SpellCheckingDictionary.DictionaryFolder + SpellCheckingDictionary.DictionaryFile))
            {
                MessageBox.Show("Dictionary file not found. Spellchecking is unavailable.");
                btnSpellCheck.Enabled = false;
            }
        }

        private void GetIndentOptions(ModifyRegistry regOptions)
        {
            if (regOptions.Read("ChangeIndentation") != null)
                _changeIndentation = bool.Parse(regOptions.Read("ChangeIndentation"));

            GetIndentationSize(regOptions);
            GetIndentationMethod(regOptions);
        }

        private void GetIndentationSize(ModifyRegistry regOptions)
        {
            if (regOptions.Read("IndentSize") != null)
                _indentSize = int.Parse(regOptions.Read("IndentSize"));
        }

        private void GetIndentationMethod(ModifyRegistry regOptions)
        {
            if (regOptions.Read("IndentationMethod") != null)
                _indentationMethod = ParseIndentMethod(regOptions.Read("IndentationMethod"));
        }

        private void GetLegendOptions(ModifyRegistry regOptions)
        {
            if (regOptions.Read("ShowLegend") != null)
                _colorLegend = bool.Parse(regOptions.Read("ShowLegend"));

        }

        private void GetHeaderFooterOptions(ModifyRegistry regOptions)
        {
            if (regOptions.Read("AddHeader") != null)
                _addHeader = bool.Parse(regOptions.Read("AddHeader"));

            if (regOptions.Read("AddFooter") != null)
                _addFooter = bool.Parse(regOptions.Read("AddFooter"));

            if (regOptions.Read("Header") != null)
                _header = regOptions.Read("Header");

            if (regOptions.Read("Footer") != null)
                _footer = regOptions.Read("Footer");
        }

        private void GetSpacingOptions(ModifyRegistry regOptions)
        {
            if (regOptions.Read("CleanSpacing") != null)
                _cleanSpacing = bool.Parse(regOptions.Read("CleanSpacing"));

            GetSpacingMethod(regOptions);
        }

        private void GetSpacingMethod(ModifyRegistry regOptions)
        {
            if (regOptions.Read("CleanSpacingMethod") != null)
                _cleanSpacingMethod = ParseSpacingMethod(regOptions.Read("CleanSpacingMethod"));
        }

        private void GetCapitalizationOptions(ModifyRegistry regOptions)
        {
            if (regOptions.Read("FixCapitalization") != null)
                _fixCapitalization = bool.Parse(regOptions.Read("FixCapitalization"));

            GetCapitalizationMethod(regOptions);
        }

        private void GetCapitalizationMethod(ModifyRegistry regOptions)
        {
            if (regOptions.Read("CapitalizationMethod") != null)
                _capitalizationMethod = ParseCapitalizationMethod(regOptions.Read("CapitalizationMethod"));
        }

        private void GetSpellingOptions(ModifyRegistry regOptions)
        {
            if (regOptions.Read("CheckSpelling") != null)
                _checkSpelling = bool.Parse(regOptions.Read("CheckSpelling"));
        }

        private void GetFixLFOptions(ModifyRegistry regOptions)
        {
            if (regOptions.Read("FixLF") != null)
                _fixLF = bool.Parse(regOptions.Read("FixLF"));
        }

        private void GetFixQuotesOptions(ModifyRegistry regOptions)
        {
            if (regOptions.Read("FixQuotes") != null)
                _fixQuotes = bool.Parse(regOptions.Read("FixQuotes"));
        }

        private void GetStripBracketedTextOptions(ModifyRegistry regOptions)
        {
            if (regOptions.Read("StripBracketedText") != null)
                _stripBracketedText = bool.Parse(regOptions.Read("StripBracketedText"));

            if (regOptions.Read("Brackets") != null)
                _brackets = bool.Parse(regOptions.Read("Brackets"));

            if (regOptions.Read("Braces") != null)
                _braces = bool.Parse(regOptions.Read("Brackets"));

            if (regOptions.Read("Parenthesis") != null)
                _parenthesis = bool.Parse(regOptions.Read("Parenthesis"));
        }

        private void GetCustomFieldsOptions(ModifyRegistry regOptions)
        {
            if (regOptions.Read("Custom1") != null)
                _custom1 = regOptions.Read("Custom1");
            if (regOptions.Read("Custom2") != null)
                _custom2 = regOptions.Read("Custom2");
            if (regOptions.Read("Custom3") != null)
                _custom3 = regOptions.Read("Custom3");
            if (regOptions.Read("Custom4") != null)
                _custom4 = regOptions.Read("Custom4");
            if (regOptions.Read("Custom5") != null)
                _custom5 = regOptions.Read("Custom5");
            if (regOptions.Read("Custom6") != null)
                _custom6 = regOptions.Read("Custom6");

            if (regOptions.Read("Custom1ReadOnly") != null)
                _c1ReadOnly = bool.Parse(regOptions.Read("Custom1ReadOnly"));
            if (regOptions.Read("Custom2ReadOnly") != null)
                _c2ReadOnly = bool.Parse(regOptions.Read("Custom2ReadOnly"));
            if (regOptions.Read("Custom3ReadOnly") != null)
                _c3ReadOnly = bool.Parse(regOptions.Read("Custom3ReadOnly"));
            if (regOptions.Read("Custom4ReadOnly") != null)
                _c4ReadOnly = bool.Parse(regOptions.Read("Custom4ReadOnly"));
            if (regOptions.Read("Custom5ReadOnly") != null)
                _c5ReadOnly = bool.Parse(regOptions.Read("Custom5ReadOnly"));
            if (regOptions.Read("Custom6ReadOnly") != null)
                _c6ReadOnly = bool.Parse(regOptions.Read("Custom6ReadOnly"));
        }

        private void GetFilteringOptions(ModifyRegistry regOptions)
        {
            if (regOptions.Read("FilterImages") != null)
                _filterImages = bool.Parse(regOptions.Read("FilterImages"));

            if (regOptions.Read("FilterVideo") != null)
                _filterVideo = bool.Parse(regOptions.Read("FilterVideo"));

            if (regOptions.Read("FilterUpdated") != null)
                _filterUpdated = bool.Parse(regOptions.Read("FilterUpdated"));
        }

        private void GetOtherOptions(ModifyRegistry regOptions)
        {
            if (regOptions.Read("Prompt") != null)
                _prompt = bool.Parse(regOptions.Read("Prompt"));

            if (regOptions.Read("Remember") != null)
                _remember = bool.Parse(regOptions.Read("Remember"));

            if (_remember)
            {
                if (regOptions.Read("LastPlaylist") != null)
                    lastPlaylist = regOptions.Read("LastPlaylist");
                else
                    lastPlaylist = "Playing Now";
            }
            else
                lastPlaylist = "Playing Now";

            if (regOptions.Read("UseLyricsBrowser") != null)
                _useLyricsBrowser = bool.Parse(regOptions.Read("UseLyricsBrowser"));

            if (regOptions.Read("ShowToolTips") != null)
                _showToolTips = bool.Parse(regOptions.Read("ShowToolTips"));

            if (regOptions.Read("Instrumental") != null)
                _instrumental = regOptions.Read("Instrumental");
        }

        private void PopulateCustomFields()
        {
            if (_custom1 != "")
            {
                lblCustom1.Enabled = true;
                txtCustom1.Enabled = true;
                lblCustom1.Text = _custom1;
                txtCustom1.ReadOnly = _c1ReadOnly;
            }
            else
            {
                lblCustom1.Text = "Custom 1";
                lblCustom1.Enabled = false;
                txtCustom1.Text = "";
                txtCustom1.Enabled = false;
            }

            if (_custom2 != "")
            {
                lblCustom2.Enabled = true;
                txtCustom2.Enabled = true;
                lblCustom2.Text = _custom2;
                txtCustom2.ReadOnly = _c2ReadOnly;
            }
            else
            {
                lblCustom2.Text = "Custom 2";
                lblCustom2.Enabled = false;
                txtCustom2.Text = "";
                txtCustom2.Enabled = false;
            }

            if (_custom3 != "")
            {
                lblCustom3.Enabled = true;
                txtCustom3.Enabled = true;
                lblCustom3.Text = _custom3;
                txtCustom3.ReadOnly = _c3ReadOnly;
            }
            else
            {
                lblCustom3.Text = "Custom 3";
                lblCustom3.Enabled = false;
                txtCustom3.Text = "";
                txtCustom3.Enabled = false;
            }

            if (_custom4 != "")
            {
                lblCustom4.Enabled = true;
                txtCustom4.Enabled = true;
                lblCustom4.Text = _custom4;
                txtCustom4.ReadOnly = _c4ReadOnly;
            }
            else
            {
                lblCustom4.Text = "Custom 4";
                lblCustom4.Enabled = false;
                txtCustom4.Text = "";
                txtCustom4.Enabled = false;
            }

            if (_custom5 != "")
            {
                lblCustom5.Enabled = true;
                txtCustom5.Enabled = true;
                lblCustom5.Text = _custom5;
                txtCustom5.ReadOnly = _c5ReadOnly;
            }
            else
            {
                lblCustom5.Text = "Custom 5";
                lblCustom5.Enabled = false;
                txtCustom5.Text = "";
                txtCustom5.Enabled = false;
            }

            if (_custom6 != "")
            {
                lblCustom6.Enabled = true;
                txtCustom6.Enabled = true;
                lblCustom6.Text = _custom6;
                txtCustom6.ReadOnly = _c6ReadOnly;
            }
            else
            {
                lblCustom6.Text = "Custom 6";
                lblCustom6.Enabled = false;
                txtCustom6.Text = "";
                txtCustom6.Enabled = false;
            }
        }

        private void ShowOptions()
        {
            ShowLegendColors();
            ToggleLegend(_colorLegend);
            ToggleLastUpdated();
            PopulateCustomFields();
            DoStaticReadOnlyOptions();
            SetSearchProviders();
            mnuSetThisInstrumental.Text = "Set this file to \"" + _instrumental + "\"";
            mnuSetThisInstrumental.ToolTipText = "Set this file to \"" + _instrumental + "\"";
            mnuSetAllInstrumental.Text = "Set all files in the list to \"" + _instrumental + "\"";
            mnuSetAllInstrumental.ToolTipText = "Set all files in the list to \"" + _instrumental + "\"";
            SetButtons(lstvFileList);
        }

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

        public void OptionsUpdated()
        {
            //MessageBox.Show("DEBUG: Entering OptionsUpdated");

            ModifyRegistry leRegistry = new ModifyRegistry();
            leRegistry.SubKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

            ShowOptions();
            GetLastCommandOptions(leRegistry);
            SpellCheckingDictionary.DictionaryFile = _dictionaryFile;
            GetAlwaysCapOptions();
            currentSearchProvider = GetLastSearchProvider(leRegistry, _searchProviders);
            SetSearchProviders();

            if (_colorsChanged || _filterUpdatedChanged || _toolTipsChanged)
            {
                int fileCount = GetList(cboPlaylists);

                if (lstvFileList.SelectedItems.Count > 0)
                {
                    selectedFileIndex = lstvFileList.SelectedIndices[0];
                    PopulateList(filesReference, ref lstvFileList);
                    lstvFileList.Items[selectedFileIndex].Selected = true;
                }
                else
                    PopulateList(filesReference, ref lstvFileList);

                UpdateGroupFileListCount(ref grpFileList, fileCount);
            }

            //MessageBox.Show("DEBUG: Leaving OptionsUpdated");
        }

        private void ToggleLegend(bool showLegend)
        {
            //MessageBox.Show("DEBUG: Entering ToggleLegend");

            if (showLegend)
            {
                if (_useColors)
                {
                    if (_saveStatus && _statusFieldExists && !_filterUpdated)
                    {
                        lblHasLyrics.Visible = false;
                        lblNoLyrics.Visible = false;
                        lblHasLyrics.Location = new System.Drawing.Point(Scaled(6), Scaled(19));
                        lblNoLyrics.Location = new System.Drawing.Point(Scaled(87), Scaled(19));
                        lblHasLyrics.Visible = true;
                        lblNoLyrics.Visible = true;
                        lblLyricsUpdated.Visible = true;
                        grpLegend.Visible = true;
                        lstvFileList.Height = grpFileList.Height - Scaled(114);
                    }
                    else
                    {
                        lblHasLyrics.Visible = false;
                        lblNoLyrics.Visible = false;
                        lblLyricsUpdated.Visible = false;
                        lblHasLyrics.Location = new System.Drawing.Point(Scaled(58), Scaled(19));
                        lblNoLyrics.Location = new System.Drawing.Point(Scaled(138), Scaled(19));
                        lblHasLyrics.Visible = true;
                        lblNoLyrics.Visible = true;
                        grpLegend.Visible = true;
                        lstvFileList.Height = grpFileList.Height - Scaled(114);
                    }
                }
                else
                {
                    lstvFileList.Height = ((btnPreview.Top - Scaled(6)) - lstvFileList.Top);
                    grpLegend.Visible = false;
                }
            }
            else
            {
                lstvFileList.Height = ((btnPreview.Top - Scaled(6)) - lstvFileList.Top);
                grpLegend.Visible = false;
            }

            //MessageBox.Show("DEBUG: Leaving ToggleLegend");
        }

        private void ToggleLastUpdated()
        {
            //The lyrics fill whatever space this leaves
            lblLastUpdated.Visible = _saveStatus;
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

        private void GetSearchProviders()
        {
            if (File.Exists(_appPath + @"\search.txt"))
            {
                FileStream file = new FileStream(_appPath + @"\search.txt", FileMode.Open, FileAccess.Read);
                StreamReader sr = new StreamReader(file);

                ArrayList tempArray = new ArrayList();

                while (!sr.EndOfStream)
                {
                    try
                    {
                        string name = sr.ReadLine();
                        string searchURL = sr.ReadLine();
                        bool stripSpaces = Boolean.Parse(sr.ReadLine());

                        SearchProvider sp = new SearchProvider(name, searchURL, stripSpaces);

                        tempArray.Add(sp);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Invalid entry in Search Provider List." +
                            "\n\nError: " + ex.Message, "Lyrics Editor Error");
                    }
                }

                sr.Close();
                file.Close();

                _searchProviders = new SearchProvider[tempArray.Count];

                for (int i = 0; i < tempArray.Count; i++)
                    _searchProviders[i] = (SearchProvider)tempArray[i];
            }
            else
                _searchProviders = new SearchProvider[0];

            Array.Sort(_searchProviders);
        }

        private void AddDefaultSite(ModifyRegistry regOptions)
        {
            //Only once, so that sites the user deletes don't come back
            if (regOptions.Read("DefaultSitesAdded") != null)
                return;

            SearchProvider google = Array.Find(_searchProviders, delegate(SearchProvider own) { return own.Name.Equals("Google", StringComparison.OrdinalIgnoreCase); });
            if (google == null)
            {
                google = new SearchProvider("Google", "https://www.google.com/search?q=[Artist]+-+[Name]+lyrics");
                AddNewSearchProvider(google);
            }

            if (GetLastSearchProvider(regOptions, _searchProviders) == null)
                regOptions.Write("SearchProvider", google.Name);

            if (_appPath != "")
            {
                SaveSearchProvidersOptions();
                regOptions.Write("DefaultSitesAdded", true);
            }
        }

        public void SetSearchProviders()
        {
            ctxtChooseSearch.Items.Clear();
            btnSearch.Text = "Search";

            for (int i = 0; i < _searchProviders.Length; i++)
                ctxtChooseSearch.Items.Add(_searchProviders[i].Name);

            if (ctxtChooseSearch.Items.Count == 0 || lstvFileList.SelectedItems.Count == 0)
                btnSearch.Enabled = false;
            else
                btnSearch.Enabled = true;

            if (ctxtChooseSearch.Items.Count == 1)
            {
                currentSearchProvider = _searchProviders[0];

                ModifyRegistry leRegistry = new ModifyRegistry();
                leRegistry.SubKey = "Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options";

                leRegistry.Write("SearchProvider", currentSearchProvider.Name);
            }

            if (currentSearchProvider != null)
                btnSearch.Text = "Search " + currentSearchProvider.Name;
        }

        private SearchProvider GetLastSearchProvider(ModifyRegistry regOptions, SearchProvider[] searchProviders)
        {
            if (regOptions.Read("SearchProvider") != null)
            {
                for (int i = 0; i < searchProviders.Length; i++)
                {
                    if (regOptions.Read("SearchProvider") == searchProviders[i].Name)
                        return searchProviders[i];
                }
                return null;
            }
            else
                return null;
        }

        private void GetLastCommandOptions(ModifyRegistry regOptions)
        {
            if (regOptions.Read("LastCapCommand") != null)
                lastCapCommand = int.Parse(regOptions.Read("LastCapCommand"));

            switch (lastCapCommand)
            {
                case 1:
                    btnCapitalization.Image = mnuSentenceCase.Image;
                    btnCapitalization.ImageTransparentColor = mnuSentenceCase.ImageTransparentColor;
                    btnCapitalization.ToolTipText = mnuSentenceCase.ToolTipText;
                    break;
                case 2:
                    btnCapitalization.Image = mnuTitleCase.Image;
                    btnCapitalization.ImageTransparentColor = mnuTitleCase.ImageTransparentColor;
                    btnCapitalization.ToolTipText = mnuTitleCase.ToolTipText;
                    break;
                case 3:
                    btnCapitalization.Image = mnuCapAll.Image;
                    btnCapitalization.ImageTransparentColor = mnuCapAll.ImageTransparentColor;
                    btnCapitalization.ToolTipText = mnuCapAll.ToolTipText;
                    break;
                case 4:
                    btnCapitalization.Image = mnuLowAll.Image;
                    btnCapitalization.ImageTransparentColor = mnuLowAll.ImageTransparentColor;
                    btnCapitalization.ToolTipText = mnuLowAll.ToolTipText;
                    break;
                default:
                    break;
            }

            if (regOptions.Read("LastSpacingCommand") != null)
                lastSpacingCommand = int.Parse(regOptions.Read("LastSpacingCommand"));

            switch (lastSpacingCommand)
            {
                case 1:
                    btnSpacing.Image = mnuRemoveAllExtraSpacing.Image;
                    btnSpacing.ImageTransparentColor = mnuRemoveAllExtraSpacing.ImageTransparentColor;
                    btnSpacing.ToolTipText = mnuRemoveAllExtraSpacing.ToolTipText;
                    break;
                case 2:
                    btnSpacing.Image = mnuRemoveExtraSpacingPreserveStanzas.Image;
                    btnSpacing.ImageTransparentColor = mnuRemoveExtraSpacingPreserveStanzas.ImageTransparentColor;
                    btnSpacing.ToolTipText = mnuRemoveExtraSpacingPreserveStanzas.ToolTipText;
                    break;
                default:
                    break;
            }

            if (regOptions.Read("LastHeaderFooterCommand") != null)
                lastHeaderFooterCommand = int.Parse(regOptions.Read("LastHeaderFooterCommand"));

            switch (lastHeaderFooterCommand)
            {
                case 1:
                    btnHeaderFooter.Image = mnuInsertHeader.Image;
                    btnHeaderFooter.ImageTransparentColor = mnuInsertHeader.ImageTransparentColor;
                    btnHeaderFooter.ToolTipText = mnuInsertHeader.ToolTipText;
                    break;
                case 2:
                    btnHeaderFooter.Image = mnuInsertFooter.Image;
                    btnHeaderFooter.ImageTransparentColor = mnuInsertFooter.ImageTransparentColor;
                    btnHeaderFooter.ToolTipText = mnuInsertFooter.ToolTipText;
                    break;
                case 3:
                    btnHeaderFooter.Image = mnuInsertHeaderFooter.Image;
                    btnHeaderFooter.ImageTransparentColor = mnuInsertHeaderFooter.ImageTransparentColor;
                    btnHeaderFooter.ToolTipText = mnuInsertHeaderFooter.ToolTipText;
                    break;
                default:
                    break;
            }

            if (regOptions.Read("LastInstrumentalCommand") != null)
                lastInstrumentalCommand = int.Parse(regOptions.Read("LastInstrumentalCommand"));

            switch (lastInstrumentalCommand)
            {
                case 0:
                    btnInstrumental.ToolTipText = "Sets lyrics to \"" + _instrumental + "\"";
                    break;
                case 1:
                    btnInstrumental.Image = mnuSetThisInstrumental.Image;
                    btnInstrumental.ImageTransparentColor = mnuSetThisInstrumental.ImageTransparentColor;
                    btnInstrumental.ToolTipText = mnuSetThisInstrumental.ToolTipText;
                    break;
                case 2:
                    btnInstrumental.Image = mnuSetAllInstrumental.Image;
                    btnInstrumental.ImageTransparentColor = mnuSetAllInstrumental.ImageTransparentColor;
                    btnInstrumental.ToolTipText = mnuSetAllInstrumental.ToolTipText;
                    break;
                default:
                    break;
            }
        }

        private void GetSortOptions(ModifyRegistry regOptions)
        {
            if (regOptions.Read("SortColumn") != null)
                sortedColumn = int.Parse(regOptions.Read("SortColumn"));

            if (regOptions.Read("SortOrder") != null)
                sortedAscending = bool.Parse(regOptions.Read("SortOrder"));
        }

        private void GetStaticReadOnlyOptions(ModifyRegistry regOptions)
        {
            if (regOptions.Read("ArtistReadOnly") != null)
                _artistReadOnly = bool.Parse(regOptions.Read("ArtistReadOnly"));

            if (regOptions.Read("AlbumReadOnly") != null)
                _albumReadOnly = bool.Parse(regOptions.Read("AlbumReadOnly"));

            if (regOptions.Read("NameReadOnly") != null)
                _nameReadOnly = bool.Parse(regOptions.Read("NameReadOnly"));
        }

        private void DoStaticReadOnlyOptions()
        {
            txtArtist.ReadOnly = _artistReadOnly;
            txtAlbum.ReadOnly = _albumReadOnly;
            txtName.ReadOnly = _nameReadOnly;
        }

        #endregion

        #region Timer

        private void tmrColumns_Tick(object sender, EventArgs e)
        {
            //MessageBox.Show("DEBUG: Entering timer1_Tick");

            timerTicks = timerTicks + 1;

            //Media Center doesn't recolor the plugin when the skin is switched, so check for that
            if (Visible && theme != null && !theme.IsCurrent(mediaCenterReference))
                ApplyTheme();

            //MessageBox.Show("DEBUG: Leaving timer1_Tick");
        }

        #endregion

        #region Undo Redo

        private void ClearUndoBuffer(ToolStripButton undoButton, ToolStripButton redoButton)
        {
            undoArray.Clear();
            ResetPointers();

            curAction = "Typing";
            prevAction = "";

            undoButton.Enabled = false;
            redoButton.Enabled = false;
        }

        private void BeginUndoBuffer(string content, ToolStripButton undoButton, ToolStripButton redoButton)
        {
            ClearUndoBuffer(undoButton, redoButton);
            UndoRedo undoElement = new UndoRedo(content);
            undoArray.Insert(0, undoElement);
        }

        private void ResetPointers()
        {
            undoPointer = 1;
            redoPointer = -1;
        }

        private void UpdateUndoBuffer(string content, ToolStripButton undoButton, ToolStripButton redoButton)
        {
            if (undoPointer == 1)
            {
                UndoRedo prevElement = (UndoRedo)undoArray[0];
                prevElement.Command = curAction;

                if (curAction == "Typing" && curAction == prevAction)
                    undoArray.RemoveAt(0);

                if (curAction != "Undo" && curAction != "Redo")
                {
                    UndoRedo curElement = new UndoRedo(content);
                    undoArray.Insert(0, curElement);
                }
            }
            else
            {
                if (curAction != "Undo" && curAction != "Redo")
                {
                    undoArray.RemoveRange(0, undoPointer - 1);
                    UndoRedo curElement = new UndoRedo(content);
                    undoArray.Insert(0, curElement);
                    ResetPointers();
                    redoButton.Enabled = false;
                }
            }

            prevAction = curAction;
            curAction = "Typing";

            if (undoArray.Count > 1)
                undoButton.Enabled = true;
            else
                undoButton.Enabled = false;
        }

        private void Undo(TextBox textBox, ToolStripButton undoButton, ToolStripButton redoButton)
        {
            curAction = "Undo";

            UndoRedo curUndo = (UndoRedo)undoArray[undoPointer];
            textBox.Text = curUndo.Content;

            UpdateUndoRedoPointers("Undo", undoButton, redoButton);
        }

        private void Redo(TextBox textBox, ToolStripButton undoButton, ToolStripButton redoButton)
        {
            curAction = "Redo";

            UndoRedo curRedo = (UndoRedo)undoArray[redoPointer];
            textBox.Text = curRedo.Content;

            UpdateUndoRedoPointers("Redo", undoButton, redoButton);
        }

        private void UpdateUndoRedoPointers(string action, ToolStripButton undoButton, ToolStripButton redoButton)
        {
            switch (action)
            {
                case "Undo":
                    undoPointer += 1;
                    redoPointer += 1;
                    break;
                case "Redo":
                    undoPointer -= 1;
                    redoPointer -= 1;
                    break;
                default:
                    break;
            }

            if (undoPointer == undoArray.Count)
            {
                undoButton.Enabled = false;
                undoToolStripMenuItem.Enabled = false;
            }
            else
            {
                undoButton.Enabled = true;
                undoToolStripMenuItem.Enabled = true;
            }

            if (redoPointer == -1)
            {
                redoButton.Enabled = false;
                redoToolStripMenuItem.Enabled = false;
            }
            else
            {
                redoButton.Enabled = true;
                redoToolStripMenuItem.Enabled = true;
            }
        }

        private void txtLyricsEditor_TextChanged(object sender, EventArgs e)
        {
            if (!opening)
                UpdateUndoBuffer(txtLyricsEditor.Text, btnUndo, btnRedo);
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            Undo(txtLyricsEditor, btnUndo, btnRedo);
        }

        private void btnRedo_Click(object sender, EventArgs e)
        {
            Redo(txtLyricsEditor, btnUndo, btnRedo);
        }

        #endregion

        int DMYToExcelSerialDate(int nDay, int nMonth, int nYear)
        {
            // DMY to Modified Julian calculatie with an extra substraction of 2415019.
            long nSerialDate = 
                    (int)(( 1461 * ( nYear + 4800 + (int)(( nMonth - 14 ) / 12) ) ) / 4) +
                    (int)(( 367 * ( nMonth - 2 - 12 * ( ( nMonth - 14 ) / 12 ) ) ) / 12) -
                    (int)((3 * ((int)((nYear + 4900 + (int)((nMonth - 14) / 12)) / 100))) / 4) +
                    nDay - 2415019 - 32075;

            return (int)nSerialDate;
        }

        private int ParseDate(string dateText, ref DateTime m)
        {
            try
            {
                m = DateTime.Parse(dateText);
                return 1;
            }
            catch
            {
                if (dateText.Length == 4)
                {
                    try
                    {
                        m = DateTime.Parse("1/1/" + dateText);
                        return 1;
                    }
                    catch
                    {
                        return 0;
                    }
                }
                else if (dateText.Length == 2)
                {
                    try
                    {
                        if (int.Parse(dateText) > 25)
                            m = DateTime.Parse("1/1/19" + dateText);
                        else
                            m = DateTime.Parse("1/1/20" + dateText);

                        return 1;
                    }
                    catch
                    {
                        return 0;
                    }
                }
                else
                {
                    return 0;
                }
            }
        }

        private void strRating_MouseClick(object sender, MouseEventArgs e)
        {
            fileReference.Rating = strRating.Stars;
        }
    }
}