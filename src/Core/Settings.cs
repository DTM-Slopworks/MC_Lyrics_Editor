using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;

namespace LyricsEditor
{
    public class LyricsSite
    {
        public string Name { get; set; } = "";
        /// <summary>An address with [Artist], [Name] and [Album] where the track's own go</summary>
        public string Url { get; set; } = "";
        public bool RemoveSpaces { get; set; }

        public string AddressFor(string artist, string name, string album)
        {
            string address = Url
                .Replace("[Artist]", Prepare(artist))
                .Replace("[Name]", Prepare(name))
                .Replace("[Album]", Prepare(album));
            return AddPrefix(address);
        }

        private string Prepare(string value)
        {
            value = (value ?? "").ToLower().Replace("&", "and");
            return Uri.EscapeDataString(RemoveSpaces ? value.Replace(" ", "") : value);
        }

        public static string AddPrefix(string url)
        {
            url = (url ?? "").Trim();
            return url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
                ? url : "https://" + url;
        }
    }

    public class CustomField
    {
        public string Field { get; set; } = "";
        public bool ReadOnly { get; set; }
    }

    /// <summary>
    /// Everything the user can choose, kept as JSON. The methods are named after the tools in TextTools.
    /// </summary>
    public class Settings
    {
        //AutoCorrect
        public bool CleanSpacing { get; set; } = true;
        public string SpacingMethod { get; set; } = "removeSpacingKeepStanzas";
        public bool FixCapitalization { get; set; } = true;
        public string CapitalizationMethod { get; set; } = "sentenceCase";
        public bool ChangeIndentation { get; set; }
        public string IndentationMethod { get; set; } = "indent";
        public bool CheckSpelling { get; set; } = true;
        public bool FixLineBreaks { get; set; } = true;
        public bool FixQuotes { get; set; }
        public bool AddHeader { get; set; }
        public bool AddFooter { get; set; }
        public bool StripBrackets { get; set; }

        //Tools
        public List<string> AlwaysCapitalize { get; set; } = new List<string> { "I" };
        public string Header { get; set; } = "[Begin Lyrics]\r\n";
        public string Footer { get; set; } = "\r\n[End Lyrics]";
        public string Instrumental { get; set; } = "[Instrumental]";
        public int IndentSize { get; set; } = 5;
        public bool StripSquare { get; set; } = true;
        public bool StripCurly { get; set; }
        public bool StripRound { get; set; }
        /// <summary>Such as en-US, or empty for Windows' own language</summary>
        public string SpellingLanguage { get; set; } = "";

        //Finding lyrics
        public bool FindAutomatically { get; set; }
        public bool PreferSynced { get; set; }
        public bool UseBuiltInBrowser { get; set; } = true;
        public List<LyricsSite> Sites { get; set; } = new List<LyricsSite>
        {
            new LyricsSite { Name = "Genius", Url = "https://genius.com/search?q=[Artist]%20[Name]" },
            new LyricsSite { Name = "Google", Url = "https://www.google.com/search?q=[Artist]%20[Name]%20lyrics" }
        };

        //Color and status
        public bool UseColors { get; set; }
        public string HasLyricsColor { get; set; } = "#4caf50";
        public string NoLyricsColor { get; set; } = "#e57373";
        public string UpdatedLyricsColor { get; set; } = "#64b5f6";
        public bool ShowLegend { get; set; } = true;
        public bool SaveStatus { get; set; }
        /// <summary>Draw with the skin's own pictures, and not only its colors</summary>
        public bool SkinPictures { get; set; } = true;

        //Fields, filters and the rest
        public List<CustomField> CustomFields { get; set; } = new List<CustomField>();
        public bool ArtistReadOnly { get; set; }
        public bool AlbumReadOnly { get; set; }
        public bool NameReadOnly { get; set; }
        public bool HideImages { get; set; }
        public bool HideVideo { get; set; }
        public bool HideUpdated { get; set; }
        public bool AskBeforeSaving { get; set; }
        public bool RememberPlaylist { get; set; } = true;
        public bool ShowTooltips { get; set; } = true;

        /// <summary>What the interface remembers by itself, such as column widths and the last playlist</summary>
        public JObject Interface { get; set; } = new JObject();

