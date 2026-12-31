using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace LyricsEditor
{
    public class Misspelling
    {
        public int Start { get; set; }
        public int Length { get; set; }
        public IReadOnlyList<string> Suggestions { get; set; }
    }

    internal static class Json
    {
        /// <summary>Leaves text that looks like a date alone, unlike JToken.Parse.</summary>
        public static JToken Parse(string json)
        {
            using (JsonTextReader reader = new JsonTextReader(new System.IO.StringReader(json)) { DateParseHandling = DateParseHandling.None })
                return JToken.ReadFrom(reader);
        }
    }

    /// <summary>What the editor needs from Windows.</summary>
    public interface IShell
    {
        string ReadClipboard();
        void WriteClipboard(string text);
        void OpenInDefaultBrowser(string address);

        IReadOnlyList<string> SpellingLanguages();
        IReadOnlyList<Misspelling> CheckSpelling(string text, string language);
        void AddToDictionary(string word, string language);

        /// <summary>The built-in browser: open, back, forward, close, or bounds to place it over the interface.</summary>
        void Browse(string command, JObject parameters);
        /// <summary>The text selected on the page in the built-in browser.</summary>
        Task<string> BrowserSelection();
    }

    /// <summary>
    /// Answers the interface. It sends { id, method, params } and gets { id, result } or { id, error }
    /// back. Things it didn't ask for arrive as { event, data }.
    /// </summary>
    public class HostApi
    {
        private static readonly JsonSerializer Serializer = JsonSerializer.Create(Settings.Json);

        private readonly Editor editor;
        private readonly ILibrary library;
        private readonly IShell shell;
        private readonly SettingsStore store;
        private readonly SkinFolder skins;
        private readonly Action<string> send;
        private readonly Dictionary<string, Func<JObject, Task<object>>> methods;

        public SkinTheme Theme { get; private set; }
        /// <summary>Called before and after each request, with its name and how long it took, to log what is slow.</summary>
        public Action<string> Starting { get; set; } = method => { };
        public Action<string, TimeSpan> Finished { get; set; } = (method, time) => { };

        /// <summary>Called with which skin was found and how, for the log.</summary>
        public Action<string> SkinFound { get; set; } = text => { };

        public HostApi(Editor editor, ILibrary library, IShell shell, SettingsStore store, Action<string> send, SkinFolder skins = null)
        {
            this.editor = editor;
            this.library = library;
            this.shell = shell;
            this.store = store;
            this.send = send;
            this.skins = skins;
            Theme = SkinTheme.Read(library);
            LookUpNames();
            editor.Progress = (label, done, total) => SendEvent("progress", new { label, done, total });

            methods = new Dictionary<string, Func<JObject, Task<object>>>
            {
                ["start"] = p => Now(new
                {
                    settings = editor.Settings,
                    theme = Theme,
                    skin = ReadSkin(),
                    playlists = library.GetPlaylists(),
                    statusField = editor.StatusFieldExists,
                    previewing = library.Previewing,
                    version = typeof(HostApi).Assembly.GetName().Version.ToString(3)
                }),
                ["playlists"] = p => Now(library.GetPlaylists()),
                ["load"] = async p => await editor.Load((int)p["playlist"]),
                ["open"] = p => Now(editor.Open((int)p["track"])),
                ["describe"] = p => Now(editor.Describe((int)p["track"])),
                ["unsaved"] = p => { editor.Unsaved = p["edit"].Type == JTokenType.Null ? null : p["edit"].ToObject<TrackEdit>(Serializer); return Now(null); },
                ["save"] = p => Now(editor.Save(p["edit"].ToObject<TrackEdit>(Serializer))),
                ["rate"] = p => { editor.Rate((int)p["track"], (int)p["stars"]); return Now(null); },

                ["tool"] = p => Now(TextTools.Apply((string)p["tool"], (string)p["text"], editor.Settings, editor.Names)),
                ["batch"] = async p => await editor.Batch((string)p["action"], Ids(p)),
                ["undoBatch"] = async p => await editor.UndoBatch(),
                ["findMissing"] = async p => await editor.FindMissing(Ids(p)),
                ["cancel"] = p => { editor.Cancel(); return Now(null); },

                ["find"] = async p => await editor.Find((string)p["artist"], (string)p["name"], (double)p["duration"]),
                ["openSite"] = p =>
                {
                    LyricsSite site = editor.Settings.Sites.FirstOrDefault(s => s.Name == (string)p["site"])
                        ?? throw new InvalidOperationException("That lyrics site isn't in the list any more.");
                    string address = site.AddressFor((string)p["artist"], (string)p["name"], (string)p["album"]);
                    if (editor.Settings.UseBuiltInBrowser)
                        shell.Browse("open", new JObject { ["address"] = address });
                    else
                        shell.OpenInDefaultBrowser(address);
                    return Now(new { address, builtIn = editor.Settings.UseBuiltInBrowser });
                },
                ["browse"] = p => { shell.Browse((string)p["command"], p); return Now(null); },
                ["browserSelection"] = async p => await shell.BrowserSelection(),
                ["openOutside"] = p => { OpenOutside((string)p["address"]); return Now(null); },

                ["preview"] = p => { editor.Preview((int)p["track"]); return Now(library.Previewing); },
                ["return"] = async p => { await library.ReturnToPlayingNow(); return library.Previewing; },
                ["readClipboard"] = p => Now(shell.ReadClipboard()),
                ["writeClipboard"] = p => { shell.WriteClipboard((string)p["text"]); return Now(null); },

                ["spellingLanguages"] = p => Now(shell.SpellingLanguages()),
                ["spelling"] = p => Now(shell.CheckSpelling((string)p["text"], editor.Settings.SpellingLanguage)),
                ["learnWord"] = p => { shell.AddToDictionary((string)p["word"], editor.Settings.SpellingLanguage); return Now(null); },

                ["fields"] = p => { editor.ForgetFields(); return Now(library.GetFields().Distinct().OrderBy(f => f).ToList()); },
                ["createStatusField"] = p =>
                {
                    if (!editor.StatusFieldExists)
                        library.CreateField(Editor.StatusField);
                    editor.ForgetFields();
                    return Now(editor.StatusFieldExists);
                },
                //Null for just the colors
                ["skin"] = p => Now(ReadSkin()),
                ["saveSettings"] = p =>
                {
                    Settings settings = p["settings"].ToObject<Settings>(Serializer).Checked();
                    settings.Interface = editor.Settings.Interface;
                    store.Save(settings);
                    bool sameLanguage = settings.SpellingLanguage == editor.Settings.SpellingLanguage;
                    editor.Settings = settings;
                    if (!sameLanguage)
                        LookUpNames();
                    return Now(settings);
                },
                ["remember"] = p =>
                {
                    editor.Settings.Interface.Merge(p["values"]);
                    store.Save(editor.Settings);
                    return Now(null);
                }
            };
        }

        private static Task<object> Now(object value) { return Task.FromResult(value); }
        private static List<int> Ids(JObject p) { return p["tracks"].ToObject<List<int>>(); }

        private void OpenOutside(string address)
        {
            Uri uri;
            if (Uri.TryCreate(address, UriKind.Absolute, out uri) && (uri.Scheme == "http" || uri.Scheme == "https"))
                shell.OpenInDefaultBrowser(uri.AbsoluteUri);
        }

        public async Task Receive(string message)
        {
            JObject request = (JObject)Json.Parse(message);
            JToken id = request["id"];
            try
            {
                string method = (string)request["method"];
                Func<JObject, Task<object>> handler;
                if (!methods.TryGetValue(method ?? "", out handler))
                    throw new InvalidOperationException("The interface asked for something unknown: " + method);
                Starting(method);
                Stopwatch time = Stopwatch.StartNew();
                object result = await handler(request["params"] as JObject ?? new JObject());
                Finished(method, time.Elapsed);
                Send(new { id, result });
            }
            catch (Exception e)
            {
                Send(new { id, error = e.Message });
            }
        }

        private void LookUpNames()
        {
            editor.Names = new Names(text => shell.CheckSpelling(text, editor.Settings.SpellingLanguage));
        }

        /// <summary>Reads the skin again, and tells the interface if it has changed.</summary>
        public bool RefreshTheme()
        {
            if (Theme.IsCurrent(library) && (skins == null || !editor.Settings.SkinPictures || skins.IsCurrent))
                return false;
            Theme = SkinTheme.Read(library);
            SendEvent("theme", new { theme = Theme, skin = ReadSkin() });
            return true;
        }

        private SkinPictures ReadSkin()
        {
            if (skins == null || !editor.Settings.SkinPictures)
                return null;
            try
            {
                SkinPictures pictures = skins.Find(library)?.ReadPictures();
                SkinFound("Skin: " + skins.Found);
                return pictures;
            }
            catch (Exception e)
            {
                //The colors are always there to fall back on
                SkinFound("The skin's pictures could not be read: " + e);
                return null;
            }
        }

        /// <summary>Saves what the user was typing, for when the editor is hidden or closed.</summary>
        /// <param name="ask">Asks whether to save, and is only used if the user wants to be asked</param>
        public void SaveUnsaved(Func<bool> ask)
        {
            TrackEdit edit = editor.Unsaved;
            if (edit == null || !editor.Differs(edit))
                return;
            if (editor.Settings.AskBeforeSaving && !ask())
            {
                editor.Unsaved = null;
                SendEvent("discarded", new { edit.Id });
                return;
            }
            SendEvent("saved", new { edit, result = editor.Save(edit) });
        }

        public void SendEvent(string name, object data) { Send(new { @event = name, data }); }

        private void Send(object message) { send(JsonConvert.SerializeObject(message, Formatting.None, Settings.Json)); }
    }
}
