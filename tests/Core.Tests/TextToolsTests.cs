using System.Text.RegularExpressions;
using LyricsEditor;
using Xunit;

public class TextToolsTests
{
    private static string Sentence(string text, params string[] words) => TextTools.SentenceCase(text, words, null);

    [Theory]
    [InlineData("HELLO THERE\r\nBE EXCELLENT. PARTY ON", "Hello there\r\nBe excellent. Party on")]
    [InlineData("a\n\u201cb", "A\n\u201cB")]
    [InlineData("99", "99")]
    [InlineData("", "")]
    [InlineData("\u3053\u3093\u306b\u3061\u306f", "\u3053\u3093\u306b\u3061\u306f")]
    [InlineData("[00:12.34]HEY YOU\r\n[00:15.00]OH", "[00:12.34]Hey you\r\n[00:15.00]Oh")]
    [InlineData("ends with (", "Ends with (")]
    public void Sentence_case(string text, string expected) => Assert.Equal(expected, Sentence(text));

    [Fact]
    public void Words_are_always_capitalized_as_given()
    {
        Assert.Equal("When I met AC/DC in San Dimas", Sentence("when i met ac/dc in san dimas", "AC/DC", "San Dimas", "I"));
        Assert.Equal("A dime for C++", Sentence("a dime for c++", "C++", "I"));
        Assert.Equal("Costs $1", Sentence("costs $1", "$1"));
    }

    [Theory]
    [InlineData("we met Bill McCoy down in San Dimas\r\nand i may march on", "We met Bill McCoy down in San Dimas\r\nAnd i may march on")]
    [InlineData("iPhone rings. 'til McCoy calls\r\nwe like NASA more", "iPhone rings. 'Til McCoy calls\r\nWe like NASA more")]
    [InlineData("so we said hello to Ted\r\nPARTY ON MY DUDES\r\nbe excellent", "So we said hello to Ted\r\nParty on my dudes\r\nBe excellent")]
    [InlineData("Ich gehe durch die Nacht und sehe das Licht", "Ich gehe durch die Nacht und sehe das Licht")]
    //Capitals that say nothing about names
    [InlineData("WE MET BILL MCCOY", "We met bill mccoy")]
    [InlineData("We Met Bill McCoy Down The Road", "We met bill mccoy down the road")]
    [InlineData("Walking in the Moonlight and the Rain", "Walking in the moonlight and the rain")]
    [InlineData("Oh I know I'm late", "Oh i know i'm late")]
    public void Helpful_capitals_are_kept(string text, string expected) => Assert.Equal(expected, Sentence(text));

    [Fact]
    public void Built_in_names_are_known()
    {
        string Case(string text, params string[] own) => TextTools.SentenceCase(text, own, new Names());
        Assert.Equal("From New York\r\nTo rock L.A., with AC/DC, la la la", Case("FROM NEW YORK\r\nTO ROCK L.A., WITH AC/DC, LA LA LA", "AC/DC"));
        Assert.Equal("At Alice\u2019s Restaurant I\u2019m fine", Case("AT ALICE\u2019S RESTAURANT I\u2019M FINE"));
        Assert.Equal("We went to london with Ted", Case("we went to london with Ted"));
        Assert.Equal("Meet LONDON", Case("meet london", "LONDON"));
        Assert.All(Names.BuiltIn, word => Assert.Equal("Oh " + word, Case("oh " + word.ToLower())));
    }

    //Answers like Windows does, which is how these came to be the examples
    private static readonly Dictionary<string, string> Suggestions = new()
    {
        ["zoe"] = "Zoe", ["mccoy"] = "McCoy", ["dublin"] = "Dublin", ["dubling"] = "doubling", ["lovin"] = "Lovin", ["shawty"] = "Shawty", ["fbi"] = "fib", ["nasa"] = "Nasa",
        ["vida"] = "Vida", ["loca"] = "local", ["corazon"] = "corazón", ["quiero"] = "query"
    };

    private static IReadOnlyList<Misspelling> Check(string text) =>
        Regex.Matches(text, "[^\n]+").Where(w => Suggestions.ContainsKey(w.Value))
            .Select(w => new Misspelling { Start = w.Index, Length = w.Length, Suggestions = [Suggestions[w.Value], "x"] }).ToList();