        public static readonly JsonSerializerSettings Json = new JsonSerializerSettings
        {
            ContractResolver = new DefaultContractResolver { NamingStrategy = new CamelCaseNamingStrategy() },
            //Lists have defaults, which loading should replace and not add to
            ObjectCreationHandling = ObjectCreationHandling.Replace,
            DateParseHandling = DateParseHandling.None,
            NullValueHandling = NullValueHandling.Ignore,
            Formatting = Formatting.Indented
        };

        /// <summary>Puts values from outside back in range, so the rest of the editor can rely on them.</summary>
        public Settings Checked()
        {
            Settings defaults = new Settings();
            SpacingMethod = OneOf(SpacingMethod, defaults.SpacingMethod, "removeAllSpacing", "removeSpacingKeepStanzas");
            CapitalizationMethod = OneOf(CapitalizationMethod, defaults.CapitalizationMethod, "sentenceCase", "titleCase", "upperCase", "lowerCase");
            IndentationMethod = OneOf(IndentationMethod, defaults.IndentationMethod, "indent", "outdent");
            IndentSize = Math.Max(1, Math.Min(20, IndentSize));
            AlwaysCapitalize = AlwaysCapitalize.Select(w => (w ?? "").Trim()).Where(w => w != "").Distinct().OrderBy(w => w).ToList();
            Sites = Sites.Where(s => s != null && !string.IsNullOrWhiteSpace(s.Name) && !string.IsNullOrWhiteSpace(s.Url)).OrderBy(s => s.Name).ToList();
            CustomFields = CustomFields.Where(f => f != null && !string.IsNullOrEmpty(f.Field)).Take(6).ToList();
            return this;
        }

        private static string OneOf(string value, string otherwise, params string[] allowed)
        {
            return allowed.Contains(value) ? value : otherwise;
        }
    }

    /// <summary>Loads and saves settings in one folder.</summary>
    public class SettingsStore
    {
        private readonly string folder;
        private readonly Func<string, string> readOldSetting;
        private string FilePath { get { return Path.Combine(folder, "settings.json"); } }

        /// <param name="readOldSetting">Reads one of the registry values that version 2 used, or returns null</param>
        public SettingsStore(string folder, Func<string, string> readOldSetting)
        {
            this.folder = folder;
            this.readOldSetting = readOldSetting;
        }

        public Settings Load()
        {
            if (!File.Exists(FilePath))
                return ImportVersion2().Checked();
            try
            {
                return (JsonConvert.DeserializeObject<Settings>(File.ReadAllText(FilePath), Settings.Json) ?? new Settings()).Checked();
            }
            catch (JsonException)
            {
                //Keep the damaged file so nothing in it is lost, and start again
                File.Copy(FilePath, FilePath + ".damaged", true);
                return ImportVersion2().Checked();
            }
        }

        public void Save(Settings settings)
        {
            Directory.CreateDirectory(folder);
            string temporary = FilePath + ".new";
            File.WriteAllText(temporary, JsonConvert.SerializeObject(settings, Settings.Json));
            if (File.Exists(FilePath))
                File.Replace(temporary, FilePath, null);
            else
                File.Move(temporary, FilePath);
        }

