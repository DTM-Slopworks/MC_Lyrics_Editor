using System.Net;
using LyricsEditor;
using Newtonsoft.Json.Linq;
using Xunit;

public class EditorTests
{
    private readonly FakeLibrary library = new();
    private readonly FakeService service = new();
    private readonly Settings settings = new();
    private readonly Editor editor;
    private FakeTrack One => library.PlayingNow.All[0];
    private FakeTrack Two => library.PlayingNow.All[1];

    public EditorTests()
    {
        library.PlayingNow = new([
            new() { Artist = "Wyld Stallyns", Album = "Demo", Name = "One", Lyrics = "HELLO", Duration = 180 },
            new() { Artist = "Wyld Stallyns", Album = "Demo", Name = "Two", Duration = 200 }]);
        editor = new Editor(library, service, settings) { Breathe = () => Task.CompletedTask, ServiceDelay = TimeSpan.Zero };
    }

    [Fact]
    public async Task Loads_rows_and_filters()
    {
        settings.HideImages = settings.HideUpdated = settings.SaveStatus = true;
        library.Fields.Add("LTEStatus");
        Two.Tags["LTEStatus"] = "Lyrics Updated on today";
        List<Row> rows = await editor.Load(-1);
        Assert.Equal([true, false], rows.Select(r => r.HasLyrics));
        Assert.Equal([false, true], rows.Select(r => r.Updated));
        Assert.Equal(["-[Media Type]=[Image]", "[LTEStatus]=[]"], library.LastFilters);
    }

    [Fact]
    public async Task Saves_only_what_changed()
    {
        await editor.Load(-1);
        TrackEdit edit = editor.Open(0);
        Assert.False(editor.Differs(edit));
        edit.Lyrics = "Be excellent\nto each other";
        edit.Artist = "Bill & Ted";
        Assert.True(editor.Differs(edit));
        SaveResult result = editor.Save(edit);
        Assert.Null(result.Problem);
        Assert.Equal("Be excellent\r\nto each other", One.Lyrics);
        Assert.Equal("Bill & Ted", result.Row.Artist);
        Assert.Empty(One.Tags);
    }

    [Fact]
    public async Task Records_the_update_only_when_lyrics_change()
    {
        settings.SaveStatus = true;
        library.Fields.Add("LTEStatus");
        await editor.Load(-1);
        TrackEdit edit = editor.Open(0);
        edit.Album = "Other";
        editor.Save(edit);
        Assert.False(One.Tags.ContainsKey("LTEStatus"));
        edit.Lyrics = "New";
        Assert.True(editor.Save(edit).Row.Updated);
        Assert.StartsWith("Lyrics Updated on ", One.Tags["LTEStatus"]);
    }

    [Fact]
    public async Task Reads_the_list_of_fields_once_for_each_list()
    {
        settings.SaveStatus = true;
        await editor.Load(-1);
        TrackEdit edit = editor.Open(0);
        edit.Lyrics = "New";
        editor.Save(edit);
        Assert.Equal(1, library.FieldReads);
        await editor.Load(-1);
        Assert.Equal(2, library.FieldReads);
    }

    [Fact]
    public async Task Says_when_media_center_keeps_the_old_lyrics()
    {
        await editor.Load(-1);
        One.Locked = true;
        TrackEdit edit = editor.Open(0);
        edit.Lyrics = "New";
        Assert.Contains("the lyrics", editor.Save(edit).Problem);
    }

    [Fact]
    public async Task Read_only_fields_stay()
    {
        settings.ArtistReadOnly = true;
        settings.CustomFields = [new() { Field = "Genre", ReadOnly = true }, new() { Field = "Composer" }];
        await editor.Load(-1);
        TrackEdit edit = editor.Open(0);
        edit.Artist = "X";
        edit.Fields = new() { ["Genre"] = "X", ["Composer"] = "Rufus" };
        editor.Save(edit);
        Assert.Equal("Wyld Stallyns", One.Artist);
        Assert.Equal(new Dictionary<string, string> { ["Composer"] = "Rufus" }, One.Tags);
    }

    [Theory]
    [InlineData("1989", "32509")]
    [InlineData("89", "32509")]
    [InlineData("1989-02-17", "32556")]
    [InlineData("", "")]
    [InlineData("no way", null)]
    public void Dates(string text, string? expected) => Assert.Equal(expected, Editor.ToMediaCenterDate(text));

