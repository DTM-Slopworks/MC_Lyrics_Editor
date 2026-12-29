using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Newtonsoft.Json;

[assembly: ComVisible(true)]

/// <summary>
/// The parts of Media Center's MJAutomation that Lyrics Editor calls. After every change it writes
/// its tracks to state.json in the folder that FAKE_MC_FOLDER names, and it reads its skin's colors
/// from skin.txt there, so a test can look at both from outside.
/// </summary>
[Guid("0B7F3F4C-52E0-4B6B-9D0C-6C2E57B0A101"), ProgId("LyricsEditorTests.FakeMediaCenter"), ClassInterface(ClassInterfaceType.AutoDispatch)]
public class FakeMediaCenter
{
    public static readonly string Folder = Environment.GetEnvironmentVariable("FAKE_MC_FOLDER") ?? Path.GetTempPath();
    public static readonly Dictionary<string, FakeFile> Library = new Dictionary<string, FakeFile>();
    private static FakeMediaCenter current;

    private readonly FakePlaying playing = new FakePlaying();
    private readonly FakeFields fields = new FakeFields();
    private readonly FakePlayback playback = new FakePlayback();
    public static FakeFile ByKey(int key) { return Library.Values.First(f => f.Key == key); }
    private int skinning = 1;

    public FakeMediaCenter()
    {
        for (int i = 1; i <= 40; i++)
        {
            FakeFile file = new FakeFile { Name = "Track " + i, Artist = i % 2 == 0 ? "Wyld Stallyns" : "Rufus", Album = "Demo", Filename = @"C:\Music\Track " + i + ".mp3", Key = 100 + i };
            file.SetFirst(i % 4 == 0 ? "" : "Be excellnt to each other\r\nParty on, dude " + i);
            Library[file.Filename] = file;
            playing.Files.Add(file);
        }
        current = this;
        Changed();
    }

    public static void Changed()
    {
        if (current != null)
            File.WriteAllText(Path.Combine(Folder, "state.json"), JsonConvert.SerializeObject(new
            {
                skinning = current.skinning,
                state = current.playback.State,
                position = current.playing.Position,
                time = current.playback.Position,
                playing = current.playing.Files.Select(f => f.Name),
                tracks = Library.Values.ToDictionary(f => f.Name, f => new { f.Artist, f.Album, f.Lyrics, f.Rating, f.Fields })
            }));
    }

    public void EnableSkinning(int on) { skinning = on; Changed(); }

    public int GetSkinInfo(string item, string attribute)
    {
        string path = Path.Combine(Folder, "skin.txt");
        string line = File.Exists(path) ? File.ReadAllLines(path).FirstOrDefault(l => l.StartsWith(item + attribute + "=")) : null;
        if (line == null)
            return -1;
        int rgb = Convert.ToInt32(line.Split('=')[1], 16);
        return (rgb & 255) << 16 | (rgb & 0xFF00) | rgb >> 16;
    }

    public FakeFiles CreateFiles() { return new FakeFiles(); }
    public FakePlaying GetCurPlaylist() { return playing; }
    public FakePlayback GetPlayback() { return playback; }
    public FakeFields GetFields() { return fields; }
    public FakePlaylists GetPlaylists() { return new FakePlaylists(); }
}

[ClassInterface(ClassInterfaceType.AutoDispatch)]
public class FakeFile
{
    private string artist, album, lyrics;
    private int rating;
    [ComVisible(false)] public Dictionary<string, string> Fields { get; } = new Dictionary<string, string>();
    [ComVisible(false)] public void SetFirst(string value) { lyrics = value; }

    public string Name { get; set; }
    public string Artist { get { return artist; } set { artist = value; FakeMediaCenter.Changed(); } }
    public string Album { get { return album; } set { album = value; FakeMediaCenter.Changed(); } }
    public string Lyrics { get { return lyrics; } set { lyrics = value; FakeMediaCenter.Changed(); } }
    public int Rating { get { return rating; } set { rating = value; FakeMediaCenter.Changed(); } }
    public int Bitrate { get { return 320; } }
    public string Filename { get; set; }
    public string Filetype { get { return "mp3"; } }
    public string Get(string field, bool formatted)
    {
        string value;
        return field == "Duration" ? "233.5" : Fields.TryGetValue(field, out value) ? value : "";
    }
    public void Set(string field, string value) { Fields[field] = value; FakeMediaCenter.Changed(); }
    [ComVisible(false)] public int Key { get; set; }
    public int GetKey() { return Key; }
    public string GetAvailableFilename() { return Filename; }
    public string GetFormattedDuration() { return "3:53"; }
    public string GetFormattedFileSize() { return "3 MB"; }
}

