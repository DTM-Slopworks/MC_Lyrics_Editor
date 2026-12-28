using LyricsEditor;
using Newtonsoft.Json.Linq;

public class FakeShell : IShell
{
    public string Clipboard = "";
    public List<string> Opened = new();
    public string Selection = "Lyrics from a web page\nthat were selected";
    public Action<string, JObject> Browsed = (_, _) => { };

    public string ReadClipboard() => Clipboard;
    public void WriteClipboard(string text) => Clipboard = text;
    public void OpenInDefaultBrowser(string address) => Opened.Add(address);
    public IReadOnlyList<string> SpellingLanguages() => ["en-US", "ja-JP"];
    public IReadOnlyList<Misspelling> CheckSpelling(string text, string language)
    {
        List<Misspelling> found = new();
        for (int at = text.IndexOf("excellnt", StringComparison.OrdinalIgnoreCase); at >= 0; at = text.IndexOf("excellnt", at + 1, StringComparison.OrdinalIgnoreCase))
            found.Add(new Misspelling { Start = at, Length = 8, Suggestions = ["excellent", "excels"] });
        return found;
    }
    public void AddToDictionary(string word, string language) { }
    public void Browse(string command, JObject parameters) => Browsed(command, parameters);
    public Task<string> BrowserSelection() => Task.FromResult(Selection);
}
