using System.Globalization;
using LyricsEditor;

/// <summary>A Media Center that lives in memory, for tests and for running the interface without Windows.</summary>
public class FakeTrack : ITrack
{
    public string Artist { get; set; } = "";
    public string Album { get; set; } = "";
    public string Name { get; set; } = "";
    public Dictionary<string, string> Tags = new();
    public bool Locked;
    public string? Failure;
    private string lyrics = "";
    public string Lyrics
    {
        get => Failure == null ? lyrics : throw new InvalidOperationException(Failure);
        set { if (!Locked) lyrics = value; }
    }
    public int Rating { get; set; }
    public string Filename => @"C:\Music\" + Name + ".mp3";
    public double Duration { get; set; }
    public string Describe() => $"{Name} ({TimeSpan.FromSeconds(Duration):m\\:ss})\n{Artist} - {Album}\n{Filename}";
    public string Get(string field, bool formatted) => Tags.GetValueOrDefault(field, "");
    public void Set(string field, string value) => Tags[field] = value;
}

public class FakeTracks(IEnumerable<FakeTrack> tracks) : ITrackList
{
    public List<FakeTrack> All = tracks.ToList();
    public int Count => All.Count;
    public ITrack this[int index] => All[index];
}

public class FakeLibrary : ILibrary
{
    public List<(string Name, FakeTracks Tracks)> Playlists = new();
    public FakeTracks PlayingNow = new([]);
    public List<string> Fields = ["Artist", "Album", "Album Artist", "Composer", "Date", "Genre"];
    public Dictionary<string, string> Skin = new();
    public List<string> LastFilters = new();

    public IReadOnlyList<string> GetPlaylists() => Playlists.Select(p => p.Name).ToList();
    public ITrackList GetTracks(int index, IEnumerable<string> filters)
    {
        LastFilters = filters.ToList();
        return index < 0 ? PlayingNow : Playlists[index].Tracks;
    }
    public int FieldReads;
    public IReadOnlyList<string> GetFields() { FieldReads++; return Fields; }
    public void CreateField(string name) => Fields.Add(name);
    public bool Previewing { get; private set; }
    public void Preview(ITrack track) => Previewing = true;
    public Task ReturnToPlayingNow() { Previewing = false; return Task.CompletedTask; }

    public int GetSkinColor(string item, string attribute)
    {
        //A color that the skin leaves out is black, as it has been in Media Center
        if (!Skin.TryGetValue(item + attribute[..^5], out string? color)) return -1;
        if (color == "") return 0;
        int rgb = int.Parse(color, NumberStyles.HexNumber);
        return (rgb & 255) << 16 | (rgb & 0xFF00) | rgb >> 16;
    }

    /// <summary>The colors of both made-up skins in tests/Shared/Skins.</summary>
    public static Dictionary<string, string> PhoneBooth => new() { ["ListBack"] = "22222D", ["ListText"] = "737C8D", ["ListSelectedBack"] = "2F58B4", ["ListSelectedText"] = "FFFFFF" };

    /// <summary>The colors in skins.csv, which came from real skins.</summary>
    public static Dictionary<string, Dictionary<string, string>> LoadSkins(string path)
    {
        string[] lines = File.ReadAllLines(path), header = lines[0].Split(',');
        return lines.Skip(1).Where(l => l != "").Select(l => l.Split(',')).ToDictionary(l => l[0],
            l => header.Zip(l).Skip(1).ToDictionary(p => p.First, p => p.Second));
    }
}
