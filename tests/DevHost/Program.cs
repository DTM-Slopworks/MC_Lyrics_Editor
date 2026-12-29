// Usage: dotnet run --project tests/DevHost [port]
// Then open http://localhost:5080/?tracks=60&skin=Black%20And%20Blue%20Too
// To see the skin's pictures, set SKINS to Media Center's folder "Skins\Standard View"
using System.Net;
using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Channels;
using LyricsEditor;
using Newtonsoft.Json.Linq;

string port = args.FirstOrDefault() ?? "5080", ui = Path.Combine(SourceFolder(), "../../src/Plugin/ui");
HttpListener listener = new();
listener.Prefixes.Add($"http://localhost:{port}/");
listener.Start();
Console.WriteLine($"Listening on http://localhost:{port}/");

while (true)
{
    HttpListenerContext context = await listener.GetContextAsync();
    if (context.Request.IsWebSocketRequest) _ = Task.Run(() => Serve(context));
    else Send(context, ui);
}

static string SourceFolder([CallerFilePath] string path = "") => Path.GetDirectoryName(path)!;

static void Send(HttpListenerContext context, string ui)
{
    string path = context.Request.Url!.AbsolutePath;
    byte[] body = [];
    if (path == "/shim.js")
        body = Encoding.UTF8.GetBytes("""
            // Stands in for the connection that WebView2 gives the page
            const socket = new WebSocket(`ws://${location.host}/${location.search}`), queue = [];
            socket.onopen = () => queue.splice(0).forEach(m => socket.send(m));
            window.chrome = { ...window.chrome, webview: {
              addEventListener: (_, listener) => socket.addEventListener('message', e => listener({ data: JSON.parse(e.data) })),
              postMessage: m => { m = JSON.stringify(m); socket.readyState === 1 ? socket.send(m) : queue.push(m); }
            } };
            """);
    else if (File.Exists(Path.Combine(ui, path == "/" ? "index.html" : Path.GetFileName(path))))
        body = File.ReadAllBytes(Path.Combine(ui, path == "/" ? "index.html" : Path.GetFileName(path)));
    else
        context.Response.StatusCode = 404;
    if (path == "/")
        body = Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(body).Replace("<script type", "<script src=\"shim.js\"></script>\n<script type").Replace("img-src", "connect-src ws:; img-src"));
    context.Response.ContentType = Path.GetExtension(path) switch { ".js" => "text/javascript", ".css" => "text/css", _ => "text/html" };
    context.Response.OutputStream.Write(body);
    context.Response.Close();
}

static async Task Serve(HttpListenerContext context)
{
    var query = context.Request.QueryString;
    using WebSocket socket = (await context.AcceptWebSocketAsync(null)).WebSocket;
    Channel<string> outgoing = Channel.CreateUnbounded<string>();

    var colors = FakeLibrary.LoadSkins(Path.Combine(SourceFolder(), "../Core.Tests/skins.csv"));
    colors["Phone Booth"] = FakeLibrary.PhoneBooth;
    FakeLibrary library = new() { Skin = colors.GetValueOrDefault(query["skin"] ?? "Black And Blue Too", new()) };
    string[] artists = ["Wyld Stallyns", "Rufus & the Phone Booths", "San Dimas High", "\u305d\u3088\u98a8"];
    library.PlayingNow = new(Enumerable.Range(1, int.Parse(query["tracks"] ?? "60")).Select(i => new FakeTrack
    {
        Artist = artists[i % 4], Name = $"Song {i}" + (i % 7 == 0 ? " with a name so long that it can't all be seen" : ""), Album = $"Demo tape {i % 5}", Duration = 100 + i, Rating = i % 6,
        Lyrics = i % 3 == 0 ? "" : "[Verse 1]\r\nBE EXCELLNT TO EACH OTHER,  DUDE\r\n\r\n\r\nAND PARTY ON  \r\n[Chorus] [x2]\r\nWe\u2019re  number " + i
    }));
    library.PlayingNow.All[^1].Locked = query["locked"] != null;
    library.Playlists = [("Zen", new([])), ("Party", new(library.PlayingNow.All.Take(5)))];
    FakeShell shell = new();
    shell.Browsed = (command, p) => { if (command == "open") outgoing.Writer.TryWrite(new JObject { ["event"] = "browser", ["data"] = new JObject { ["address"] = p["address"], ["canGoBack"] = false, ["canGoForward"] = false } }.ToString()); };

    SettingsStore store = new(Directory.CreateTempSubdirectory().FullName, _ => null);
    HostApi api = new(new Editor(library, new DevService(), store.Load()) { ServiceDelay = TimeSpan.FromMilliseconds(5) }, library, shell, store, m => outgoing.Writer.TryWrite(m),
        query["pictures"] == "no" ? null : new SkinFolder(Environment.GetEnvironmentVariable("SKINS") ?? Path.Combine(SourceFolder(), "../Shared/Skins"), () => query["setting"]));
    _ = Task.Run(async () => { await foreach (string m in outgoing.Reader.ReadAllAsync()) await socket.SendAsync(Encoding.UTF8.GetBytes(m), WebSocketMessageType.Text, true, default); });

    byte[] buffer = new byte[1 << 22];
    while (socket.State == WebSocketState.Open)
    {
        int length = 0;
        ValueWebSocketReceiveResult part;
        try
        {
            do { part = await socket.ReceiveAsync(buffer.AsMemory(length), default); length += part.Count; } while (!part.EndOfMessage);
        }
        catch (WebSocketException) { return; }
        if (part.MessageType == WebSocketMessageType.Close) return;
        string message = Encoding.UTF8.GetString(buffer, 0, length);
        //Long work has to overlap with Cancel, as it does in the plugin
        Task answer = api.Receive(message);
        if (!message.Contains("\"batch\"") && !message.Contains("\"findMissing\"")) await answer;
    }
}

class DevService : ILyricsService
{
    private static FoundLyrics Make(string artist, string name, double duration) => new()
    {
        Artist = artist, Name = name, Album = "Demo tape", Duration = duration, Plain = $"First line of {name}\nSecond line", Synced = $"[00:01.00] First line of {name}\n[00:04.50] Second line"
    };
    public Task<FoundLyrics> Match(string artist, string name, string album, double duration) => Task.FromResult(name.EndsWith('3') ? null! : Make(artist, name, duration));
    public Task<IReadOnlyList<FoundLyrics>> Search(string artist, string name, double duration) => Task.FromResult<IReadOnlyList<FoundLyrics>>(
        name == "nothing" ? [] : [Make(artist, name, duration), Make(artist, name + " (Live)", duration + 40), new() { Artist = artist, Name = name, Duration = duration - 9, Instrumental = true }]);
}
