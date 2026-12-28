using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace LyricsEditor
{
    /// <summary>
    /// The spelling checker that is part of Windows. It has the languages installed in Windows
    /// Settings, and shares the user's added words with other programs.
    /// See https://learn.microsoft.com/windows/win32/intl/spell-checker-api
    /// </summary>
    public static class WindowsSpelling
    {
        public static IReadOnlyList<string> Languages()
        {
            return ReadAll(Factory().SupportedLanguages);
        }

        public static IReadOnlyList<Misspelling> Check(string text, string language)
        {
            List<Misspelling> found = new List<Misspelling>();
            if (string.IsNullOrWhiteSpace(text))
                return found;

            ISpellChecker checker = Checker(language);
            IEnumSpellingError errors = checker.ComprehensiveCheck(text);
            ISpellingError error;
            while (errors.Next(out error) == 0 && error != null)
            {
                int start = (int)error.StartIndex, length = (int)error.Length;
                found.Add(new Misspelling { Start = start, Length = length, Suggestions = ReadAll(checker.Suggest(text.Substring(start, length))) });
            }
            return found;
        }

        public static void Learn(string word, string language)
        {
            Checker(language).Add(word);
        }

        private static ISpellCheckerFactory Factory() { return (ISpellCheckerFactory)new SpellCheckerFactory(); }

        private static ISpellChecker Checker(string language)
        {
            ISpellCheckerFactory factory = Factory();
            string[] choices = string.IsNullOrEmpty(language) ? new[] { CultureInfo.CurrentUICulture.Name, "en-US" } : new[] { language };
            string supported = choices.FirstOrDefault(l => l != "" && factory.IsSupported(l));
            if (supported == null)
                throw new InvalidOperationException("Windows can't check the spelling of this language. Install it in Windows Settings, or choose another in Options.");
            return factory.CreateSpellChecker(supported);
        }

        private static List<string> ReadAll(IEnumString strings)
        {
            List<string> all = new List<string>();
            string[] one = new string[1];
            while (strings.Next(1, one, IntPtr.Zero) == 0)
                all.Add(one[0]);
            return all;
        }

        //Only the methods used here are complete. The others hold their place, since COM calls methods by position.

        [ComImport, Guid("7AB36653-1796-484B-BDFA-E74F1DB7C1DC")]
        private class SpellCheckerFactory { }

        [ComImport, Guid("8E018A9D-2415-4677-BF08-794EA61F94BB"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface ISpellCheckerFactory
        {
            IEnumString SupportedLanguages { get; }
            [return: MarshalAs(UnmanagedType.Bool)] bool IsSupported([MarshalAs(UnmanagedType.LPWStr)] string language);
            ISpellChecker CreateSpellChecker([MarshalAs(UnmanagedType.LPWStr)] string language);
        }

        [ComImport, Guid("B6FD0B71-E2BC-4653-8D05-F197E412770B"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface ISpellChecker
        {
            void LanguageTag();
            IEnumSpellingError Check([MarshalAs(UnmanagedType.LPWStr)] string text);
            IEnumString Suggest([MarshalAs(UnmanagedType.LPWStr)] string word);
            void Add([MarshalAs(UnmanagedType.LPWStr)] string word);
            void Ignore();
            void AutoCorrect();
            void GetOptionValue();
            void OptionIds();
            void Id();
            void LocalizedName();
            void AddSpellCheckerChanged();
            void RemoveSpellCheckerChanged();
            void GetOptionDescription();
            IEnumSpellingError ComprehensiveCheck([MarshalAs(UnmanagedType.LPWStr)] string text);
        }

        [ComImport, Guid("803E3BD4-2828-4410-8290-418D1D73C762"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IEnumSpellingError
        {
            [PreserveSig] int Next(out ISpellingError error);
        }

        [ComImport, Guid("B7C82D61-FBE8-4B47-9B27-6C0D2E0DE0A3"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface ISpellingError
        {
            uint StartIndex { get; }
            uint Length { get; }
        }
    }
}
