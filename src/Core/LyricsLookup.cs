using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace LyricsEditor
{
    public class FoundLyrics
    {
        public string Artist { get; set; }
        public string Name { get; set; }
        public string Album { get; set; }
        public double Duration { get; set; }
        public bool Instrumental { get; set; }
        public string Plain { get; set; } = "";
        /// <summary>The same lyrics with a time at the start of each line, if the service has them</summary>
        public string Synced { get; set; } = "";
    }

    /// <summary>A service that lyrics can be fetched from without a web browser.</summary>
    public interface ILyricsService
    {
        /// <summary>The lyrics of exactly this recording, or null.</summary>
        Task<FoundLyrics> Match(string artist, string name, string album, double duration);
        /// <summary>Everything that might be this track, closest first.</summary>
        Task<IReadOnlyList<FoundLyrics>> Search(string artist, string name, double duration);
    }

    /// <summary>LRCLIB, a free lyrics database that needs no account. See https://lrclib.net/docs</summary>
    public class LrcLib : ILyricsService
    {
        private readonly HttpClient http;

        public LrcLib(HttpMessageHandler handler)
        {
            http = new HttpClient(handler) { BaseAddress = new Uri("https://lrclib.net/api/"), Timeout = TimeSpan.FromSeconds(20) };
            http.DefaultRequestHeaders.UserAgent.ParseAdd("LyricsEditor/3.0");
        }

        public async Task<FoundLyrics> Match(string artist, string name, string album, double duration)
        {
            if (string.IsNullOrWhiteSpace(artist) || string.IsNullOrWhiteSpace(name))
                return null;

            //LRCLIB accepts a difference of 2 seconds in the length, which tells recordings apart
            bool lengthKnown = duration >= 1 && duration <= 3600;
            if (!string.IsNullOrWhiteSpace(album))
            {
                FoundLyrics found = await Get(artist, name, album, lengthKnown ? duration : 0).ConfigureAwait(false);
                if (found != null)
                    return found;
            }
            return lengthKnown ? await Get(artist, name, null, duration).ConfigureAwait(false) : null;
        }

        private async Task<FoundLyrics> Get(string artist, string name, string album, double duration)
        {
            JToken json = await Request("get" + Query(
                "artist_name", artist, "track_name", name, "album_name", album,
                "duration", duration > 0 ? Math.Round(duration).ToString(CultureInfo.InvariantCulture) : null)).ConfigureAwait(false);
            FoundLyrics found = json == null ? null : Read(json);
            return found != null && (found.Instrumental || found.Plain != "") ? found : null;
        }

        public async Task<IReadOnlyList<FoundLyrics>> Search(string artist, string name, double duration)
        {
            if (string.IsNullOrWhiteSpace(name))
                return new FoundLyrics[0];

            List<FoundLyrics> found = await SearchOnce(artist, name).ConfigureAwait(false);
            string shorter = WithoutExtras(name);
            if (found.Count == 0 && shorter != name)
                found = await SearchOnce(artist, shorter).ConfigureAwait(false);

            //OrderBy keeps the service's own order for ties
            return duration > 0 ? found.OrderBy(f => Math.Abs(f.Duration - duration) > 2).ToList() : found;
        }

        private async Task<List<FoundLyrics>> SearchOnce(string artist, string name)
        {
            JToken json = await Request("search" + Query("track_name", name, "artist_name", artist)).ConfigureAwait(false);
            return (json as JArray ?? new JArray()).Select(Read).Where(f => f.Instrumental || f.Plain != "").Take(20).ToList();
        }

        /// <summary>"Song (Live) - 2011 Remaster" becomes "Song"</summary>
        public static string WithoutExtras(string name)
        {
            string result = Regex.Replace(name, @"\s*[\(\[][^\)\]]*[\)\]]|\s+-\s+.*(remaster|version|edit|mix|live|mono|stereo).*$|\s+(feat|ft)\.?\s.*$", "", RegexOptions.IgnoreCase).Trim();
            return result == "" ? name : result;
        }

        private async Task<JToken> Request(string path)
        {
            using (HttpResponseMessage response = await http.GetAsync(path).ConfigureAwait(false))
            {
                if (response.StatusCode == HttpStatusCode.NotFound)
                    return null;
                if (!response.IsSuccessStatusCode)
                    throw new HttpRequestException("LRCLIB answered with error " + (int)response.StatusCode + ".");
                try
                {
                    return Json.Parse(await response.Content.ReadAsStringAsync().ConfigureAwait(false));
                }
                catch (JsonException)
                {
                    throw new HttpRequestException("LRCLIB sent an answer that couldn't be read.");
                }
            }
        }

        private static FoundLyrics Read(JToken json)
        {
            string plain = (string)json["plainLyrics"] ?? "", synced = (string)json["syncedLyrics"] ?? "";
            return new FoundLyrics
            {
                Artist = (string)json["artistName"] ?? "",
                Name = (string)json["trackName"] ?? "",
                Album = (string)json["albumName"] ?? "",
                Duration = (double?)json["duration"] ?? 0,
                Instrumental = (bool?)json["instrumental"] ?? false,
                Plain = plain != "" ? plain : TextTools.RemoveTimestamps(synced).Trim(),
                Synced = synced
            };
        }

        private static string Query(params string[] pairs)
        {
            List<string> parts = new List<string>();
            for (int i = 0; i < pairs.Length; i += 2)
                if (!string.IsNullOrWhiteSpace(pairs[i + 1]))
                    parts.Add(pairs[i] + "=" + Uri.EscapeDataString(pairs[i + 1]));
            return "?" + string.Join("&", parts);
        }
    }
}
