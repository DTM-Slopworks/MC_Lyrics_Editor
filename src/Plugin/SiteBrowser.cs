using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace LyricsEditor
{
    /// <summary>
    /// Shows lyrics sites over the part of the interface that is kept free for them. Sites get their
    /// own browser profile and no way to talk to the plugin.
    /// </summary>
    public class SiteBrowser
    {
        private readonly Control parent;
        private readonly Func<Task<CoreWebView2Environment>> environment;
        private WebView2 view;
        private Task starting;
        private bool open;
        private bool wanted = true;

        public event Action<string, bool, bool> StateChanged;
        public event Action<Exception> Failed;

        public SiteBrowser(Control parent, Func<Task<CoreWebView2Environment>> environment)
        {
            this.parent = parent;
            this.environment = environment;
        }

        public void Run(string command, JObject parameters)
        {
            switch (command)
            {
                case "open":
                    open = true;
                    Report(Open((string)parameters["address"]));
                    break;
                case "close":
                    open = false;
                    Place();
                    view?.CoreWebView2?.Navigate("about:blank");
                    break;
                case "back": view?.CoreWebView2?.GoBack(); break;
                case "forward": view?.CoreWebView2?.GoForward(); break;
                case "bounds":
                    bounds = new Rectangle((int)parameters["x"], (int)parameters["y"], (int)parameters["width"], (int)parameters["height"]);
                    wanted = (bool)parameters["visible"];
                    Place();
                    break;
                default: throw new ArgumentException("The browser has no command called " + command);
            }
        }

        /// <summary>For when the browser has failed. This can't be used afterwards.</summary>
        public void Close()
        {
            open = false;
            view?.Dispose();
            view = null;
        }

        private Rectangle bounds;

        private void Place()
        {
            if (view == null)
                return;
            view.Bounds = bounds;
            view.Visible = open && wanted && bounds.Width > 0 && bounds.Height > 0;
            if (view.Visible)
                view.BringToFront();
        }

        private async void Report(Task task)
        {
            try { await task; }
            catch (Exception e) { Failed?.Invoke(e); }
        }

        private async Task Open(string address)
        {
            Uri uri;
            if (!Uri.TryCreate(LyricsSite.AddPrefix(address), UriKind.Absolute, out uri))
                throw new InvalidOperationException("That isn't a web address.");

            if (starting == null || starting.IsFaulted)
                starting = Start();
            await starting;
            if (open)
                view.CoreWebView2.Navigate(uri.AbsoluteUri);
        }

        private async Task Start()
        {
            view?.Dispose();
            view = new WebView2 { Visible = false, Bounds = bounds };
            parent.Controls.Add(view);
            CoreWebView2Environment shared = await environment();
            CoreWebView2ControllerOptions options = shared.CreateCoreWebView2ControllerOptions();
            options.ProfileName = "Sites";
            await view.EnsureCoreWebView2Async(shared, options);

            CoreWebView2 core = view.CoreWebView2;
            core.Settings.IsWebMessageEnabled = false;
            core.Settings.AreHostObjectsAllowed = false;
            core.Settings.AreDevToolsEnabled = false;
            core.HistoryChanged += (s, e) => SendState();
            core.SourceChanged += (s, e) => SendState();
            core.NewWindowRequested += (s, e) =>
            {
                //Links that want their own window open here, and pop-ups nobody asked for don't open at all
                e.Handled = true;
                if (e.IsUserInitiated)
                    core.Navigate(e.Uri);
            };
            core.DownloadStarting += (s, e) => e.Cancel = true;
            Place();
        }

        private void SendState()
        {
            CoreWebView2 core = view.CoreWebView2;
            if (open)
                StateChanged?.Invoke(core.Source, core.CanGoBack, core.CanGoForward);
        }

        public async Task<string> Selection()
        {
            if (view?.CoreWebView2 == null)
                return "";
            string json = await view.CoreWebView2.ExecuteScriptAsync("String(getSelection())");
            return JsonConvert.DeserializeObject<string>(json) ?? "";
        }
    }
}