    [Theory]
    [InlineData("ZOE'S LOVIN' MCCOY IN DUBLIN'", "Zoe's lovin' McCoy in Dublin'")]
    [InlineData("shawty is lovin the nasa and fbi now with me", "Shawty is lovin the NASA and FBI now with me")]
    [InlineData("quiero la vida loca corazon", "Quiero la vida loca corazon")]
    [InlineData("we met zoe with Ted", "We met zoe with Ted")]
    public void The_spelling_checker_knows_names(string text, string expected) =>
        Assert.Equal(expected, TextTools.SentenceCase(text, [], new Names(Check)));

    [Fact]
    public void Names_are_only_asked_about_once_and_failing_is_harmless()
    {
        int asked = 0;
        Names names = new(text => { asked++; return Check(text); });
        for (int i = 0; i < 3; i++)
            Assert.Equal("Oh Zoe", TextTools.SentenceCase("OH ZOE", [], names));
        Assert.Equal(1, asked);

        names = new(_ => { asked++; throw new InvalidOperationException(); });
        for (int i = 0; i < 3; i++)
            Assert.Equal("Oh zoe in London", TextTools.SentenceCase("OH ZOE IN LONDON", [], names));
        Assert.Equal(2, asked);
    }

    [Theory]
    [InlineData("[Bill] party on [Ted] dude", " party on  dude")]
    [InlineData("[Verse]\r\nla la\r\n\r\n[Chorus] [x2]\r\nda da\r\n[End]", "la la\r\n\r\nda da")]
    [InlineData("[Verse]\nla\r\n[x2]\rda\n[End]", "la\rda")]
    [InlineData("a [b [c] d]", "a ")]
    [InlineData("[00:12.34]Hey [x2]", "[00:12.34]Hey ")]
    public void Strips_square_brackets(string text, string expected) => Assert.Equal(expected, TextTools.StripBrackets(text, true, false, false));

    [Fact]
    public void Strips_only_the_chosen_brackets()
    {
        Assert.Equal("[a] b ", TextTools.StripBrackets("[a] b (c)", false, false, true));
        Assert.Equal("[a] b (c)", TextTools.StripBrackets("[a] b (c){d}", false, true, false));
    }

    [Theory]
    [InlineData("  a  b \r\n\r\n\r\n\r\n\tc \t\r\nd\r\n\r\n", true, "a b\r\n\r\nc\r\nd")]
    [InlineData("  a  b \r\n\r\n\r\n\r\n\tc \t\r\nd\r\n\r\n", false, "a b\r\nc\r\nd")]
    [InlineData("a\n \n \n \nb", true, "a\r\n\r\nb")]
    public void Cleans_spacing(string text, bool keep, string expected) => Assert.Equal(expected, TextTools.CleanSpacing(text, keep));

    [Fact]
    public void Indents_and_outdents()
    {
        Assert.Equal("  a\r\n  b", TextTools.Indent("a\r\nb", 2));
        Assert.Equal("a\r\n b\r\nc", TextTools.Outdent("  a\r\n   b\r\nc", 2));
    }

    [Fact]
    public void Fixes_line_breaks_and_quotes()
    {
        Assert.Equal("a\r\nb\r\nc\r\nd\r\n\r\ne", TextTools.FixLineBreaks("a\nb\rc\r\nd\n\ne"));
        Assert.Equal("\"it's\" 'so'", TextTools.FixQuotes("\u201cit\u2019s&quot; \u2018so`"));
    }

    [Fact]
    public void Removes_timestamps() =>
        Assert.Equal("Hello you\r\n\r\nBye [x2]", TextTools.RemoveTimestamps("[ar:Bill]\n[ti:Song]\n[00:01.00] Hello <00:02.00> you\n[00:03.10]\n[01:03]Bye [x2]").Replace("Hello  you", "Hello you"));

    [Fact]
    public void Header_and_footer_need_lyrics()
    {
        Settings s = new();
        Assert.Equal("[Begin Lyrics]\r\nla\r\n[End Lyrics]", TextTools.Apply("headerFooter", "la", s, null));
        Assert.Equal("", TextTools.Apply("headerFooter", "", s, null));
    }

    [Fact]
    public void AutoCorrect_applies_the_chosen_tools()
    {
        Settings s = new() { StripBrackets = true, FixQuotes = true };
        Assert.Equal("It's on\r\n\r\nDude", TextTools.AutoCorrect("[Verse]\nIT\u2019S   ON\n\n\n\nDUDE ", s, null));
        Assert.Equal("a\nB", TextTools.AutoCorrect("a\nB", new Settings { CleanSpacing = false, FixCapitalization = false, FixLineBreaks = false }, null));
    }
}
