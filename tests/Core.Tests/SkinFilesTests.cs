using LyricsEditor;
using Newtonsoft.Json.Linq;
using Xunit;

public class SkinFilesTests
{
    private readonly FakeLibrary library = new() { Skin = FakeLibrary.PhoneBooth };
    private string? setting;
    private SkinFolder Folder(string path = "Skins") => new(path, () => setting);

    [Fact]
    public void Reads_an_untidy_skin()
    {
        SkinPictures skin = Folder().Find(library).ReadPictures();
        SkinPart button = skin.Parts["button"], check = skin.Parts["check"];
        Assert.Equal((4, 1.0), (button.Images, button.Scale));
        Assert.Equal([3, 4, 3, 4], button.Edges);
        Assert.StartsWith("data:image/png;base64,iVBOR", button.Image);
        //The largest of a group
        Assert.Equal((8, 2.0), (check.Images, check.Scale));
        Assert.Equal([2, 2, 2, 2], skin.Parts["edit"].Edges);
        Assert.Equal("#303040", skin.Colors["page"]);
        //Magenta stands for a color that is never seen
        Assert.False(skin.Colors.ContainsKey("buttonPressed"));
        //Neither a missing picture nor one outside the skin's folder
        Assert.False(skin.Parts.ContainsKey("dialog") || skin.Parts.ContainsKey("radio"));
    }

    [Theory]
    [InlineData("Phone Booth"), InlineData("Phone Booth Twin"), InlineData(@"Standard View\Phone Booth Twin"), InlineData(@"C:\Skins\Phone Booth Twin\main.xml")]
    public void The_setting_tells_skins_with_the_same_colors_apart(string value)
    {
        setting = value;
        Assert.Equal(value.Contains("Twin") ? "Phone Booth Twin" : "Phone Booth", Folder().Find(library).Name);
    }

    [Fact]
    public void An_outdated_setting_loses_to_the_colors()
    {
        string folder = Directory.CreateTempSubdirectory().FullName;
        foreach ((string name, string back) in new[] { ("Old", "FFFFFF"), ("New", "22222D") })
        {
            Directory.CreateDirectory(Path.Combine(folder, name));
            File.WriteAllText(Path.Combine(folder, name, "main.xml"), $"<MJMS><LIST Back=\"{back}\" Text=\"737C8D\" SelectedBack=\"2F58B4\" SelectedText=\"FFFFFF\"/></MJMS>");
        }
        setting = "Old";
        Assert.Equal("New", Folder(folder).Find(library).Name);
        Directory.Delete(folder, true);
    }

    [Fact]
    public void Gives_nothing_when_no_skin_fits()
    {
        Assert.Null(Folder("nowhere").Find(library));
        library.Skin = FakeLibrary.LoadSkins("skins.csv")["PixOS"];
        Assert.Null(Folder().Find(library));
        //Even if an outdated setting names one
        setting = "Phone Booth";
        Assert.Null(Folder().Find(library));
    }

    [Fact]
    public async Task Pictures_follow_the_setting_and_the_option()
    {
        List<JObject> sent = new();
        SettingsStore store = new(Directory.CreateTempSubdirectory().FullName, _ => null);
        Editor editor = new(library, null!, store.Load());
        HostApi api = new(editor, library, new FakeShell(), store, m => sent.Add(JObject.Parse(m)), Folder());
        async Task<JToken?> Ask() { await api.Receive("{\"id\":1,\"method\":\"skin\",\"params\":{}}"); return sent[^1]["result"]; }

        setting = "Phone Booth";
        Assert.Equal("Phone Booth", (string?)(await Ask())!["name"]);
        Assert.False(api.RefreshTheme());
        setting = "Phone Booth Twin";
        Assert.True(api.RefreshTheme());
        Assert.Equal("Phone Booth Twin", (string?)sent[^1]["data"]!["skin"]!["name"]);
        editor.Settings.SkinPictures = false;
        Assert.Null(await Ask());
        setting = "Phone Booth";
        Assert.False(api.RefreshTheme());
    }
}
