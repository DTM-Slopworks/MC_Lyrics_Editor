using System.Drawing;
using System.Net;
using LyricsEditor;
using Newtonsoft.Json.Linq;
using Xunit;

public class SettingsTests
{
    private readonly string folder = Directory.CreateTempSubdirectory().FullName;

    [Fact]
    public void Version_2_settings_are_carried_over()
    {
        File.WriteAllLines(Path.Combine(folder, "alwayscap.txt"), ["San Dimas", "I"]);
        File.WriteAllLines(Path.Combine(folder, "search.txt"), ["genius", "https://genius.com/x/[Artist]", "False", "Other", "http://example.com/[Name]", "True"]);
        Dictionary<string, string> old = new()
        {
            ["CleanSpacingMethod"] = "RemoveAllExtraWhitspace", ["CapitalizationMethod"] = "CapitalizeAll", ["FixLF"] = "False", ["IndentSize"] = "3",
            ["Custom2"] = "Composer", ["Custom2ReadOnly"] = "True", ["HasLyricsColor"] = "00FF00", ["LastPlaylist"] = "Party", ["Brackets"] = "junk"
        };
        Settings s = new SettingsStore(folder, old.GetValueOrDefault).Load();
        Assert.Equal(("removeAllSpacing", "upperCase", false, 3), (s.SpacingMethod, s.CapitalizationMethod, s.FixLineBreaks, s.IndentSize));
        Assert.Equal(["genius", "Google", "Other"], s.Sites.Select(x => x.Name));
        Assert.Equal(["I", "San Dimas"], s.AlwaysCapitalize);
        Assert.Equal(("Composer", true), (s.CustomFields.Single().Field, s.CustomFields.Single().ReadOnly));
        Assert.Equal(("#00ff00", "Party", true), (s.HasLyricsColor, (string?)s.Interface["playlist"], s.StripSquare));
    }

    [Fact]
    public void Settings_survive_a_restart()
    {
        SettingsStore store = new(folder, _ => null);
        Settings s = store.Load();
        s.Sites.RemoveAt(0);
        s.AlwaysCapitalize.Clear();
        s.Header = "2011-01-01T00:00:00";
        store.Save(s);
        store.Save(s);
        Settings again = store.Load();
        Assert.Equal(["Google"], again.Sites.Select(x => x.Name));
        Assert.Empty(again.AlwaysCapitalize);
        Assert.Equal(s.Header, again.Header);
    }

    [Fact]
    public void Damaged_settings_are_kept_aside()
    {
        File.WriteAllText(Path.Combine(folder, "settings.json"), "{ oops");
        Assert.Equal(5, new SettingsStore(folder, _ => null).Load().IndentSize);
        Assert.Equal("{ oops", File.ReadAllText(Path.Combine(folder, "settings.json.damaged")));
    }

    [Theory]
    [InlineData("https://x.com/?q=[Artist]%20[Name]", false, "https://x.com/?q=bill%20and%20ted%20be%3F")]
    [InlineData("x.com/[Artist]/[Name]", true, "https://x.com/billandted/be%3F")]
    public void Site_addresses(string url, bool removeSpaces, string expected) =>
        Assert.Equal(expected, new LyricsSite { Url = url, RemoveSpaces = removeSpaces }.AddressFor("Bill & Ted", "Be?", ""));
}

public class LrcLibTests
{
    private class Handler(Func<string, (HttpStatusCode, string)> answer) : HttpMessageHandler
    {
        public List<string> Asked = new();
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            Asked.Add(request.RequestUri!.PathAndQuery);
            (HttpStatusCode code, string body) = answer(request.RequestUri.PathAndQuery);
            return Task.FromResult(new HttpResponseMessage(code) { Content = new StringContent(body) });
        }
    }

    private const string Song = """{"trackName":"Song","artistName":"Bill","albumName":"A","duration":180.5,"instrumental":false,"plainLyrics":"la","syncedLyrics":"[00:01.00] la"}""";

    [Fact]
    public async Task Matches_without_the_album_when_the_length_fits()
    {
        Handler handler = new(path => path.Contains("album_name") ? (HttpStatusCode.NotFound, "{}") : (HttpStatusCode.OK, Song));
        FoundLyrics found = await new LrcLib(handler).Match("Bill & Ted", "Song", "Greatest Hits", 180.4);
        Assert.Equal("la", found.Plain);
        Assert.Equal("/api/get?artist_name=Bill%20%26%20Ted&track_name=Song&duration=180", handler.Asked[1]);
    }

    [Fact]
    public async Task Does_not_guess_without_album_or_length()
    {
        Handler handler = new(_ => (HttpStatusCode.OK, Song));
        Assert.Null(await new LrcLib(handler).Match("Bill", "Song", "", 0));
        Assert.Empty(handler.Asked);
    }

    [Fact]
    public async Task Searches_again_without_extras_and_puts_the_right_length_first()
    {
        Handler handler = new(path => (HttpStatusCode.OK, path.Contains("Remaster") ? "[]" : $"[{Song.Replace("180.5", "90")},{Song}]"));
        IReadOnlyList<FoundLyrics> found = await new LrcLib(handler).Search("Bill", "Song - 2011 Remaster", 180);
        Assert.Equal([180.5, 90], found.Select(f => f.Duration));
    }

    [Theory]
    [InlineData("Song (Live) [Bonus]", "Song")]
    [InlineData("Song feat. Rufus", "Song")]
    [InlineData("(Intro)", "(Intro)")]
    [InlineData("Left - Right", "Left - Right")]
    public void Extras(string name, string expected) => Assert.Equal(expected, LrcLib.WithoutExtras(name));

    [Fact]
    public async Task Errors_are_reported() =>
        await Assert.ThrowsAsync<HttpRequestException>(() => new LrcLib(new Handler(_ => (HttpStatusCode.BadGateway, ""))).Search("a", "b", 0));
}

public class SkinThemeTests
{
    public static TheoryData<string> Names => new(FakeLibrary.LoadSkins("skins.csv").Keys);
    private static double Contrast(string a, string b) => SkinTheme.Contrast(ColorTranslator.FromHtml(a), ColorTranslator.FromHtml(b));

    [Theory, MemberData(nameof(Names))]
    public void Every_skin_can_be_read(string name)
    {
        FakeLibrary library = new() { Skin = FakeLibrary.LoadSkins("skins.csv")[name] };
        SkinTheme t = SkinTheme.Read(library);
        Assert.Equal("#" + library.Skin["ListBack"].ToLower(), t.Surface);
        Assert.True(Contrast(t.Text, t.Back) >= 4.5);
        Assert.True(Contrast(t.Text, t.Button) >= 3.5);
        Assert.True(Contrast(t.Muted, t.Back) >= 2.5);
        Assert.True(Contrast(t.AccentText, t.Accent) >= 2.9);
        Assert.NotEqual("#ff00ff", t.Accent);
        Assert.NotEqual(t.Surface, t.Accent);
    }

    [Fact]
    public void Works_without_a_skin_and_notices_a_change()
    {
        FakeLibrary library = new();
        SkinTheme theme = SkinTheme.Read(library);
        Assert.True(theme.Dark && theme.IsCurrent(library));
        library.Skin = FakeLibrary.LoadSkins("skins.csv")["PixOS"];
        Assert.False(theme.IsCurrent(library));
        Assert.False(SkinTheme.Read(library).Dark);
    }
}
