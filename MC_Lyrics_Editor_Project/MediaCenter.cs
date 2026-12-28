/*
 * The parts of Media Center's automation interface that Lyrics Editor uses.
 *
 * Every call is looked up by name when it is made, so the plugin can be built on a PC without
 * Media Center and isn't tied to one version of it, or to 32-bit or 64-bit.
 * See https://wiki.jriver.com/index.php/Media_Center_Automation
 */

namespace MediaCenter
{
    public enum MJPlaybackStates
    {
        PLAYSTATE_STOPPED = 0,
        PLAYSTATE_PAUSED = 1,
        PLAYSTATE_PLAYING = 2,
        PLAYSTATE_WAITING = 3
    }

    public class IMJAutomation
    {
        private readonly dynamic mc;
        public IMJAutomation(object source) { mc = source; }

        public void EnableSkinning(int enable) { mc.EnableSkinning(enable); }
        //A color or size from the current skin, or -1 if the skin or this Media Center doesn't have it
        public int GetSkinInfo(string item, string attribute)
        {
            try { return (int)mc.GetSkinInfo(item, attribute); }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException) { return -1; }
            catch (System.Runtime.InteropServices.COMException) { return -1; }
        }
        public IMJFilesAutomation CreateFiles() { return new IMJFilesAutomation(mc.CreateFiles()); }
        public IMJCurPlaylistAutomation GetCurPlaylist() { return new IMJCurPlaylistAutomation(mc.GetCurPlaylist()); }
        public IMJFieldsAutomation GetFields() { return new IMJFieldsAutomation(mc.GetFields()); }
        public IMJPlaybackAutomation GetPlayback() { return new IMJPlaybackAutomation(mc.GetPlayback()); }
        public IMJPlaylistsAutomation GetPlaylists() { return new IMJPlaylistsAutomation(mc.GetPlaylists()); }
    }

    public class IMJFileAutomation
    {
        private readonly dynamic file;
        public IMJFileAutomation(object source) { file = source; }

        public string Artist { get { return file.Artist; } set { file.Artist = value; } }
        public string Album { get { return file.Album; } set { file.Album = value; } }
        public string Name { get { return file.Name; } set { file.Name = value; } }
        public string Lyrics { get { return file.Lyrics; } set { file.Lyrics = value; } }
        public int Rating { get { return (int)file.Rating; } set { file.Rating = value; } }
        public int Bitrate { get { return (int)file.Bitrate; } }
        public string Filename { get { return file.Filename; } }
        public string Filetype { get { return file.Filetype; } }
        public string Get(string field, bool formatted) { return file.Get(field, formatted); }
        public void Set(string field, string value) { file.Set(field, value); }
        public string GetAvailableFilename() { return file.GetAvailableFilename(); }
        public string GetFormattedDuration() { return file.GetFormattedDuration(); }
        public string GetFormattedFileSize() { return file.GetFormattedFileSize(); }
    }

    public class IMJFilesAutomation
    {
        private readonly dynamic files;
        public IMJFilesAutomation(object source) { files = source; }

        public int GetNumberFiles() { return (int)files.GetNumberFiles(); }
        public IMJFileAutomation GetFile(int index) { return new IMJFileAutomation(files.GetFile(index)); }
        public void AddFile(string filename) { files.AddFile(filename); }
        public void Filter(string search) { files.Filter(search); }
    }

    public class IMJCurPlaylistAutomation
    {
        private readonly dynamic playlist;
        public IMJCurPlaylistAutomation(object source) { playlist = source; }

        public int Position { get { return (int)playlist.Position; } set { playlist.Position = value; } }
        public int GetNumberFiles() { return (int)playlist.GetNumberFiles(); }
        public IMJFileAutomation GetFile(int index) { return new IMJFileAutomation(playlist.GetFile(index)); }
        public void AddFile(string filename, int index) { playlist.AddFile(filename, index); }
        public void RemoveAllFiles() { playlist.RemoveAllFiles(); }
    }

    public class IMJPlaylistsAutomation
    {
        private readonly dynamic playlists;
        public IMJPlaylistsAutomation(object source) { playlists = source; }

        public int GetNumberPlaylists() { return (int)playlists.GetNumberPlaylists(); }
        public IMJPlaylistAutomation GetPlaylist(int index) { return new IMJPlaylistAutomation(playlists.GetPlaylist(index)); }
    }

    public class IMJPlaylistAutomation
    {
        private readonly dynamic playlist;
        public IMJPlaylistAutomation(object source) { playlist = source; }

        public string Name { get { return playlist.Name; } }
        public IMJFilesAutomation GetFiles() { return new IMJFilesAutomation(playlist.GetFiles()); }
    }

    public class IMJPlaybackAutomation
    {
        private readonly dynamic playback;
        public IMJPlaybackAutomation(object source) { playback = source; }

        public MJPlaybackStates State { get { return (MJPlaybackStates)(int)playback.State; } }
        public int Position { get { return (int)playback.Position; } set { playback.Position = value; } }
        public void Play() { playback.Play(); }
        public void Pause() { playback.Pause(); }
    }

    public class IMJFieldsAutomation
    {
        private readonly dynamic fields;
        public IMJFieldsAutomation(object source) { fields = source; }

        public int GetNumberFields() { return (int)fields.GetNumberFields(); }
        public IMJFieldAutomation GetField(int index) { return new IMJFieldAutomation(fields.GetField(index)); }
        public IMJFieldAutomation CreateFieldSimple(string name, string display, int editable, int saveInTags)
        {
            return new IMJFieldAutomation(fields.CreateFieldSimple(name, display, editable, saveInTags));
        }
    }

    public class IMJFieldAutomation
    {
        private readonly dynamic field;
        public IMJFieldAutomation(object source) { field = source; }

        public string GetName(bool display) { return field.GetName(display); }
    }
}
