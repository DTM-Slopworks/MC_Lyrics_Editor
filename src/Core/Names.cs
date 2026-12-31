using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace LyricsEditor
{
    /// <summary>
    /// Knows how names are written, for lyrics whose own capitals are no help. The words come from
    /// AlwaysCapitalize.txt and from the spelling checker, which corrects "london" to "London".
    /// </summary>
    public class Names
    {
        //As many words as the checker needs about a quarter of a second for if it knows none of them
        private const int BatchSize = 40;

        //Slang that Windows takes for names. It isn't needed for "lovin" and the like: see IsDroppedG.
        private static readonly HashSet<string> notNames = new HashSet<string> { "shawty" };

        private static readonly Lazy<Dictionary<string, string>> builtIn = new Lazy<Dictionary<string, string>>(ReadBuiltIn);
        private static readonly Lazy<Regex> builtInPattern = new Lazy<Regex>(() => new Regex(
            //Longest first, so that "New York" isn't taken for something shorter
            @"(?<!\w)(?:" + string.Join("|", builtIn.Value.Keys.OrderByDescending(w => w.Length).Select(w => Regex.Escape(w).Replace("'", "['\u2019]"))) + @")(?!\w)",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant));

        private readonly Func<string, IReadOnlyList<Misspelling>> check;
        private bool failed;

        //What the checker said: the same word if it's right, the name if it only needs capitals, or null if it's unknown
        private readonly Dictionary<string, string> known = new Dictionary<string, string>();

        /// <param name="check">Checks the spelling of a text, or null to use only the built-in words</param>
        public Names(Func<string, IReadOnlyList<Misspelling>> check = null)
        {
            this.check = check;
        }

        public static IEnumerable<string> BuiltIn { get { return builtIn.Value.Values; } }

        private static Dictionary<string, string> ReadBuiltIn()
        {
            using (Stream stream = typeof(Names).Assembly.GetManifestResourceStream("AlwaysCapitalize.txt"))
            using (StreamReader reader = new StreamReader(stream))
                return reader.ReadToEnd().Split('\r', '\n').Select(w => w.Trim()).Where(w => w != "").ToDictionary(w => w.ToLowerInvariant());
        }

        public static string CapitalizeBuiltIn(string text)
        {
            return builtInPattern.Value.Replace(text, match =>
            {
                string word = builtIn.Value[match.Value.Replace('\u2019', '\'').ToLowerInvariant()];
                return match.Value.Contains("\u2019") ? word.Replace('\'', '\u2019') : word;
            });
        }

        /// <summary>Looks up lowercase words, and gives those that are names with how they are written.</summary>
        public Dictionary<string, string> Find(IEnumerable<string> words)
        {
            Dictionary<string, string> found = new Dictionary<string, string>();
            if (check == null || failed)
                return found;

            List<string> all = words.Distinct().ToList();
            int unknown = 0;
            for (int i = 0; i < all.Count; i += BatchSize)
            {
                List<string> batch = all.Skip(i).Take(BatchSize).ToList();
                try
                {
                    Learn(batch.Concat(batch.Where(w => w.EndsWith("in")).Select(w => w + "g")));
                }
                catch (Exception)
                {
                    //Such as a language that isn't installed. Capitals can do without, and the spelling check itself tells the user.
                    failed = true;
                    return new Dictionary<string, string>();
                }

                unknown += batch.Count(w => known[w] == null);
                //Lyrics in a language other than the checker's, which would turn "vida" into "Vida"
                if (unknown * 3 > i + batch.Count)
                    return new Dictionary<string, string>();
                foreach (string word in batch)
                    if (known[word] != null && known[word] != word && !notNames.Contains(word) && !IsDroppedG(word))
                        found[word] = known[word];
            }
            return found;
        }

        /// <summary>Whether it is a word like "lovin", which Windows takes for a name. "berlin" isn't, because "berling" is no word.</summary>
        private bool IsDroppedG(string word)
        {
            return word.EndsWith("in") && known[word + "g"] == word + "g";
        }

        private void Learn(IEnumerable<string> words)
        {
            List<string> ask = words.Where(w => !known.ContainsKey(w)).Distinct().ToList();
            if (ask.Count == 0)
                return;

            string text = string.Join("\n", ask);
            Dictionary<int, Misspelling> mistakes = new Dictionary<int, Misspelling>();
            foreach (Misspelling mistake in check(text))
                mistakes[mistake.Start] = mistake;

            int start = 0;
            foreach (string word in ask)
            {
                Misspelling mistake;
                if (!mistakes.TryGetValue(start, out mistake))
                    known[word] = word;
                else
                {
                    string first = mistake.Length == word.Length ? mistake.Suggestions.FirstOrDefault() : null;
                    known[word] = string.Equals(first, word, StringComparison.OrdinalIgnoreCase) ? first : null;
                }
                start += word.Length + 1;
            }
        }
    }
}
