using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using VibeMap.Utils;

namespace VibeMap.Services
{
    /// <summary>
    /// Live Music provider using Spotify Web API (client credentials flow) when configured.
    /// When Spotify keys are not configured, falls back to the free keyless iTunes Search API
    /// for real track metadata + album cover while linking directly to Spotify search.
    /// </summary>
    public class SpotifyProvider : IPlatformProvider
    {
        private static readonly HttpClient Http = CreateClient();
        private static string _cachedToken;
        private static DateTime _tokenExpiresUtc = DateTime.MinValue;

        private static HttpClient CreateClient()
        {
            var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("VibeMap/1.0");
            return client;
        }

        public string PlatformName => "Spotify";

        public async Task<Recommendation> SearchAsync(string query, string moodTag, string aiReason, bool isAiGenerated)
        {
            if (string.IsNullOrWhiteSpace(query)) return null;

            string cleanedQuery = query.Replace(" - ", " ").Trim();

            if (ConfigManager.HasSpotifyKeys)
            {
                var spotifyRec = await SearchSpotifyApiAsync(cleanedQuery, moodTag, aiReason, isAiGenerated).ConfigureAwait(false);
                if (spotifyRec != null) return spotifyRec;
            }

            var deezerRec = await SearchDeezerWithSpotifyLinkAsync(cleanedQuery, moodTag, aiReason, isAiGenerated).ConfigureAwait(false);
            if (deezerRec != null) return deezerRec;

            return await SearchItunesWithSpotifyLinkAsync(cleanedQuery, moodTag, aiReason, isAiGenerated).ConfigureAwait(false);
        }

        private static async Task<Recommendation> SearchDeezerWithSpotifyLinkAsync(string query, string moodTag, string aiReason, bool isAiGenerated)
        {
            try
            {
                string url = "https://api.deezer.com/search?limit=1&q=" + Uri.EscapeDataString(query);
                string json = await Http.GetStringAsync(url).ConfigureAwait(false);
                var obj = JObject.Parse(json);
                var item = obj.SelectToken("data[0]");
                if (item == null) return null;

                string trackName = item["title"]?.ToString();
                string artistName = item.SelectToken("artist.name")?.ToString() ?? "";
                string albumName = item.SelectToken("album.title")?.ToString() ?? "";
                string artwork = item.SelectToken("album.cover_big")?.ToString()
                                 ?? item.SelectToken("album.cover_medium")?.ToString() ?? "";

                if (string.IsNullOrWhiteSpace(trackName)) return null;

                string title = string.IsNullOrWhiteSpace(artistName) ? trackName : (trackName + " - " + artistName);
                string desc = !string.IsNullOrWhiteSpace(aiReason)
                    ? aiReason
                    : $"Albüm: {albumName}. Dinlemek için Spotify'da açabilirsiniz.";

                return new Recommendation
                {
                    Category = "MÜZİK",
                    Mood = moodTag ?? "Mutlu",
                    Title = title,
                    Description = desc,
                    ImagePath = artwork,
                    ActionLink = BuildSpotifySearchUrl(trackName + " " + artistName),
                    SourcePlatform = isAiGenerated ? "AI + Spotify" : "Spotify (Canlı Kapak)",
                    AiReason = aiReason,
                    IsAiGenerated = isAiGenerated
                };
            }
            catch
            {
                return null;
            }
        }

        private static async Task<string> GetSpotifyTokenAsync()
        {
            if (!string.IsNullOrEmpty(_cachedToken) && DateTime.UtcNow < _tokenExpiresUtc)
                return _cachedToken;

            string clientId = ConfigManager.SpotifyClientId;
            string clientSecret = ConfigManager.SpotifyClientSecret;
            string credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes(clientId + ":" + clientSecret));

            using (var request = new HttpRequestMessage(HttpMethod.Post, "https://accounts.spotify.com/api/token"))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);
                request.Content = new StringContent("grant_type=client_credentials", Encoding.UTF8, "application/x-www-form-urlencoded");