        /// <summary>Version 2's settings are only read, so going back to it loses nothing.</summary>
        private Settings ImportVersion2()
        {
            Settings s = new Settings();
            s.CleanSpacing = Bool("CleanSpacing", s.CleanSpacing);
            s.SpacingMethod = Choice("CleanSpacingMethod", s.SpacingMethod, "RemoveAllExtraWhitspace", "removeAllSpacing", "RemoveExtraWhitespaceLeaveStanzas", "removeSpacingKeepStanzas");
            s.FixCapitalization = Bool("FixCapitalization", s.FixCapitalization);
            s.CapitalizationMethod = Choice("CapitalizationMethod", s.CapitalizationMethod, "SentenceCase", "sentenceCase", "TitleCase", "titleCase", "CapitalizeAll", "upperCase", "LowercaseAll", "lowerCase");
            s.ChangeIndentation = Bool("ChangeIndentation", s.ChangeIndentation);
            s.IndentationMethod = Choice("IndentationMethod", s.IndentationMethod, "Increase", "indent", "Decrease", "outdent");
            s.CheckSpelling = Bool("CheckSpelling", s.CheckSpelling);
            s.FixLineBreaks = Bool("FixLF", s.FixLineBreaks);
            s.FixQuotes = Bool("FixQuotes", s.FixQuotes);
            s.AddHeader = Bool("AddHeader", s.AddHeader);
            s.AddFooter = Bool("AddFooter", s.AddFooter);
            s.StripBrackets = Bool("StripBracketedText", s.StripBrackets);

            s.Header = readOldSetting("Header") ?? s.Header;
            s.Footer = readOldSetting("Footer") ?? s.Footer;
            s.Instrumental = readOldSetting("Instrumental") ?? s.Instrumental;
            s.IndentSize = Int("IndentSize", s.IndentSize);
            s.StripSquare = Bool("Brackets", s.StripSquare);
            s.StripCurly = Bool("Braces", s.StripCurly);
            s.StripRound = Bool("Parenthesis", s.StripRound);
            s.UseBuiltInBrowser = Bool("UseLyricsBrowser", s.UseBuiltInBrowser);

            s.UseColors = Bool("UseColors", s.UseColors);
            s.HasLyricsColor = Color("HasLyricsColor", s.HasLyricsColor);
            s.NoLyricsColor = Color("NoLyricsColor", s.NoLyricsColor);
            s.UpdatedLyricsColor = Color("UpdatedLyricsColor", s.UpdatedLyricsColor);
            s.ShowLegend = Bool("ShowLegend", s.ShowLegend);
            s.SaveStatus = Bool("SaveStatus", s.SaveStatus);

            for (int i = 1; i <= 6; i++)
                s.CustomFields.Add(new CustomField { Field = readOldSetting("Custom" + i) ?? "", ReadOnly = Bool("Custom" + i + "ReadOnly", false) });
            s.ArtistReadOnly = Bool("ArtistReadOnly", false);
            s.AlbumReadOnly = Bool("AlbumReadOnly", false);
            s.NameReadOnly = Bool("NameReadOnly", false);
            s.HideImages = Bool("FilterImages", false);
            s.HideVideo = Bool("FilterVideo", false);
            s.HideUpdated = Bool("FilterUpdated", false);
            s.AskBeforeSaving = Bool("Prompt", s.AskBeforeSaving);
            s.RememberPlaylist = Bool("Remember", s.RememberPlaylist);
            s.ShowTooltips = Bool("ShowToolTips", s.ShowTooltips);

            string playlist = readOldSetting("LastPlaylist"), site = readOldSetting("SearchProvider");
            if (playlist != null) s.Interface["playlist"] = playlist;
            if (site != null) s.Interface["site"] = site;

            List<string> words = Lines("alwayscap.txt");
            if (words.Count > 0) s.AlwaysCapitalize = words;

            //Three lines for each site: name, address, and whether to remove spaces
            List<string> lines = Lines("search.txt");
            List<LyricsSite> sites = new List<LyricsSite>();
            for (int i = 0; i + 2 < lines.Count; i += 3)
                sites.Add(new LyricsSite { Name = lines[i], Url = lines[i + 1], RemoveSpaces = lines[i + 2].Trim().Equals("True", StringComparison.OrdinalIgnoreCase) });
            foreach (LyricsSite site2 in sites)
                s.Sites.RemoveAll(existing => existing.Name.Equals(site2.Name, StringComparison.OrdinalIgnoreCase));
            s.Sites.AddRange(sites);
            return s;
        }

        private List<string> Lines(string file)
        {
            string path = Path.Combine(folder, file);
            return File.Exists(path) ? File.ReadAllLines(path).ToList() : new List<string>();
        }

        private bool Bool(string name, bool otherwise)
        {
            bool value;
            return bool.TryParse(readOldSetting(name), out value) ? value : otherwise;
        }

        private int Int(string name, int otherwise)
        {
            int value;
            return int.TryParse(readOldSetting(name), NumberStyles.Integer, CultureInfo.InvariantCulture, out value) ? value : otherwise;
        }

        private string Color(string name, string otherwise)
        {
            string value = (readOldSetting(name) ?? "").TrimStart('#');
            return System.Text.RegularExpressions.Regex.IsMatch(value, "^[0-9a-fA-F]{6}$") ? "#" + value.ToLowerInvariant() : otherwise;
        }

        private string Choice(string name, string otherwise, params string[] pairs)
        {
            string value = readOldSetting(name);
            for (int i = 0; i < pairs.Length; i += 2)
                if (pairs[i].Equals(value, StringComparison.OrdinalIgnoreCase))
                    return pairs[i + 1];
            return otherwise;
        }
    }
}
