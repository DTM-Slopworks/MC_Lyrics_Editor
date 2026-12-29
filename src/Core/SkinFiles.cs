using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace LyricsEditor
{
    /// <summary>One picture of a skin, with how to stretch it. It can hold several states side by side.</summary>
    public class SkinPart
    {
        /// <summary>The file as a data address</summary>
        public string Image { get; set; }
        public int Images { get; set; }
        /// <summary>How many of the picture's pixels go in one pixel on a screen without scaling</summary>
        public double Scale { get; set; }
        /// <summary>The edges that aren't stretched: top, right, bottom and left, in the picture's pixels</summary>
        public int[] Edges { get; set; }
        public bool TileAcross { get; set; }
        public bool TileDown { get; set; }
    }

    /// <summary>What the interface needs to draw itself like a skin. Parts and colors that the skin lacks are left out.</summary>
    public class SkinPictures
    {
        public string Name { get; set; }
        public Dictionary<string, SkinPart> Parts { get; } = new Dictionary<string, SkinPart>();
        public Dictionary<string, string> Colors { get; } = new Dictionary<string, string>();
    }

    /// <summary>A Media Center skin, read from the main.xml and pictures in its folder.</summary>
    public class SkinFiles
    {
        private class Node
        {
            public string Tag;
            public readonly Dictionary<string, string> Attributes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            public readonly List<Node> Children = new List<Node>();

            public string this[string name] { get { string value; return Attributes.TryGetValue(name, out value) ? value : ""; } }
            public Node Child(string tag, string name = null)
            {
                return Children.FirstOrDefault(c => Same(c.Tag, tag) && (name == null || Same(c["Name"], name)));
            }
        }

        //The interface's names for the parts it draws
        private static readonly Dictionary<string, string> PartPaths = new Dictionary<string, string>
        {
            ["dialog"] = "FRAME/DialogBack",
            ["button"] = "FRAME/Button",
            ["edit"] = "FRAME/Edit/Background",
            ["combo"] = "FRAME/ComboBox/Background",
            ["arrow"] = "FRAME/ComboBox",
            ["check"] = "FRAME/CheckBox",
            ["radio"] = "FRAME/RadioButton",
            ["header"] = "LIST/HeaderBar",
            ["selection"] = "LIST/Selection",
            ["progressBack"] = "PROGRESSBAR/Back",
            ["progressFront"] = "PROGRESSBAR/Front",
            ["scrollCorner"] = "SCROLLBAR/Stump",
            ["scrollUp"] = "SCROLLBAR/VerticalUpArrow",
            ["scrollUpGlyph"] = "SCROLLBAR/VerticalUpArrowGlyph",
            ["scrollDown"] = "SCROLLBAR/VerticalDownArrow",
            ["scrollDownGlyph"] = "SCROLLBAR/VerticalDownArrowGlyph",
            ["scrollVertical"] = "SCROLLBAR/VerticalBackground",
            ["scrollVerticalHandle"] = "SCROLLBAR/VerticalHandle",
            ["scrollLeft"] = "SCROLLBAR/HorizontalLeftArrow",
            ["scrollLeftGlyph"] = "SCROLLBAR/HorizontalLeftArrowGlyph",
            ["scrollRight"] = "SCROLLBAR/HorizontalRightArrow",
            ["scrollRightGlyph"] = "SCROLLBAR/HorizontalRightArrowGlyph",
            ["scrollHorizontal"] = "SCROLLBAR/HorizontalBackground",
            ["scrollHorizontalHandle"] = "SCROLLBAR/HorizontalHandle"
        };

        private static readonly Dictionary<string, string[]> ColorPaths = new Dictionary<string, string[]>
        {
            ["page"] = new[] { "FRAME/DialogBack", "BackColor" },
            ["pageText"] = new[] { "FRAME", "Text" },
            ["button"] = new[] { "FRAME/Button", "Text" },
            ["buttonOver"] = new[] { "FRAME/Button", "OverText" },
            ["buttonPressed"] = new[] { "FRAME/Button", "PressedText" },
            ["buttonDisabled"] = new[] { "FRAME/Button", "DisabledText" },
            ["disabled"] = new[] { "FRAME", "DisabledText" },
            ["edit"] = new[] { "FRAME/Edit", "Text" },
            ["editBack"] = new[] { "FRAME/Edit", "Back" },
            ["combo"] = new[] { "FRAME/ComboBox", "Text" },
            ["comboBack"] = new[] { "FRAME/ComboBox", "Back" },
            ["header"] = new[] { "LIST/HeaderBar", "TextColor" },
            ["selection"] = new[] { "LIST", "SelectedText" }
        };

        private const int LargestFile = 4 << 20;
        private readonly string folder;
        private readonly Node root;

        public string Name { get { return Path.GetFileName(folder); } }

        private SkinFiles(string folder, Node root)
        {
            this.folder = folder;
            this.root = root;
        }

        /// <summary>Reads main.xml, or gives null if the folder has no usable one.</summary>
        public static SkinFiles Load(string folder)
        {
            try
            {
                FileInfo file = new FileInfo(Path.Combine(folder, "main.xml"));
                if (!file.Exists || file.Length > LargestFile)
                    return null;
                Node top = Parse(File.ReadAllText(file.FullName)).Child("MJMS");
                return top == null || top.Children.Count == 0 ? null : new SkinFiles(folder, top);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                return null;
            }
        }

        private static bool Same(string a, string b) { return string.Equals(a, b, StringComparison.OrdinalIgnoreCase); }

        //Not an XML parser, because most skins aren't valid XML: comments hold runs of dashes and attributes repeat
        private static Node Parse(string text)
        {
            text = Regex.Replace(text, "<!--.*?(-->|$)", "", RegexOptions.Singleline);
            Node root = new Node { Tag = "" };
            List<Node> open = new List<Node> { root };
            foreach (Match match in Regex.Matches(text, @"<(?<close>/)?(?<tag>[A-Za-z]\w*)(?<attributes>(?:""[^""]*""|'[^']*'|[^>""'])*)>"))
            {
                string tag = match.Groups["tag"].Value, attributes = match.Groups["attributes"].Value;
                if (match.Groups["close"].Success)
                {
                    int depth = open.FindLastIndex(n => Same(n.Tag, tag));
                    if (depth > 0)
                        open.RemoveRange(depth, open.Count - depth);
                    continue;
                }
                Node node = new Node { Tag = tag };
                foreach (Match attribute in Regex.Matches(attributes, @"([A-Za-z]\w*)\s*=\s*(?:""([^""]*)""|'([^']*)')"))
                    if (!node.Attributes.ContainsKey(attribute.Groups[1].Value))
                        node.Attributes[attribute.Groups[1].Value] = attribute.Groups[2].Success ? attribute.Groups[2].Value : attribute.Groups[3].Value;
                open[open.Count - 1].Children.Add(node);
                if (!attributes.TrimEnd().EndsWith("/", StringComparison.Ordinal))
                    open.Add(node);
            }
            return root;
        }

        private static double Number(string text, double otherwise)
        {
            double value;
            return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value) && value > 0 ? value : otherwise;
        }

        private Node Find(string path)
        {
            string[] steps = path.Split('/');
            Node node = root.Child(steps[0]);
            foreach (string step in steps.Skip(1))
            {
                if (node == null)
                    return null;
                //A group holds the same part in several sizes. The largest looks best on a scaled screen.
                node = node.Child("Entry", step) ??
                    node.Child("EntryGroup", step)?.Children.Where(c => Same(c.Tag, "Entry")).OrderByDescending(c => Number(c["Scale"], 1)).FirstOrDefault();
            }
            return node;
        }

        /// <summary>A color as red-green-blue, or null if the skin doesn't give one.</summary>
        public int? Color(string path, string attribute)
        {
            Node node = Find(path);
            string value = node?[attribute] ?? "";
            if (value == "")
                value = node?.Child("Colors")?[attribute] ?? "";
            int color;
            return value.Length == 6 && int.TryParse(value, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out color) ? color : (int?)null;
        }

        /// <summary>How well the skin fits the colors that Media Center gives: one point for each that's right, and one off for each that's wrong.</summary>
        public int Score(ILibrary library, out int wrong)
        {
            int right = 0;
            wrong = 0;
            foreach (string item in new[] { "List", "Tree" })
                foreach (string attribute in new[] { "Back", "Text", "SelectedBack", "SelectedText" })
                {
                    int? rgb = Color(item, attribute);
                    if (rgb == null)
                        continue;
                    int color = library.GetSkinColor(item, attribute + "Color");
                    if (color == ((rgb.Value & 255) << 16 | (rgb.Value & 0xFF00) | rgb.Value >> 16)) right++;
                    else wrong++;
                }
            return right - wrong;
        }

        public SkinPictures ReadPictures()
        {
            SkinPictures pictures = new SkinPictures { Name = Name };
            foreach (KeyValuePair<string, string> part in PartPaths)
            {
                SkinPart read = ReadPart(part.Value);
                if (read != null)
                    pictures.Parts[part.Key] = read;
            }
            foreach (KeyValuePair<string, string[]> path in ColorPaths)
            {
                int? color = Color(path.Value[0], path.Value[1]);
                //Skins use magenta for a color that is never seen
                if (color != null && color != 0xFF00FF)
                    pictures.Colors[path.Key] = "#" + color.Value.ToString("x6");
            }
            return pictures;
        }

        private SkinPart ReadPart(string path)
        {
            Node node = Find(path);
            string name = node?["Bitmap"] ?? "";
            string type;
            switch (Regex.Match(name, @"\.\w+$").Value.ToLowerInvariant())
            {
                case ".png": type = "png"; break;
                case ".jpg": case ".jpeg": type = "jpeg"; break;
                case ".gif": type = "gif"; break;
                case ".bmp": type = "bmp"; break;
                default: return null;
            }
            //A skin can't point outside its own folder
            if (name.IndexOfAny(new[] { '/', '\\', ':' }) >= 0)
                return null;

            byte[] bytes;
            try
            {
                FileInfo file = new FileInfo(Path.Combine(folder, name));
                if (!file.Exists || file.Length > LargestFile)
                    return null;
                bytes = File.ReadAllBytes(file.FullName);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is ArgumentException)
            {
                return null;
            }

            int[] margins = node["Margins"].Split(',').Select(Band).Concat(new int[4]).Take(4).ToArray();
            int[] columns = node["Columns"] == "" ? new[] { margins[0], margins[2] } : Ends(node["Columns"]);
            string rowsText = node["Rows"] == "" ? node["Row"] : node["Rows"];
            int[] rows = rowsText == "" ? new[] { margins[1], margins[3] } : Ends(rowsText);

            //Cells are named like a spreadsheet's. The older way calls nine pieces A to I, of which E is the middle.
            string modes = "," + (node["Cells"] + "," + node["DrawMode"]).ToUpperInvariant().Replace(" ", "") + ",";
            string middle = "," + (columns[0] > 0 || node["Columns"] == "" ? "B" : "A") + (rows[0] > 0 || rowsText == "" ? "2" : "1") + "-";
            Func<string, bool> has = mode => modes.Contains(middle + mode + ",") || modes.Contains(",REGION_E_" + mode + ",");
            return new SkinPart
            {
                Image = "data:image/" + type + ";base64," + Convert.ToBase64String(bytes),
                Images = Math.Max(1, (int)Number(node["NumberImages"], 1)),
                Scale = Number(node["Scale"], 1),
                Edges = new[] { rows[0], columns[1], rows[1], columns[0] },
                TileAcross = has("TILE") || has("HTILE"),
                TileDown = has("TILE") || has("VTILE")
            };
        }

        //What a band such as "4" keeps. One such as "?-Flex" stretches.
        private static int Band(string text)
        {
            int size;
            return int.TryParse(text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out size) ? size : 0;
        }

        private static int[] Ends(string bands)
        {
            string[] all = bands.Split(',');
            return all.Length == 1 ? new[] { 0, 0 } : new[] { Band(all[0]), Band(all[all.Length - 1]) };
        }
    }

    /// <summary>Media Center's folder of skins, and which of them is on.</summary>
    public class SkinFolder
    {
        private readonly string folder;
        private readonly Func<string> readSetting;
        private string setting;

        /// <param name="readSetting">Reads where Media Center says which skin is on, or returns null</param>
        public SkinFolder(string folder, Func<string> readSetting)
        {
            this.folder = folder;
            this.readSetting = readSetting;
        }

        /// <summary>How the skin was found, for the log</summary>
        public string Found { get; private set; } = "";

        public bool IsCurrent { get { return readSetting() == setting; } }

        /// <summary>
        /// The skin that is on, or null. Skins can share all their colors, so the setting comes first. But it's from
        /// inside Media Center and could be out of date, so it isn't believed if another skin fits the colors better, or if at least half of its own are wrong.
        /// </summary>
        public SkinFiles Find(ILibrary library)
        {
            setting = readSetting();
            Found = "no skin found in " + folder;
            if (!Directory.Exists(folder))
                return null;

            string[] named = (setting ?? "").Split('\\', '/');
            string[] folders = Directory.GetDirectories(folder);
            SkinFiles best = null;
            int bestScore = 0;
            foreach (string path in folders.OrderByDescending(f => named.Contains(Path.GetFileName(f), StringComparer.OrdinalIgnoreCase)))
            {
                SkinFiles skin = SkinFiles.Load(path);
                if (skin == null)
                    continue;
                bool isNamed = named.Contains(skin.Name, StringComparer.OrdinalIgnoreCase);
                int wrong, score = skin.Score(library, out wrong);
                if (isNamed && wrong == 0 && score >= 3)
                {
                    Found = skin.Name + ", from the setting";
                    return skin;
                }
                if (isNamed ? score > 0 || wrong == 0 : score >= 3 && score > bestScore)
                {
                    best = skin;
                    bestScore = score;
                    Found = skin.Name + (isNamed ? ", from the setting, though its colors don't all fit" : ", from its colors") + "; the setting is " + (setting ?? "missing");
                }
            }
            return best;
        }
    }
}
