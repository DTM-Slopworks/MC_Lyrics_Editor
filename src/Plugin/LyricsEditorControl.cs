using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Security.Authentication;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Win32;
using Newtonsoft.Json.Linq;

namespace LyricsEditor
{
    /// <summary>
    /// What Media Center creates and puts in its window. It finds the class by its ProgId, then calls
    /// Init. The interface itself is the web page in the ui folder, shown by Edge's WebView2.
    /// </summary>
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDispatch)]
    [ProgId("LyricsEditor_MCPlugin.CSLyricsEditor")]
    [Guid("EF4F7E27-9226-4D41-8A05-D790315F7B30")]
    public class LyricsEditorControl : UserControl, IShell
    {
        private const string Address = "https://lyrics-editor.example/";
        private const string OldSettings = @"Software\J. River\Media Jukebox\Plugins\Interface\Lyrics Editor\Options";
        private static readonly string InstallFolder = Path.GetDirectoryName(typeof(LyricsEditorControl).Assembly.Location);
        private static readonly string DataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Lyrics Editor");

        private readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 1000 };
        private SynchronizationContext context;
        private Task<CoreWebView2Environment> environment;
        private WebView2 view;
        private SiteBrowser sites;
        private HostApi api;
        private readonly List<DateTime> restarts = new List<DateTime>();
        private static bool loaderChosen;
        private bool started, wasVisible;

        /// <summary>Called by Media Center with its MJAutomation object.</summary>
        public void Init(object mediaCenter)
        {
            try
            {
                //Media Center runs the messages, so .NET doesn't set this up by itself
                context = new WindowsFormsSynchronizationContext();
                SynchronizationContext.SetSynchronizationContext(context);

                MediaCenterLibrary library = new MediaCenterLibrary(mediaCenter);
                library.TurnOffSkinning();
                SettingsStore store = new SettingsStore(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Lyrics Editor"), ReadOldSetting);
                LrcLib service = new LrcLib(new HttpClientHandler { SslProtocols = SslProtocols.Tls12 });
                api = new HostApi(new Editor(library, service, store.Load()), library, this, store, Send,
                    new SkinFolder(Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "Skins", "Standard View"), ReadSkinSetting));
                api.SkinFound = Log;
                api.Starting = method => ComObject.StartCounting();
                api.Finished = LogTime;
                ShowThemeColors();

                timer.Tick += (s, e) => Guard(Tick);
                timer.Start();

                if (IsHandleCreated) Start();
                else HandleCreated += (s, e) => Start();
            }
            catch (Exception e)
            {
                ShowFailure(e);
            }
        }

        private async void Start()
        {
            if (started)
                return;
            started = true;
            try
            {
                SynchronizationContext.SetSynchronizationContext(context);
                WebView2 opened = view = new WebView2 { Dock = DockStyle.Fill, DefaultBackgroundColor = BackColor };
                Controls.Add(view);
                await view.EnsureCoreWebView2Async(await GetEnvironment());

                CoreWebView2 core = view.CoreWebView2;
                Log("Opened version " + typeof(LyricsEditorControl).Assembly.GetName().Version + " with Edge " + core.Environment.BrowserVersionString);
                core.Settings.AreDevToolsEnabled = false;
                core.Settings.AreBrowserAcceleratorKeysEnabled = false;
                core.Settings.IsStatusBarEnabled = false;
                core.Settings.AreHostObjectsAllowed = false;
                core.SetVirtualHostNameToFolderMapping(new Uri(Address).Host, Path.Combine(InstallFolder, "ui"), CoreWebView2HostResourceAccessKind.DenyCors);
                core.NavigationStarting += (s, e) => e.Cancel = !e.Uri.StartsWith(Address, StringComparison.Ordinal);
                core.NewWindowRequested += (s, e) => e.Handled = true;
                core.WebMessageReceived += (s, e) => { if (e.Source.StartsWith(Address, StringComparison.Ordinal)) Receive(e.WebMessageAsJson); };
                core.ContextMenuRequested += AddToContextMenu;
                core.ProcessFailed += (s, e) =>
                {
                    Log(string.Format("The browser failed: {0}, {1}, exit code 0x{2:X8}", e.ProcessFailedKind, e.Reason, e.ExitCode));
                    //All of Edge is gone, and left like this the plugin would stay blank. The view can't be replaced inside its own event.
                    if (e.ProcessFailedKind == CoreWebView2ProcessFailedKind.BrowserProcessExited)
                        context.Post(_ => Restart(opened), null);
                    if (e.ProcessFailedKind == CoreWebView2ProcessFailedKind.RenderProcessExited)
                    {
                        Guard(SaveUnsaved);
                        core.Navigate(Address + "index.html");
                    }
                };

                sites = new SiteBrowser(this, GetEnvironment);
                sites.StateChanged += (address, canGoBack, canGoForward) => api.SendEvent("browser", new { address, canGoBack, canGoForward });
                sites.Failed += e => api.SendEvent("problem", e.Message);
                core.Navigate(Address + "index.html");
            }
            catch (Exception e)
            {
                ShowFailure(e);
            }
        }

        /// <summary>Opens the interface again after Edge has closed, which other programs that hook into it can cause.</summary>
        private async void Restart(WebView2 failed)
        {
            if (view != failed || IsDisposed || Disposing)
                return;
            view = null;
            environment = null;
            Guard(SaveUnsaved);
            Guard(() => sites?.Close());
            Guard(failed.Dispose);

            restarts.RemoveAll(time => DateTime.UtcNow - time > TimeSpan.FromMinutes(1));
            if (restarts.Count == 3)
            {
                ShowFailure(new InvalidOperationException("Microsoft Edge WebView2 keeps closing. A program that draws over other programs, such as RivaTuner Statistics Server, can cause this."));
                return;
            }
            restarts.Add(DateTime.UtcNow);

            //Gives what is left of the old browser time to let go of its files
            await Task.Delay(500);
            if (IsDisposed || Disposing)
                return;
            Log("Opening the interface again");
            started = false;
            Start();
        }

        private Task<CoreWebView2Environment> GetEnvironment()
        {
            if (environment == null)
            {
                //WebView2 refuses this once it has been used in the process
                if (!loaderChosen)
                    CoreWebView2Environment.SetLoaderDllFolderPath(Path.Combine(InstallFolder, "runtimes", IntPtr.Size == 8 ? "win-x64" : "win-x86", "native"));
                loaderChosen = true;
                environment = CoreWebView2Environment.CreateAsync(null, Path.Combine(DataFolder, "Browser"));
            }
            return environment;
        }

        #region Messages between the page and the plugin

        //So the log shows whether waiting is due to Media Center, the drive that the files are on, or the plugin
        private static void LogTime(string method, TimeSpan time)
        {
            if (method == "load" || method == "save" || method == "preview" || method == "return" || time.TotalMilliseconds > 250)
                Log(string.Format("{0} took {1:0} ms, {2}", method, time.TotalMilliseconds, ComObject.Counted));
        }

        private void Receive(string message)
        {
            //Answered later, in order, because opening a window from inside this event would block the browser
            context.Post(async _ =>
            {
                SynchronizationContext.SetSynchronizationContext(context);
                try { await api.Receive(message); }
                catch (Exception e) { Log(e.ToString()); }
            }, null);
        }

        private void Send(string message)
        {
            if (!IsDisposed && !Disposing)
                view?.CoreWebView2?.PostWebMessageAsJson(message);
        }

        private void AddToContextMenu(object sender, CoreWebView2ContextMenuRequestedEventArgs e)
        {
            if (!e.ContextMenuTarget.IsEditable || !e.ContextMenuTarget.HasSelection)
                return;
            string selected = e.ContextMenuTarget.SelectionText;
            CoreWebView2ContextMenuItem item = view.CoreWebView2.Environment.CreateContextMenuItem("Always capitalize this...", null, CoreWebView2ContextMenuItemKind.Command);
            item.CustomItemSelected += (s, args) => api.SendEvent("alwaysCapitalize", selected.Trim());
            e.MenuItems.Insert(0, item);
        }

        #endregion

        #region Being shown, hidden and closed

        private void Tick()
        {
            //Media Center can hide the window that the plugin is in, which .NET doesn't notice
            bool visible = IsHandleCreated && IsWindowVisible(Handle);
            if (wasVisible && !visible)
                SaveUnsaved();
            wasVisible = visible;
            if (visible && api.RefreshTheme())
                ShowThemeColors();
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (!Visible)
                Guard(SaveUnsaved);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            view?.Focus();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            Guard(SaveUnsaved);
            base.OnHandleDestroyed(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Guard(SaveUnsaved);
                timer.Dispose();
            }
            base.Dispose(disposing);
        }

        private void SaveUnsaved()
        {
            api?.SaveUnsaved(() => MessageBox.Show("The lyrics or details of a track have changed.\n\nSave the changes?", "Lyrics Editor",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes);
        }

        [DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr window);

        #endregion

        private void ShowThemeColors()
        {
            BackColor = ColorTranslator.FromHtml(api.Theme.Back);
            ForeColor = ColorTranslator.FromHtml(api.Theme.Text);
            if (view != null)
                view.DefaultBackgroundColor = BackColor;
        }

        private void ShowFailure(Exception e)
        {
            Log(e.ToString());
            Controls.Clear();
            LinkLabel label = new LinkLabel { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, ForeColor = ForeColor, LinkColor = ForeColor, Padding = new Padding(30) };
            if (e is WebView2RuntimeNotFoundException)
            {
                const string link = "Download it from Microsoft";
                label.Text = "Lyrics Editor needs Microsoft Edge WebView2, which isn't on this PC.\n\n" + link + ", then restart Media Center.";
                label.Links.Add(label.Text.IndexOf(link, StringComparison.Ordinal), link.Length);
                label.LinkClicked += (s, args) => OpenInDefaultBrowser("https://developer.microsoft.com/microsoft-edge/webview2/#download");
            }
            else
            {
                label.Text = "Lyrics Editor couldn't start.\n\n" + e.Message + "\n\nThe details are in " + LogPath;
                label.Links.Clear();
            }
            Controls.Add(label);
        }

        //Errors must not reach Media Center, which would close
        private static void Guard(Action action)
        {
            try { action(); }
            catch (Exception e) { Log(e.ToString()); }
        }

        private static string LogPath { get { return Path.Combine(DataFolder, "log.txt"); } }

        private static void Log(string text)
        {
            try
            {
                Directory.CreateDirectory(DataFolder);
                if (File.Exists(LogPath) && new FileInfo(LogPath).Length > 1000000)
                    File.Delete(LogPath);
                File.AppendAllText(LogPath, DateTime.Now.ToString("s") + " " + text + Environment.NewLine);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        /// <summary>Version 2 kept settings in the registry: for the user, or before 2.15 for the whole PC.</summary>
        private static string ReadOldSetting(string name)
        {
            foreach (Tuple<RegistryHive, RegistryView> place in new[]
            {
                Tuple.Create(RegistryHive.CurrentUser, RegistryView.Default),
                Tuple.Create(RegistryHive.LocalMachine, RegistryView.Registry64),
                Tuple.Create(RegistryHive.LocalMachine, RegistryView.Registry32)
            })
                using (RegistryKey root = RegistryKey.OpenBaseKey(place.Item1, place.Item2))
                using (RegistryKey key = root.OpenSubKey(OldSettings))
                {
                    object value = key?.GetValue(name);
                    if (value != null)
                        return value.ToString();
                }
            return null;
        }

        /// <summary>
        /// The skin that is on, or null. J. River's developer named this value for Media Center 14:
        /// https://yabb.jriver.com/interact/index.php/topic,53656.0.html
        /// </summary>
        private static string ReadSkinSetting()
        {
            string version = System.Text.RegularExpressions.Regex.Match(Application.ExecutablePath, @"Media Center \d+", System.Text.RegularExpressions.RegexOptions.RightToLeft).Value;
            if (version != "")
                foreach (string company in new[] { "J. River", "JRiver" })
                    using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\" + company + @"\" + version + @"\Properties"))
                    {
                        string value = key?.GetValue("Standard View Skin") as string;
                        if (!string.IsNullOrEmpty(value))
                            return value;
                    }
            return null;
        }

        #region IShell

        public string ReadClipboard() { return Clipboard.ContainsText() ? Clipboard.GetText() : ""; }

        public void WriteClipboard(string text)
        {
            if (!string.IsNullOrEmpty(text))
                Clipboard.SetText(text);
        }

        public void OpenInDefaultBrowser(string address) { Process.Start(address)?.Dispose(); }

        public IReadOnlyList<string> SpellingLanguages() { return WindowsSpelling.Languages(); }
        public IReadOnlyList<Misspelling> CheckSpelling(string text, string language) { return WindowsSpelling.Check(text, language); }
        public void AddToDictionary(string word, string language) { WindowsSpelling.Learn(word, language); }

        public void Browse(string command, JObject parameters) { sites.Run(command, parameters); }
        public Task<string> BrowserSelection() { return sites.Selection(); }

        #endregion
    }
}