    [Fact]
    public async Task Unusual_line_breaks_are_fixed_only_on_request()
    {
        One.Lyrics = "a\nb";
        await editor.Load(-1);
        TrackEdit edit = editor.Open(0);
        Assert.True(edit.UnusualLineBreaks);
        editor.Save(edit);
        Assert.Equal("a\nb", One.Lyrics);
        edit.FixLineBreaks = true;
        editor.Save(edit);
        Assert.Equal("a\r\nb", One.Lyrics);
    }

    [Fact]
    public async Task Batch_changes_can_be_undone()
    {
        await editor.Load(-1);
        BatchResult result = await editor.Batch("autoCorrect", [0, 1]);
        Assert.Equal((1, 1, 0), (result.Changed, result.Unchanged, result.Failed));
        Assert.Equal(("Hello", ""), (One.Lyrics, Two.Lyrics));

        await editor.Batch("clear", [0, 1]);
        Assert.Equal("", One.Lyrics);
        Assert.Equal(1, (await editor.UndoBatch()).Changed);
        Assert.Equal("Hello", One.Lyrics);

        await editor.Batch("instrumental", [0, 1]);
        Two.Lyrics = "Written since";
        Assert.Equal(1, (await editor.UndoBatch()).Unchanged);
        Assert.Equal(("Hello", "Written since"), (One.Lyrics, Two.Lyrics));
    }

    [Fact]
    public async Task A_batch_that_changes_nothing_leaves_the_one_before_it_to_be_undone()
    {
        await editor.Load(-1);
        string before = One.Lyrics;
        await editor.Batch("clear", [0, 1]);
        Assert.Equal(0, (await editor.Batch("clear", [0, 1])).Changed);
        Assert.Equal(1, (await editor.UndoBatch()).Changed);
        Assert.Equal(before, One.Lyrics);
    }

    [Fact]
    public async Task Batch_goes_on_after_a_failure()
    {
        await editor.Load(-1);
        One.Failure = "Broken file";
        BatchResult result = await editor.Batch("instrumental", [0, 1]);
        Assert.Equal((1, 1, "Broken file"), (result.Changed, result.Failed, result.Problem));
        Assert.Equal("[Instrumental]", Two.Lyrics);
    }

    [Fact]
    public async Task Finds_missing_lyrics_and_leaves_the_rest()
    {
        await editor.Load(-1);
        service.Answer = name => new FoundLyrics { Plain = name + "\nfound" };
        BatchResult result = await editor.FindMissing([0, 1]);
        Assert.Equal(1, result.Changed);
        Assert.Equal(("HELLO", "Two\r\nfound"), (One.Lyrics, Two.Lyrics));
    }

    [Fact]
    public async Task Stops_when_the_service_is_down()
    {
        library.PlayingNow = new(Enumerable.Range(0, 9).Select(i => new FakeTrack { Name = "T" + i }));
        await editor.Load(-1);
        service.Answer = _ => throw new HttpRequestException("No route");
        BatchResult result = await editor.FindMissing(Enumerable.Range(0, 9).ToList());
        Assert.Equal(3, result.Failed);
        Assert.Contains("No route", result.Problem);
    }

    [Fact]
    public async Task Hiding_the_editor_saves_unless_the_user_says_no()
    {
        List<JObject> sent = new();
        HostApi api = new(editor, library, new FakeShell(), new SettingsStore(Directory.CreateTempSubdirectory().FullName, _ => null), m => sent.Add(JObject.Parse(m)));
        await editor.Load(-1);
        await api.Receive("""{"id":1,"method":"unsaved","params":{"edit":{"id":0,"artist":"Wyld Stallyns","name":"One","album":"Demo","lyrics":"2011-01-01T00:00:00"}}}""");
        settings.AskBeforeSaving = true;
        api.SaveUnsaved(() => false);
        Assert.Equal("HELLO", One.Lyrics);
        Assert.Equal("discarded", (string?)sent.Last()["event"]);
        await api.Receive("""{"id":1,"method":"unsaved","params":{"edit":{"id":0,"artist":"Wyld Stallyns","name":"One","album":"Demo","lyrics":"2011-01-01T00:00:00"}}}""");
        api.SaveUnsaved(() => true);
        Assert.Equal("2011-01-01T00:00:00", One.Lyrics);
        await api.Receive("""{"id":7,"method":"nope"}""");
        Assert.Contains("unknown", (string?)sent.Last()["error"]);
    }

    private class FakeService : ILyricsService
    {
        public Func<string, FoundLyrics?> Answer = _ => null;
        public Task<FoundLyrics> Match(string artist, string name, string album, double duration) => Task.FromResult(Answer(name)!);
        public Task<IReadOnlyList<FoundLyrics>> Search(string artist, string name, double duration) => throw new NotSupportedException();
    }
}
