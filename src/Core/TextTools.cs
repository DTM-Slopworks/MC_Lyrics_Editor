using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace LyricsEditor
{
    /// <summary>
    /// The tools that clean up lyrics. They accept any kind of line break, and return Windows ones,
    /// which is what Media Center stores.
    /// </summary>
    public static class TextTools
    {
        private const string Break = "\r\n";

        //[01:23.45] or <01:23.45>, as used by synced lyrics
        private const string Time = @"\d+:\d\d(?:[.:]\d+)?";

        public static string FixLineBreaks(string text)
        {
            return Regex.Replace(text ?? "", "\r\n|\r|\n", Break);
        }

        /// <summary>Applies a tool by the name the interface knows it by.</summary>
        public static string Apply(string tool, string text, Settings settings)
        {
            text = FixLineBreaks(text);
            switch (tool)
            {
                case "autoCorrect": return AutoCorrect(text, settings);
                case "sentenceCase": return SentenceCase(text, settings.AlwaysCapitalize);
                case "titleCase": return TitleCase(text);
                case "upperCase": return text.ToUpper();
                case "lowerCase": return text.ToLower();
                case "removeAllSpacing": return CleanSpacing(text, false);
                case "removeSpacingKeepStanzas": return CleanSpacing(text, true);
                case "indent": return Indent(text, settings.IndentSize);
                case "outdent": return Outdent(text, settings.IndentSize);
                case "header": return AddHeader(text, settings.Header);
                case "footer": return AddFooter(text, settings.Footer);
                case "headerFooter": return AddFooter(AddHeader(text, settings.Header), settings.Footer);
                case "fixQuotes": return FixQuotes(text);
                case "stripSquare": return StripBrackets(text, true, false, false);
                case "stripCurly": return StripBrackets(text, false, true, false);
                case "stripRound": return StripBrackets(text, false, false, true);
                case "stripAll": return StripBrackets(text, true, true, true);
                case "removeTimestamps": return RemoveTimestamps(text);
                case "instrumental": return FixLineBreaks(settings.Instrumental);
                case "fixLineBreaks": return text;
                default: throw new ArgumentException("There is no tool called " + tool);
            }
        }

        public static string AutoCorrect(string text, Settings settings)
        {
            //Without this option, a file's unusual line breaks are only changed if a tool below has to
            if (settings.FixLineBreaks) text = FixLineBreaks(text);
            if (settings.FixQuotes) text = FixQuotes(text);
            if (settings.CleanSpacing) text = Apply(settings.SpacingMethod, text, settings);
            if (settings.FixCapitalization) text = Apply(settings.CapitalizationMethod, text, settings);
            if (settings.ChangeIndentation) text = Apply(settings.IndentationMethod, text, settings);
            if (settings.AddHeader) text = AddHeader(text, settings.Header);
            if (settings.AddFooter) text = AddFooter(text, settings.Footer);
            if (settings.StripBrackets) text = StripBrackets(text, settings.StripSquare, settings.StripCurly, settings.StripRound);
            return text;
        }

        public static string CleanSpacing(string text, bool keepStanzas)
        {
            text = FixLineBreaks(text).Trim();
            text = Regex.Replace(text, " {2,}", " ");
            text = Regex.Replace(text, @"[ \t]*\r\n[ \t]*", Break);
            return keepStanzas
                ? Regex.Replace(text, "(\r\n){3,}", Break + Break)
                : Regex.Replace(text, "(\r\n){2,}", Break);
        }

        public static string TitleCase(string text)
        {
            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase((text ?? "").ToLower());
        }

        /// <summary>
        /// Lowercases everything, then capitalizes the first letter of each line and of whatever
        /// follows the end of a sentence, a bracket or a quote. Last come the words the user always
        /// wants written one way.
        /// </summary>
        public static string SentenceCase(string text, IEnumerable<string> alwaysCapitalize)
        {
            if (string.IsNullOrEmpty(text))
                return "";

            const string endings = ".:\n!?)]}\"\u201d";
            const string skipped = " \"\u201c'\u2018-([{";

            char[] letters = text.ToLower().ToCharArray();
            int first = Array.FindIndex(letters, char.IsLetter);
            if (first >= 0)
                letters[first] = char.ToUpper(letters[first]);

            for (int i = 0; i < letters.Length - 1; i++)
            {
                if (endings.IndexOf(letters[i]) < 0)
                    continue;
                int next = i + 1;
                while (next < letters.Length - 1 && skipped.IndexOf(letters[next]) >= 0)
                    next++;
                letters[next] = char.ToUpper(letters[next]);
            }

            return CapitalizeWords(new string(letters), alwaysCapitalize);
        }

        private static string CapitalizeWords(string text, IEnumerable<string> words)
        {
            foreach (string word in (words ?? Enumerable.Empty<string>()).Select(w => (w ?? "").Trim()).Where(w => w != ""))
                text = Regex.Replace(text, @"(?<!\w)" + Regex.Escape(word) + @"(?!\w)", _ => word, RegexOptions.IgnoreCase);
            return text;
        }

        public static string Indent(string text, int size)
        {
            if (string.IsNullOrEmpty(text))
                return "";
            string spaces = new string(' ', size);
            return spaces + text.Replace(Break, Break + spaces);
        }

        public static string Outdent(string text, int size)
        {
            return size > 0 ? Regex.Replace(text ?? "", "(^|\r\n) {" + size + "}", "$1") : text;
        }

        public static string AddHeader(string text, string header)
        {
            return string.IsNullOrEmpty(text) ? "" : FixLineBreaks(header) + text;
        }

        public static string AddFooter(string text, string footer)
        {
            return string.IsNullOrEmpty(text) ? "" : text + FixLineBreaks(footer);
        }

        public static string FixQuotes(string text)
        {
            return Regex.Replace((text ?? "").Replace("&quot;", "\""), "[\u201c\u201d]", "\"")
                .Replace('\u2018', '\'').Replace('\u2019', '\'').Replace('`', '\'');
        }

        /// <summary>
        /// Removes each bracketed section, leaving the text around it alone. Lines that held nothing
        /// else are removed entirely. The times in synced lyrics aren't touched.
        /// </summary>
        public static string StripBrackets(string text, bool square, bool curly, bool round)
        {
            if (square) text = StripPairs(text, @"\[(?!" + Time + @"\])[^\[\]\r\n]*\]");
            if (curly) text = StripPairs(text, @"\{[^{}\r\n]*\}");
            if (round) text = StripPairs(text, @"\([^()\r\n]*\)");
            return text;
        }

        private static string StripPairs(string text, string pair)
        {
            //Odd parts are the line breaks
            string[] parts = Regex.Split(text ?? "", "(\r\n|\r|\n)");
            StringBuilder result = new StringBuilder();
            bool firstLine = true;

            for (int i = 0; i < parts.Length; i += 2)
            {
                string stripped = parts[i], previous;
                do
                {
                    previous = stripped;
                    stripped = Regex.Replace(stripped, pair, "");
                }
                while (stripped != previous);

                if (stripped != parts[i] && stripped.Trim() == "")
                    continue;
                if (!firstLine)
                    result.Append(parts[i - 1]);
                result.Append(stripped);
                firstLine = false;
            }
            return result.ToString();
        }

        /// <summary>Turns synced lyrics into plain ones.</summary>
        public static string RemoveTimestamps(string text)
        {
            text = FixLineBreaks(text);
            text = Regex.Replace(text, @"(^|\r\n)(?:\[(?:ar|ti|al|au|by|re|ve|tool|length|offset|#):[^\]\r\n]*\][ \t]*(?:\r\n|$))+", "$1", RegexOptions.IgnoreCase);
            return Regex.Replace(text, @"(?:\[" + Time + @"\]|<" + Time + ">) ?", "");
        }
    }
}
