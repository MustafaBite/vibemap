using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using VibeMap.Utils;

namespace VibeMap.Services
{
    /// <summary>
    /// Netflix content provider.
    /// Netflix does not offer a public search API; when a TMDB API key is configured,
    /// this provider fetches live titles available on Netflix Türkiye (watch provider ID 8)
    /// with Turkish synopses and posters, and links directly to Netflix search.
    /// </summary>
    public class NetflixProvider : IPlatformProvider
    {
        private static readonly HttpClient Http = CreateClient();
        private readonly string _category; // "FİLMLER" or "DİZİLER"

        public NetflixProvider(string category)
        {
            _category = category;
        }

        private static HttpClient CreateClient()
        {
            var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("VibeMap/1.0");
            return client;
        }

        public string PlatformName => "Netflix";

        public async Task<Recommendation> SearchAsync(string query, string moodTag, string aiReason, bool isAiGenerated)
        {
            if (string.IsNullOrWhiteSpace(query)) return null;

            if (ConfigManager.HasTmdbKey)
            {
                var tmdbRec = await SearchTmdbAsync(query, moodTag, aiReason, isAiGenerated).ConfigureAwait(false);
                if (tmdbRec != null) return tmdbRec;
            }

            // Fallback link to Netflix search when TMDB key isn't configured
            if (isAiGenerated)
            {
                return new Recommendation
                {
                    Category = _category,
                    Mood = moodTag ?? "Mutlu",
                    Title = query,
                    Description = !string.IsNullOrWhiteSpace(aiReason)
                        ? aiReason
                        : "Netflix üzerinde bu içeriği hemen arayabilirsiniz.",
                    ImagePath = string.Empty,
                    ActionLink = BuildNetflixSearchUrl(query),
                    SourcePlatform = "AI + Netflix",
                    AiReason = aiReason,
                    IsAiGenerated = true
                };
            }

            return null;
        }

        public async Task<Recommendation> DiscoverOnNetflixAsync(string moodTag, ISet<string> excludedTitles)
        {
            if (!ConfigManager.HasTmdbKey) return null;

            try
            {
                string apiKey = ConfigManager.TmdbApiKey;
                bool isSeries = string.Equals(_category, "DİZİLER", StringComparison.OrdinalIgnoreCase);
                string endpoint = isSeries ? "discover/tv" : "discover/movie";
                string genres = MapMoodToTmdbGenres(moodTag, isSeries);

                string url = $"https://api.themoviedb.org/3/{endpoint}?api_key={Uri.EscapeDataString(apiKey)}" +
                             $"&language=tr-TR&watch_region=TR&with_watch_providers=8&sort_by=popularity.desc&with_genres={genres}";

                string json = await Http.GetStringAsync(url).ConfigureAwait(false);
                var obj = JObject.Parse(json);
                var results = obj["results"] as JArray;
                if (results == null || results.Count == 0) return null;

                var candidates = new List<JToken>();
                foreach (var item in results)
                {
                    string title = (isSeries ? item["name"] : item["title"])?.ToString();
                    if (string.IsNullOrWhiteSpace(title)) continue;
                    if (excludedTitles != null && excludedTitles.Contains(title)) continue;
                    candidates.Add(item);
                }

                if (candidates.Count == 0) return null;

                var rng = new Random();
                var chosen = candidates[rng.Next(candidates.Count)];
                return BuildFromTmdbToken(chosen, isSeries, moodTag, null, false);
            }
            catch
            {
                return null;
            }
        }

        private async Task<Recommendation> SearchTmdbAsync(string query, string moodTag, string aiReason, bool isAiGenerated)
        {
            try
            {
                string apiKey = ConfigManager.TmdbApiKey;
                bool isSeries = string.Equals(_category, "DİZİLER", StringComparison.OrdinalIgnoreCase);
                string endpoint = isSeries ? "search/tv" : "search/movie";

                string url = $"https://api.themoviedb.org/3/{endpoint}?api_key={Uri.EscapeDataString(apiKey)}" +
                             $"&language=tr-TR&query={Uri.EscapeDataString(query)}";

                string json = await Http.GetStringAsync(url).ConfigureAwait(false);
                var obj = JObject.Parse(json);
                var first = obj.SelectToken("results[0]");
                if (first == null) return null;

                return BuildFromTmdbToken(first, isSeries, moodTag, aiReason, isAiGenerated);
            }
            catch
            {
                return null;
            }
        }

        private Recommendation BuildFromTmdbToken(JToken token, bool isSeries, string moodTag, string aiReason, bool isAiGenerated)
        {
            string title = (isSeries ? token["name"] : token["title"])?.ToString();
            string overview = token["overview"]?.ToString();
            string posterPath = token["poster_path"]?.ToString();
            string backdropPath = token["backdrop_path"]?.ToString();

            string imageUrl = string.Empty;
            if (!string.IsNullOrWhiteSpace(backdropPath))
                imageUrl = "https://image.tmdb.org/t/p/w780" + backdropPath;
            else if (!string.IsNullOrWhiteSpace(posterPath))
                imageUrl = "https://image.tmdb.org/t/p/w500" + posterPath;

            string desc = !string.IsNullOrWhiteSpace(aiReason)
                ? aiReason
                : (!string.IsNullOrWhiteSpace(overview) ? overview : "Netflix Türkiye kataloğundan önerildi.");

            return new Recommendation
            {
                Category = _category,
                Mood = moodTag ?? "Mutlu",
                Title = title,
                Description = desc,
                ImagePath = imageUrl,
                ActionLink = BuildNetflixSearchUrl(title),
                SourcePlatform = isAiGenerated ? "AI + Netflix" : "Netflix (TMDB)",
                AiReason = aiReason,
                IsAiGenerated = isAiGenerated
            };
        }

        private static string MapMoodToTmdbGenres(string moodTag, bool isSeries)
        {
            string m = (moodTag ?? "").ToLowerInvariant();
            if (isSeries)
            {
                if (m.Contains("mutlu") || m.Contains("keyifli")) return "35";
                if (m.Contains("üzgün")) return "18";
                if (m.Contains("yorgun")) return "10751,35";
                if (m.Contains("stresli")) return "9648,80";
                if (m.Contains("yalnız")) return "18,10765";
                if (m.Contains("sıkılmış")) return "10759,10765";
                if (m.Contains("heyecanlı")) return "10759";
                if (m.Contains("öfkeli")) return "80,10759";
                return "18";
            }
            else
            {
                if (m.Contains("mutlu") || m.Contains("keyifli")) return "35";
                if (m.Contains("üzgün")) return "18";
                if (m.Contains("yorgun")) return "16,10751";
                if (m.Contains("stresli")) return "53,9648";
                if (m.Contains("yalnız")) return "18,10749";
                if (m.Contains("sıkılmış")) return "12,878";
                if (m.Contains("heyecanlı")) return "28,12";
                if (m.Contains("öfkeli")) return "28,80";
                return "35";
            }
        }

        public static string BuildNetflixSearchUrl(string query)
        {
            return "https://www.netflix.com/search?q=" + Uri.EscapeDataString(query ?? string.Empty);
        }
    }
}
