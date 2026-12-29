using LyricsEditor;
using Xunit;

public class TextToolsTests
{
    private static string Sentence(string text, params string[] words) => TextTools.SentenceCase(text, words);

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
        Assert.Equal("[Begin Lyrics]\r\nla\r\n[End Lyrics]", TextTools.Apply("headerFooter", "la", s));
        Assert.Equal("", TextTools.Apply("headerFooter", "", s));
    }

    [Fact]
    public void AutoCorrect_applies_the_chosen_tools()
    {
        Settings s = new() { StripBrackets = true, FixQuotes = true };
        Assert.Equal("It's on\r\n\r\nDude", TextTools.AutoCorrect("[Verse]\nIT\u2019S   ON\n\n\n\nDUDE ", s));
        Assert.Equal("a\nB", TextTools.AutoCorrect("a\nB", new Settings { CleanSpacing = false, FixCapitalization = false, FixLineBreaks = false }));
    }
}
