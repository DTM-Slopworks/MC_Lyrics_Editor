using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace LyricsEditor
{
    /// <summary>
    /// Media Center's library, through the MJAutomation object that it gives plugins. Every call is
    /// made by name, so this builds without Media Center and isn't tied to one version of it.
    /// See https://wiki.jriver.com/index.php/Media_Center_Automation
    /// </summary>
    public class MediaCenterLibrary : ILibrary
    {
        private const int Stopped = 0, Paused = 1, Playing = 2;

        private readonly ComObject mediaCenter;
        private Interrupted interrupted;
        private int previews;

        public MediaCenterLibrary(object automation) { mediaCenter = new ComObject(automation, "MediaCenter"); }

        private ComObject Playlists { get { return mediaCenter.Get("Playlists", "GetPlaylists"); } }
        private ComObject PlayingNow { get { return mediaCenter.Get("PlayingNow", "GetCurPlaylist"); } }
        private ComObject Playback { get { return mediaCenter.Get("Playback", "GetPlayback"); } }
        private ComObject Fields { get { return mediaCenter.Get("Fields", "GetFields"); } }

        /// <summary>Media Center's own skinning only colors parts of a .NET plugin, so the plugin does all of it.</summary>
        public void TurnOffSkinning() { mediaCenter.Call("EnableSkinning", 0); }

        public int GetSkinColor(string item, string attribute)
        {
            try { return mediaCenter.Number("GetSkinInfo", item, attribute); }
            catch (COMException) { return -1; }
        }

        public IReadOnlyList<string> GetPlaylists()
        {
            ComObject playlists = Playlists;
            return Enumerable.Range(0, playlists.Number("GetNumberPlaylists")).Select(i => playlists.Get("Playlist", "GetPlaylist", i).Text("Name")).ToList();
        }

        public ITrackList GetTracks(int index, IEnumerable<string> filters)
        {
            //Playing Now is copied, because it can change while the editor is showing it
            ComObject files = index < 0 ? CopyPlayingNow() : Playlists.Get("Playlist", "GetPlaylist", index).Get("Files", "GetFiles");
            foreach (string filter in filters)
                files.Call("Filter", filter);
            return new TrackList(files);
        }

        private ComObject CopyPlayingNow()
        {
            ComObject files = mediaCenter.Get("Files", "CreateFiles"), playingNow = PlayingNow;
            int count = playingNow.Number("GetNumberFiles");
            //By key and not by name, so Media Center has no reason to look for the files, which may be on a slow network drive
            for (int i = 0; i < count; i++)
                files.Call("AddFileByKey", KeyAt(playingNow, i));
            return files;
        }

        private static int KeyAt(ComObject files, int index) { return files.Get("File", "GetFile", index).Number("GetKey"); }

        public IReadOnlyList<string> GetFields()
        {
            ComObject fields = Fields;
            return Enumerable.Range(0, fields.Number("GetNumberFields")).Select(i => fields.Get("Field", "GetField", i).Text("GetName", false)).ToList();
        }

        public void CreateField(string name) { Fields.Call("CreateFieldSimple", name, name, 1, 1); }

        #region Preview

        /// <summary>What was playing before a preview, and what the preview did to Playing Now.</summary>
        private class Interrupted
        {
            public int Position, Key, Time, State;
            public int Preview;
            /// <summary>False if the previewed track was already in Playing Now, and Media Center didn't add it again</summary>
            public bool Added;
        }

        public bool Previewing { get { return interrupted != null; } }

        /// <summary>
        /// Plays the track from the end of Playing Now, so the rest of Playing Now stays as it is.
        /// Emptying it and filling it again takes long if there is much in it.
        /// </summary>
        public void Preview(ITrack track)
        {
            previews++;
            ComObject playback = Playback, playingNow = PlayingNow;
            int key = ((Track)track).Key;

            //A second preview must not replace what was playing before the first
            Interrupted before = interrupted;
            if (before == null)
            {
                int position = playingNow.Number("Position"), files = playingNow.Number("GetNumberFiles");
                before = new Interrupted { Position = position, Time = playback.Number("Position"), State = playback.Number("State") };
                before.Key = position >= 0 && position < files ? KeyAt(playingNow, position) : -1;
            }
            else
                RemovePreview(playingNow, before);

            int count = playingNow.Number("GetNumberFiles");
            playingNow.Call("AddFileByKey", key, count);
            before.Preview = key;
            before.Added = playingNow.Number("GetNumberFiles") > count;
            interrupted = before;

            int at = before.Added ? count : Find(playingNow, key, 0);
            if (at < 0)
                throw new InvalidOperationException("Media Center didn't add the track to Playing Now.");
            playback.Call("Stop");
            playingNow.Put("Position", at);
            playback.Call("Play");
        }

        public async Task ReturnToPlayingNow()
        {
            Interrupted before = interrupted;
            interrupted = null;
            if (before == null)
                return;

            int preview = ++previews;
            ComObject playback = Playback, playingNow = PlayingNow;
            if (Find(playingNow, before.Preview, playingNow.Number("GetNumberFiles") - 1) < 0)
                return; //Something else was played in the meantime, so leave that alone

            playback.Call("Stop");
            RemovePreview(playingNow, before);
            int position = Find(playingNow, before.Key, before.Position);
            if (position < 0)
                return;
            playingNow.Put("Position", position);
            if (before.State == Stopped)
                return;

            playback.Call("Play");
            await Seek(playback, before.Time, () => preview == previews && playingNow.Number("Position") == position);
            if (before.State == Paused && preview == previews && playback.Number("State") == Playing)
                playback.Call("Pause");
        }

        /// <summary>
        /// Goes to a time in the track that has just been started. Media Center ignores that until it
        /// has opened the file, which takes a while from a network drive, so this makes sure that it worked.
        /// </summary>
        private static async Task Seek(ComObject playback, int time, Func<bool> stillWanted)
        {
            if (time < 1)
                return;
            int there = 0;
            for (Stopwatch waited = Stopwatch.StartNew(); waited.Elapsed.TotalSeconds < 20 && there < 3 && stillWanted(); await Task.Delay(100))
            {
                if (playback.Number("State") != Playing)
                    continue;
                if (playback.Number("Position") >= time - 1)
                    there++;
                else
                {
                    there = 0;
                    playback.Put("Position", time);
                }
            }
        }

        private static void RemovePreview(ComObject playingNow, Interrupted before)
        {
            int at = before.Added ? Find(playingNow, before.Preview, playingNow.Number("GetNumberFiles") - 1) : -1;
            if (at >= 0)
                playingNow.Call("RemoveFile", at);
            before.Added = false;
        }

        /// <returns>Where a track is in Playing Now, looking first where it is expected and then from the end, or -1</returns>
        private static int Find(ComObject playingNow, int key, int expected)
        {
            int count = playingNow.Number("GetNumberFiles");
            if (expected >= 0 && expected < count && KeyAt(playingNow, expected) == key)
                return expected;
            for (int i = count - 1; i >= 0; i--)
                if (KeyAt(playingNow, i) == key)
                    return i;
            return -1;
        }

        #endregion

        private class TrackList : ITrackList
        {
            private readonly ComObject files;
            public TrackList(ComObject files)
            {
                this.files = files;
                Count = files.Number("GetNumberFiles");
            }
            public int Count { get; }
            public ITrack this[int index] { get { return new Track(files.Get("File", "GetFile", index)); } }
        }

        private class Track : ITrack
        {
            private readonly ComObject file;
            public Track(ComObject file) { this.file = file; }

            public int Key { get { return file.Number("GetKey"); } }
            public string Artist { get { return file.Text("Artist"); } set { file.Put("Artist", value); } }
            public string Album { get { return file.Text("Album"); } set { file.Put("Album", value); } }
            public string Name { get { return file.Text("Name"); } set { file.Put("Name", value); } }
            public string Lyrics { get { return file.Text("Lyrics"); } set { file.Put("Lyrics", value); } }
            public int Rating { get { return file.Number("Rating"); } set { file.Put("Rating", value); } }
            public string Filename { get { return file.Text("Filename"); } }
            public string Get(string field, bool formatted) { return file.Text("Get", field, formatted); }
            public void Set(string field, string value) { file.Call("Set", field, value); }

            public double Duration
            {
                get
                {
                    //In seconds when it isn't formatted, possibly with a decimal comma
                    double seconds;
                    Match number = Regex.Match(Get("Duration", false), @"^\d+([.,]\d+)?$");
                    return number.Success && double.TryParse(number.Value.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out seconds) ? seconds : 0;
                }
            }

            public string Describe()
            {
                string album = Album == "" ? "<unknown album>" : Album;
                return Name + " (" + file.Text("GetFormattedDuration") + ")\n" +
                    Artist + " - " + album + "\n" +
                    file.Text("Filetype").ToUpper() + " - " + file.Number("Bitrate") + " kbps - " + file.Text("GetFormattedFileSize") + "\n" +
                    file.Text("GetAvailableFilename");
            }
        }
    }
}
