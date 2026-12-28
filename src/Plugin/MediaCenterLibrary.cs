using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Microsoft.CSharp.RuntimeBinder;

namespace LyricsEditor
{
    /// <summary>
    /// Media Center's library, through the MJAutomation object that it gives plugins. Every call is
    /// looked up by name when it is made, so this builds without Media Center and isn't tied to one
    /// version of it. See https://wiki.jriver.com/index.php/Media_Center_Automation
    /// </summary>
    public class MediaCenterLibrary : ILibrary
    {
        private const int Paused = 1, Playing = 2;

        private readonly dynamic mediaCenter;
        private Action putBack;

        public MediaCenterLibrary(object automation) { mediaCenter = automation; }

        /// <summary>Media Center's own skinning only colors parts of a .NET plugin, so the plugin does all of it.</summary>
        public void TurnOffSkinning() { mediaCenter.EnableSkinning(0); }

        public int GetSkinColor(string item, string attribute)
        {
            try { return (int)mediaCenter.GetSkinInfo(item, attribute); }
            catch (RuntimeBinderException) { return -1; }
            catch (COMException) { return -1; }
        }

        public IReadOnlyList<string> GetPlaylists()
        {
            dynamic playlists = mediaCenter.GetPlaylists();
            int count = (int)playlists.GetNumberPlaylists();
            List<string> names = new List<string>(count);
            for (int i = 0; i < count; i++)
                names.Add((string)playlists.GetPlaylist(i).Name ?? "");
            return names;
        }

        public ITrackList GetTracks(int index, IEnumerable<string> filters)
        {
            //Playing Now is copied, because it can change while the editor is showing it
            dynamic files = index < 0 ? CopyPlayingNow() : mediaCenter.GetPlaylists().GetPlaylist(index).GetFiles();
            foreach (string filter in filters)
                files.Filter(filter);
            return new TrackList(files);
        }

        private dynamic CopyPlayingNow()
        {
            dynamic files = mediaCenter.CreateFiles(), playingNow = mediaCenter.GetCurPlaylist();
            int count = (int)playingNow.GetNumberFiles();
            for (int i = 0; i < count; i++)
                files.AddFile((string)playingNow.GetFile(i).Filename);
            return files;
        }

        public IReadOnlyList<string> GetFields()
        {
            dynamic fields = mediaCenter.GetFields();
            int count = (int)fields.GetNumberFields();
            List<string> names = new List<string>(count);
            for (int i = 0; i < count; i++)
                names.Add((string)fields.GetField(i).GetName(false) ?? "");
            return names;
        }

        public void CreateField(string name) { mediaCenter.GetFields().CreateFieldSimple(name, name, 1, 1); }

        public bool Previewing { get { return putBack != null; } }

        public void Preview(ITrack track)
        {
            dynamic playback = mediaCenter.GetPlayback(), playingNow = mediaCenter.GetCurPlaylist();

            //A second preview must not replace what was playing before the first
            if (putBack == null)
            {
                dynamic files = CopyPlayingNow();
                int position = (int)playingNow.Position, time = (int)playback.Position, state = (int)playback.State;
                putBack = () => PutBack(files, position, time, state);
            }

            playingNow.RemoveAllFiles();
            playingNow.AddFile(track.Filename, 0);
            playingNow.Position = 0;
            playback.Play();
        }

        public void ReturnToPlayingNow()
        {
            Action action = putBack;
            putBack = null;
            action?.Invoke();
        }

        private void PutBack(dynamic files, int position, int time, int state)
        {
            dynamic playback = mediaCenter.GetPlayback(), playingNow = mediaCenter.GetCurPlaylist();
            playingNow.RemoveAllFiles();
            int count = (int)files.GetNumberFiles();
            for (int i = 0; i < count; i++)
                playingNow.AddFile((string)files.GetFile(i).Filename, i);
            if (count == 0)
                return;

            playingNow.Position = position;
            if (state == Playing || state == Paused)
            {
                playback.Play();
                playback.Position = time;
                if (state == Paused)
                    playback.Pause();
            }
        }

        private class TrackList : ITrackList
        {
            private readonly dynamic files;
            public TrackList(object files)
            {
                this.files = files;
                Count = (int)this.files.GetNumberFiles();
            }
            public int Count { get; }
            public ITrack this[int index] { get { return new Track(files.GetFile(index)); } }
        }

        private class Track : ITrack
        {
            private readonly dynamic file;
            public Track(object file) { this.file = file; }

            public string Artist { get { return file.Artist; } set { file.Artist = value; } }
            public string Album { get { return file.Album; } set { file.Album = value; } }
            public string Name { get { return file.Name; } set { file.Name = value; } }
            public string Lyrics { get { return file.Lyrics; } set { file.Lyrics = value; } }
            public int Rating { get { return (int)file.Rating; } set { file.Rating = value; } }
            public string Filename { get { return file.Filename; } }
            public string Get(string field, bool formatted) { return file.Get(field, formatted); }
            public void Set(string field, string value) { file.Set(field, value); }

            public double Duration
            {
                get
                {
                    //In seconds when it isn't formatted, possibly with a decimal comma
                    double seconds;
                    Match number = Regex.Match(Get("Duration", false) ?? "", @"^\d+([.,]\d+)?$");
                    return number.Success && double.TryParse(number.Value.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out seconds) ? seconds : 0;
                }
            }

            public string Describe()
            {
                string album = string.IsNullOrEmpty(Album) ? "<unknown album>" : Album;
                return Name + " (" + (string)file.GetFormattedDuration() + ")\n" +
                    Artist + " - " + album + "\n" +
                    ((string)file.Filetype ?? "").ToUpper() + " - " + (int)file.Bitrate + " kbps - " + (string)file.GetFormattedFileSize() + "\n" +
                    (string)file.GetAvailableFilename();
            }
        }
    }
}
