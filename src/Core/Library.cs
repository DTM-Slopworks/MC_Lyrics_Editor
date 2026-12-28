using System.Collections.Generic;
using System.Threading.Tasks;

namespace LyricsEditor
{
    /// <summary>A track in Media Center's library.</summary>
    public interface ITrack
    {
        string Artist { get; set; }
        string Album { get; set; }
        string Name { get; set; }
        string Lyrics { get; set; }
        int Rating { get; set; }
        string Filename { get; }

        /// <summary>A few lines about the file, for the track list's tooltips.</summary>
        string Describe();
        /// <summary>Length in seconds, or 0 if it isn't known.</summary>
        double Duration { get; }

        string Get(string field, bool formatted);
        void Set(string field, string value);
    }

    public interface ITrackList
    {
        int Count { get; }
        ITrack this[int index] { get; }
    }

    /// <summary>The parts of Media Center that the editor uses.</summary>
    public interface ILibrary
    {
        IReadOnlyList<string> GetPlaylists();
        /// <param name="index">A position in GetPlaylists, or -1 for Playing Now</param>
        /// <param name="filters">Media Center search rules that the tracks must match</param>
        ITrackList GetTracks(int index, IEnumerable<string> filters);

        IReadOnlyList<string> GetFields();
        void CreateField(string name);

        /// <summary>Plays one track, remembering what was in Playing Now.</summary>
        void Preview(ITrack track);
        /// <summary>Ends once the interrupted track is back where it was.</summary>
        Task ReturnToPlayingNow();
        bool Previewing { get; }

        /// <summary>A color of the current skin as blue-green-red, or -1.</summary>
        int GetSkinColor(string item, string attribute);
    }
}