                using (var response = await Http.SendAsync(request).ConfigureAwait(false))
                {
                    if (!response.IsSuccessStatusCode) return null;
                    string json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    var obj = JObject.Parse(json);
                    string token = obj["access_token"]?.ToString();
                    int expiresIn = obj["expires_in"]?.Value<int>() ?? 3600;
                    _cachedToken = token;
                    _tokenExpiresUtc = DateTime.UtcNow.AddSeconds(Math.Max(60, expiresIn - 60));
                    return token;
                }
            }
        }

        private static async Task<Recommendation> SearchSpotifyApiAsync(string query, string moodTag, string aiReason, bool isAiGenerated)
        {
            try
            {
                string token = await GetSpotifyTokenAsync().ConfigureAwait(false);
                if (string.IsNullOrEmpty(token)) return null;

                string url = "https://api.spotify.com/v1/search?type=track&limit=1&market=TR&q=" + Uri.EscapeDataString(query);
                using (var request = new HttpRequestMessage(HttpMethod.Get, url))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    using (var response = await Http.SendAsync(request).ConfigureAwait(false))
                    {
                        if (!response.IsSuccessStatusCode) return null;
                        string json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                        var obj = JObject.Parse(json);
                        var track = obj.SelectToken("tracks.items[0]");
                        if (track == null) return null;

                        string name = track["name"]?.ToString();
                        string artist = track.SelectToken("artists[0].name")?.ToString() ?? "";
                        string album = track.SelectToken("album.name")?.ToString() ?? "";
                        string image = track.SelectToken("album.images[0].url")?.ToString() ?? "";
                        string spotifyUrl = track.SelectToken("external_urls.spotify")?.ToString()
                                            ?? BuildSpotifySearchUrl(name + " " + artist);

                        string title = string.IsNullOrWhiteSpace(artist) ? name : (name + " - " + artist);
                        string desc = !string.IsNullOrWhiteSpace(aiReason)
                            ? aiReason
                            : $"Spotify üzerinden canlı olarak bulundu. Albüm: {album}";

                        return new Recommendation
                        {
                            Category = "MÜZİK",
                            Mood = moodTag ?? "Mutlu",
                            Title = title,
                            Description = desc,
                            ImagePath = image,
                            ActionLink = spotifyUrl,
                            SourcePlatform = isAiGenerated ? "AI + Spotify" : "Spotify",
                            AiReason = aiReason,
                            IsAiGenerated = isAiGenerated
                        };
                    }
                }
            }
            catch
            {
                return null;
            }
        }

        private static async Task<Recommendation> SearchItunesWithSpotifyLinkAsync(string query, string moodTag, string aiReason, bool isAiGenerated)
        {
            try
            {
                string url = "https://itunes.apple.com/search?entity=song&country=TR&limit=1&term=" + Uri.EscapeDataString(query);
                string json = await Http.GetStringAsync(url).ConfigureAwait(false);
                var obj = JObject.Parse(json);
                var item = obj.SelectToken("results[0]");
                if (item == null) return null;

                string trackName = item["trackName"]?.ToString();
                string artistName = item["artistName"]?.ToString() ?? "";
                string albumName = item["collectionName"]?.ToString() ?? "";
                string artwork = item["artworkUrl100"]?.ToString() ?? "";
                if (!string.IsNullOrEmpty(artwork))
                    artwork = artwork.Replace("100x100bb", "600x600bb");

                string title = string.IsNullOrWhiteSpace(artistName) ? trackName : (trackName + " - " + artistName);
                string desc = !string.IsNullOrWhiteSpace(aiReason)
                    ? aiReason
                    : $"Albüm: {albumName}. Dinlemek için Spotify'da açabilirsiniz.";

                return new Recommendation
                {
                    Category = "MÜZİK",
                    Mood = moodTag ?? "Mutlu",
                    Title = title,
                    Description = desc,
                    ImagePath = artwork,
                    ActionLink = BuildSpotifySearchUrl(trackName + " " + artistName),
                    SourcePlatform = isAiGenerated ? "AI + Spotify" : "Spotify (Arama)",
                    AiReason = aiReason,
                    IsAiGenerated = isAiGenerated
                };
            }
            catch
            {
                return null;
            }
        }

        public static string BuildSpotifySearchUrl(string query)
        {
            return "https://open.spotify.com/search/" + Uri.EscapeDataString(query ?? string.Empty);
        }
    }
}
