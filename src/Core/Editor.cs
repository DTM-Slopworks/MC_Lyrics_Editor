using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace LyricsEditor
{
    /// <summary>A line of the track list.</summary>
    public class Row
    {
        public int Id { get; set; }
        public string Artist { get; set; }
        public string Name { get; set; }
        public string Album { get; set; }
        public bool HasLyrics { get; set; }
        public bool Updated { get; set; }
    }

    /// <summary>What the interface shows for the open track, and sends back when it is edited.</summary>
    public class TrackEdit
    {
        public int Id { get; set; }
        public string Artist { get; set; } = "";
        public string Name { get; set; } = "";
        public string Album { get; set; } = "";
        public string Lyrics { get; set; } = "";
        public Dictionary<string, string> Fields { get; set; } = new Dictionary<string, string>();
        /// <summary>Rewrite line breaks even if nothing else changed</summary>
        public bool FixLineBreaks { get; set; }

        //Only sent to the interface
        public int Rating { get; set; }
        public double Duration { get; set; }
        public string UpdatedOn { get; set; }
        public bool UnusualLineBreaks { get; set; }
    }

    public class SaveResult
    {
        public Row Row { get; set; }
        public string UpdatedOn { get; set; }
        /// <summary>Set if something wasn't saved</summary>
        public string Problem { get; set; }
    }

    public class BatchResult
    {
        public int Changed { get; set; }
        public int Unchanged { get; set; }
        public int Failed { get; set; }
        public bool Cancelled { get; set; }
        public string Problem { get; set; }
        public List<Row> Rows { get; set; } = new List<Row>();
    }

    /// <summary>
    /// Loads tracks from Media Center and changes them. Media Center's objects belong to the thread
    /// that made them, so everything here runs on that thread, and long work pauses to let it breathe.
    /// </summary>
    public class Editor
    {
        public const string StatusField = "LTEStatus";
        private const string StatusPrefix = "Lyrics Updated on ";

        private readonly ILibrary library;
        private readonly ILyricsService service;
        private ITrackList tracks;
        private bool cancelled;
        private int loads;
        private bool? statusFieldExists;
        private List<Undo> lastBatch = new List<Undo>();

        private class Undo { public int Id; public string Before, After, StatusBefore; }

        public Settings Settings { get; set; }

        /// <summary>What sentence case looks up names in</summary>
        public Names Names { get; set; } = new Names();

        /// <summary>Changes that the interface has but Media Center doesn't yet.</summary>
        public TrackEdit Unsaved { get; set; }

        /// <summary>Reports a label, the number done and the total.</summary>
        public Action<string, int, int> Progress { get; set; } = (label, done, total) => { };
        /// <summary>Lets the thread handle other messages.</summary>
        public Func<Task> Breathe { get; set; } = () => Task.Delay(1);
        public TimeSpan ServiceDelay { get; set; } = TimeSpan.FromMilliseconds(300);

        public Editor(ILibrary library, ILyricsService service, Settings settings)
        {
            this.library = library;
            this.service = service;
            Settings = settings;
        }

        /// <summary>Remembered until the list is loaded again, because Media Center has hundreds of fields to look through.</summary>
        public bool StatusFieldExists { get { return (statusFieldExists ?? (statusFieldExists = library.GetFields().Contains(StatusField))).Value; } }
        public void ForgetFields() { statusFieldExists = null; }
        private bool TrackStatus { get { return Settings.SaveStatus && StatusFieldExists; } }

        /// <param name="playlist">A position in the library's playlists, or -1 for Playing Now</param>
        /// <returns>The tracks, or null if another playlist was asked for in the meantime</returns>
        public async Task<List<Row>> Load(int playlist)
        {
            int load = ++loads;
            lastBatch.Clear();
            Unsaved = null;
            ForgetFields();
            bool status = TrackStatus;

            List<string> filters = new List<string>();
            if (Settings.HideImages) filters.Add("-[Media Type]=[Image]");
            if (Settings.HideVideo) filters.Add("-[Media Type]=[Video]");
            if (Settings.HideUpdated && status) filters.Add("[" + StatusField + "]=[]");

            ITrackList list = library.GetTracks(playlist, filters);
            tracks = list;
            List<Row> rows = new List<Row>(list.Count);
            await ForEach("Loading tracks", Enumerable.Range(0, list.Count).ToList(), i =>
            {
                if (load == loads)
                    rows.Add(MakeRow(i, list[i], status));
                return load == loads;
            });
            return load == loads ? rows : null;
        }

        private static Row MakeRow(int id, ITrack track, bool status)
        {
            return new Row
            {
                Id = id,
                Artist = track.Artist ?? "",
                Name = track.Name ?? "",
                Album = track.Album ?? "",
                HasLyrics = !string.IsNullOrEmpty(track.Lyrics),
                Updated = status && !string.IsNullOrEmpty(track.Get(StatusField, false))
            };
        }

        private ITrack Track(int id)
        {
            if (tracks == null || id < 0 || id >= tracks.Count)
                throw new InvalidOperationException("That track is no longer in the list. Refresh the list and try again.");
            return tracks[id];
        }

        public TrackEdit Open(int id)
        {
            ITrack track = Track(id);
            string lyrics = track.Lyrics ?? "";
            return new TrackEdit
            {
                Id = id,
                Artist = track.Artist ?? "",
                Name = track.Name ?? "",
                Album = track.Album ?? "",
                Lyrics = lyrics,
                Rating = track.Rating,
                Duration = track.Duration,
                Fields = Settings.CustomFields.GroupBy(f => f.Field).ToDictionary(f => f.Key, f => track.Get(f.Key, true) ?? ""),
                UpdatedOn = UpdatedOn(track),
                UnusualLineBreaks = lyrics != TextTools.FixLineBreaks(lyrics)
            };
        }

        private string UpdatedOn(ITrack track)
        {
            return TrackStatus ? (track.Get(StatusField, true) ?? "").Replace(StatusPrefix, "") : null;
        }

        public string Describe(int id) { return Track(id).Describe(); }
        public void Rate(int id, int stars) { Track(id).Rating = stars; }
        public void Preview(int id) { library.Preview(Track(id)); }

        /// <summary>Writes what differs from Media Center's copy of the track.</summary>
        public SaveResult Save(TrackEdit edit)
        {
            ITrack track = Track(edit.Id);
            List<string> problems = new List<string>();

            string before = track.Lyrics ?? "", after = TextTools.FixLineBreaks(edit.Lyrics);
            if (edit.FixLineBreaks ? before != after : TextTools.FixLineBreaks(before) != after)
            {
                WriteLyrics(track, after, TrackStatus);
                if (!Same(track.Lyrics, after))
                    problems.Add("the lyrics");
            }

            if (!Settings.ArtistReadOnly && (track.Artist ?? "") != edit.Artist)
            {
                track.Artist = edit.Artist;
                if (!Same(track.Artist, edit.Artist)) problems.Add("the artist");
            }
            if (!Settings.NameReadOnly && (track.Name ?? "") != edit.Name)
            {
                track.Name = edit.Name;
                if (!Same(track.Name, edit.Name)) problems.Add("the name");
            }
            if (!Settings.AlbumReadOnly && (track.Album ?? "") != edit.Album)
            {
                track.Album = edit.Album;
                if (!Same(track.Album, edit.Album)) problems.Add("the album");
            }

            foreach (CustomField field in Settings.CustomFields.Where(f => !f.ReadOnly))
            {
                string value;
                if (!edit.Fields.TryGetValue(field.Field, out value) || (track.Get(field.Field, true) ?? "") == value)
                    continue;
                if (field.Field == "Date")
                {
                    string date = ToMediaCenterDate(value);
                    if (date == null)
                        problems.Add("the date, because it couldn't be read");
                    else
                        track.Set(field.Field, date);
                }
                else
                    track.Set(field.Field, value);
            }

            Unsaved = null;
            return new SaveResult
            {
                Row = MakeRow(edit.Id, track, TrackStatus),
                UpdatedOn = UpdatedOn(track),
                Problem = problems.Count == 0 ? null : "Media Center didn't save " + string.Join(", ", problems) + "."
            };
        }

        /// <summary>Whether saving this would change anything.</summary>
        public bool Differs(TrackEdit edit)
        {
            TrackEdit now = Open(edit.Id);
            return TextTools.FixLineBreaks(now.Lyrics) != TextTools.FixLineBreaks(edit.Lyrics) || (edit.FixLineBreaks && now.UnusualLineBreaks) ||
                now.Artist != edit.Artist || now.Name != edit.Name || now.Album != edit.Album ||
                now.Fields.Any(f => edit.Fields.ContainsKey(f.Key) && edit.Fields[f.Key] != f.Value);
        }

        //Media Center may trim the ends of a value or store its line breaks differently
        private static bool Same(string a, string b)
        {
            return TextTools.FixLineBreaks(a).Trim() == TextTools.FixLineBreaks(b).Trim();
        }

        private static void WriteLyrics(ITrack track, string lyrics, bool status)
        {
            track.Lyrics = lyrics;
            if (status)
                track.Set(StatusField, StatusPrefix + DateTime.Now.ToString());
        }

        /// <summary>Media Center stores a date as the number of days since the end of 1899. A year alone is its first day.</summary>
        public static string ToMediaCenterDate(string text)
        {
            text = (text ?? "").Trim();
            if (text == "")
                return "";

            DateTime date;
            int year;
            if (text.Length <= 4 && int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out year) && (text.Length == 4 || text.Length == 2))
            {
                if (text.Length == 2)
                    year = CultureInfo.InvariantCulture.Calendar.ToFourDigitYear(year);
                if (year < 100)
                    return null;
                date = new DateTime(year, 1, 1);
            }
            else if (!DateTime.TryParse(text, out date) || date.Year < 100)
                return null;
            return ((int)Math.Floor(date.Date.ToOADate())).ToString(CultureInfo.InvariantCulture);
        }

        #region Whole lists

        public void Cancel() { cancelled = true; }

        /// <param name="action">autoCorrect, instrumental, clear or purgeStatus</param>
        public async Task<BatchResult> Batch(string action, IReadOnlyList<int> ids)
        {
            Func<string, string> change;
            string label;
            switch (action)
            {
                case "autoCorrect": label = "Correcting lyrics"; change = lyrics => lyrics == "" ? "" : TextTools.AutoCorrect(lyrics, Settings, Names); break;
                case "instrumental": label = "Marking as instrumental"; change = lyrics => TextTools.FixLineBreaks(Settings.Instrumental); break;
                case "clear": label = "Clearing lyrics"; change = lyrics => ""; break;
                case "purgeStatus": return await PurgeStatus(ids);
                default: throw new ArgumentException("There is no action called " + action);
            }

            BatchResult result = new BatchResult();
            bool status = TrackStatus;
            List<Undo> batch = new List<Undo>();
            result.Cancelled = !await ForEach(label, ids, id =>
            {
                Try(result, () =>
                {
                    ITrack track = Track(id);
                    string before = track.Lyrics ?? "";
                    ChangeInBatch(result, id, track, before, change(before), status, batch);
                });
                return true;
            });
            return result;
        }

        private void ChangeInBatch(BatchResult result, int id, ITrack track, string before, string after, bool status, List<Undo> batch)
        {
            if (before == after)
            {
                result.Unchanged++;
                return;
            }
            Undo undo = new Undo { Id = id, Before = before, After = after, StatusBefore = status ? track.Get(StatusField, false) ?? "" : null };
            WriteLyrics(track, after, status);
            if (Same(track.Lyrics, after))
            {
                result.Changed++;
                batch.Add(undo);
                //Not sooner, so that an action that changes nothing leaves the one before it to be undone
                lastBatch = batch;
            }
            else
                result.Failed++;
            result.Rows.Add(MakeRow(id, track, status));
        }

        private async Task<BatchResult> PurgeStatus(IReadOnlyList<int> ids)
        {
            BatchResult result = new BatchResult();
            if (!StatusFieldExists)
                return result;
            lastBatch.Clear();
            result.Cancelled = !await ForEach("Removing update dates", ids, id =>
            {
                Try(result, () =>
                {
                    ITrack track = Track(id);
                    if (string.IsNullOrEmpty(track.Get(StatusField, false)))
                    {
                        result.Unchanged++;
                        return;
                    }
                    track.Set(StatusField, "");
                    result.Changed++;
                    result.Rows.Add(MakeRow(id, track, true));
                });
                return true;
            });
            return result;
        }

        /// <summary>Puts back the lyrics that the last action on the list changed, except any edited since.</summary>
        public async Task<BatchResult> UndoBatch()
        {
            BatchResult result = new BatchResult();
            Dictionary<int, Undo> undo = lastBatch.ToDictionary(u => u.Id);
            lastBatch = new List<Undo>();
            await ForEach("Putting lyrics back", undo.Keys.ToList(), id =>
            {
                Try(result, () =>
                {
                    ITrack track = Track(id);
                    if (!Same(track.Lyrics, undo[id].After))
                    {
                        result.Unchanged++;
                        return;
                    }
                    track.Lyrics = undo[id].Before;
                    if (undo[id].StatusBefore != null)
                        track.Set(StatusField, undo[id].StatusBefore);
                    result.Changed++;
                    result.Rows.Add(MakeRow(id, track, TrackStatus));
                });
                return true;
            }, false);
            return result;
        }

        /// <summary>Fetches lyrics for the tracks that have none, and saves those that are surely the same recording.</summary>
        public async Task<BatchResult> FindMissing(IReadOnlyList<int> ids)
        {
            BatchResult result = new BatchResult();
            bool status = TrackStatus;
            int done = 0, errorsInARow = 0;
            cancelled = false;
            List<Undo> batch = new List<Undo>();

            foreach (int id in ids)
            {
                Progress("Finding lyrics", done++, ids.Count);
                if (cancelled)
                {
                    result.Cancelled = true;
                    break;
                }

                try
                {
                    ITrack track = Track(id);
                    if (!string.IsNullOrEmpty(track.Lyrics))
                        continue;
                    FoundLyrics found = await service.Match(track.Artist, track.Name, track.Album, track.Duration);
                    errorsInARow = 0;

                    //Something else may have added lyrics while the service was answering
                    string lyrics = found == null ? "" : LyricsFrom(found);
                    if (!string.IsNullOrEmpty(track.Lyrics))
                        lyrics = track.Lyrics;
                    ChangeInBatch(result, id, track, track.Lyrics ?? "", lyrics, status, batch);
                }
                catch (Exception e) when (e is HttpRequestException || e is TaskCanceledException)
                {
                    result.Failed++;
                    if (++errorsInARow == 3)
                    {
                        result.Problem = "The lyrics service isn't answering, so the search stopped. " + Explain(e);
                        break;
                    }
                }
                catch (Exception e)
                {
                    result.Failed++;
                    result.Problem = e.Message;
                }
                await Task.Delay(ServiceDelay);
            }
            Progress("", 0, 0);
            return result;
        }

        private string LyricsFrom(FoundLyrics found)
        {
            if (found.Instrumental)
                return TextTools.FixLineBreaks(Settings.Instrumental);
            return TextTools.FixLineBreaks(Settings.PreferSynced && found.Synced != "" ? found.Synced : found.Plain);
        }

        public async Task<IReadOnlyList<FoundLyrics>> Find(string artist, string name, double duration)
        {
            try
            {
                return await service.Search(artist, name, duration);
            }
            catch (Exception e) when (e is HttpRequestException || e is TaskCanceledException)
            {
                throw new InvalidOperationException("The lyrics service isn't answering. " + Explain(e));
            }
        }

        private static string Explain(Exception e)
        {
            return e is TaskCanceledException ? "It took too long." : (e.InnerException ?? e).Message;
        }

        private static void Try(BatchResult result, Action change)
        {
            try
            {
                change();
            }
            catch (Exception e)
            {
                result.Failed++;
                result.Problem = e.Message;
            }
        }

        /// <returns>False if it was stopped early</returns>
        private async Task<bool> ForEach(string label, IReadOnlyList<int> items, Func<int, bool> action, bool canCancel = true)
        {
            cancelled = false;
            Stopwatch sinceBreath = Stopwatch.StartNew();
            for (int i = 0; i < items.Count; i++)
            {
                if ((canCancel && cancelled) || !action(items[i]))
                    return false;
                if (sinceBreath.ElapsedMilliseconds > 100)
                {
                    Progress(label, i + 1, items.Count);
                    await Breathe();
                    sinceBreath.Restart();
                }
            }
            Progress("", 0, 0);
            return true;
        }

        #endregion
    }
}