[ClassInterface(ClassInterfaceType.AutoDispatch)]
public class FakeFiles
{
    [ComVisible(false)] public List<FakeFile> Files { get; } = new List<FakeFile>();
    public int GetNumberFiles() { return Files.Count; }
    public FakeFile GetFile(int index) { return Files[index]; }
    public void AddFileByKey(int key) { Files.Add(FakeMediaCenter.ByKey(key)); }
    public void Filter(string search) { }
}

[ClassInterface(ClassInterfaceType.AutoDispatch)]
public class FakePlaying
{
    [ComVisible(false)] public List<FakeFile> Files { get; } = new List<FakeFile>();
    private int position = 3;
    public int Position { get { return position; } set { position = value; FakeMediaCenter.Changed(); } }
    public int GetNumberFiles() { return Files.Count; }
    public FakeFile GetFile(int index) { return Files[index]; }
    public bool AddFileByKey(int key, int index) { Files.Insert(index, FakeMediaCenter.ByKey(key)); FakeMediaCenter.Changed(); return true; }
    public bool RemoveFile(int index) { Files.RemoveAt(index); FakeMediaCenter.Changed(); return true; }
}

[ClassInterface(ClassInterfaceType.AutoDispatch)]
public class FakePlayback
{
    //Starts in the middle of a track: paused, or playing if the test asks for that
    private int state = Environment.GetEnvironmentVariable("FAKE_MC_PLAYING") == null ? 1 : 2, start = 42;
    private Stopwatch opening = null, playing = Stopwatch.StartNew();

    //Like a file on a slow drive: until it has been opened, it is waiting, and going to a time does nothing
    private bool Opening { get { return opening != null && opening.ElapsedMilliseconds < 500; } }
    public int State { get { return Opening ? 3 : state; } }
    public int Position
    {
        get { return Opening || state == 0 ? 0 : start + (state == 2 ? (int)playing.Elapsed.TotalSeconds : 0); }
        set { if (!Opening && state != 0) Go(value, state); }
    }
    public void Play() { opening = Stopwatch.StartNew(); Go(0, 2); }
    public void Stop() { opening = null; Go(0, 0); }
    public void Pause() { Go(Position, state == 2 ? 1 : 2); }
    private void Go(int time, int newState) { start = time; state = newState; playing.Restart(); FakeMediaCenter.Changed(); }
}

[ClassInterface(ClassInterfaceType.AutoDispatch)]
public class FakePlaylists
{
    public int GetNumberPlaylists() { return 2; }
    public FakePlaylist GetPlaylist(int index) { return new FakePlaylist { Big = index == 1 }; }
}

[ClassInterface(ClassInterfaceType.AutoDispatch)]
public class FakePlaylist
{
    [ComVisible(false)] public bool Big { get; set; }
    public string Name { get { return Big ? "Big" : "Party"; } }
    public FakeFiles GetFiles()
    {
        FakeFiles files = new FakeFiles();
        if (Big)
            for (int i = 0; i < 3000; i++)
                files.Files.Add(new FakeFile { Name = "Song " + i });
        else
            files.Files.AddRange(FakeMediaCenter.Library.Values.Take(10));
        return files;
    }
}

[ClassInterface(ClassInterfaceType.AutoDispatch)]
public class FakeFields
{
    private readonly List<string> names = new List<string> { "Artist", "Composer", "Date" };
    public int GetNumberFields() { return names.Count; }
    public FakeField GetField(int index) { return new FakeField { FieldName = names[index] }; }
    public FakeField CreateFieldSimple(string name, string display, int editable, int saveInTags) { names.Add(name); return new FakeField { FieldName = name }; }
}

[ClassInterface(ClassInterfaceType.AutoDispatch)]
public class FakeField
{
    [ComVisible(false)] public string FieldName { get; set; }
    public string GetName(bool display) { return FieldName; }
}
