using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Threading.Tasks;
using VibeMap.Entities;
using VibeMap.Utils;

namespace VibeMap.Services
{
    public class Recommendation
    {
        public string Category { get; set; }
        public string Mood { get; set; }
        public string Title { get; set; }
        public string ImagePath { get; set; }
        public string Description { get; set; }
        public string ActionLink { get; set; }
        public string SourcePlatform { get; set; }
        public string AiReason { get; set; }
        public bool IsAiGenerated { get; set; }

        public ContentItem ToEntity()
        {
            return ContentItem.Create(
                Category,
                Mood,
                Title,
                Description,
                ImagePath,
                ActionLink,
                SourcePlatform,
                AiReason,
                IsAiGenerated);
        }

        public string GetActionButtonText()
        {
            return ToEntity().GetActionButtonText();
        }

        public string GetPlatformBadgeText()
        {
            if (!string.IsNullOrWhiteSpace(SourcePlatform))
                return SourcePlatform;
            return ToEntity().GetPlatformDisplayName();
        }
    }

    public static class RecommendationService
    {
        private static readonly Random _rng = new Random();

        public static List<Recommendation> GetAllRecommendations()
        {
            var list = new List<Recommendation>();
            try
            {
                using (var con = DbConnection.GetCatalogConnection())
                {
                    con.Open();
                    using (var cmd = new SQLiteCommand("SELECT * FROM Recommendations ORDER BY Category, Title", con))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var rec = new Recommendation
                            {
                                Category = reader["Category"].ToString(),
                                Mood = reader["Mood"].ToString(),
                                Title = reader["Title"].ToString(),
                                Description = reader["Description"].ToString(),
                                ImagePath = reader["ImagePath"].ToString(),
                                ActionLink = reader["ActionLink"].ToString()
                            };
                            rec.SourcePlatform = rec.ToEntity().GetPlatformDisplayName();
                            list.Add(rec);
                        }
                    }
                }
            }
            catch
            {
                // Return empty list if catalog read fails
            }
            return list;
        }

        /// <summary>
        /// End-to-end smart recommendation pipeline:
        /// 1. AI suggestion (Gemini/OpenAI) -> live lookup on Steam / Spotify / Netflix(TMDB)
        /// 2. Live platform discovery (TMDB Netflix TR) when configured
        /// 3. Local CatalogStore.db with full 8-mood matching (plus live cover enrichment for Steam/Music)
        /// </summary>
        public static async Task<Recommendation> GetSmartRecommendationAsync(
            string username,
            string category,
            string moodText,
            ISet<string> sessionExcludedTitles = null)
        {
            var trackedTitles = GetTrackedTitles(username);
            if (sessionExcludedTitles != null)
            {
                foreach (var t in sessionExcludedTitles)
                    trackedTitles.Add(t);
            }

            IPlatformProvider provider = CreateProvider(category);

            // 1. Try AI API (Gemini or OpenAI) if configured
            if (ConfigManager.HasAiKey)
            {
                var aiSuggestion = await AiRecommendationService
                    .GetSuggestionAsync(category, moodText, trackedTitles)
                    .ConfigureAwait(false);

                if (aiSuggestion != null && !trackedTitles.Contains(aiSuggestion.Title))
                {
                    Recommendation liveRec = await provider
                        .SearchAsync(aiSuggestion.SearchQuery, aiSuggestion.MoodTag, aiSuggestion.Reason, true)
                        .ConfigureAwait(false);

                    if (liveRec != null)
                    {
                        liveRec.SourcePlatform = aiSuggestion.ProviderName + " + " + provider.PlatformName;
                        SaveHistory(username, liveRec, moodText);
                        return liveRec;
                    }
                }
            }

            // 2. Analyze mood locally
            var moodAnalysis = SmartRecommendationEngine.AnalyzeMood(moodText, category);
            string primaryMood = moodAnalysis.Mood.FirstOrDefault() ?? "Mutlu";

            // 3. For Netflix Movies/Series, try live TMDB Netflix Türkiye discovery when key is set
            if (ConfigManager.HasTmdbKey &&
                (string.Equals(category, "FİLMLER", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(category, "DİZİLER", StringComparison.OrdinalIgnoreCase)))
            {
                var netflixProvider = new NetflixProvider(category);
                var tmdbRec = await netflixProvider.DiscoverOnNetflixAsync(primaryMood, trackedTitles).ConfigureAwait(false);
                if (tmdbRec != null)
                {
                    SaveHistory(username, tmdbRec, moodText);
                    return tmdbRec;
                }
            }

            // 4. Local catalog matching ALL 8 moods accurately
            var localRec = GetLocalRecommendation(trackedTitles, category, moodAnalysis);
            if (localRec != null)
            {
                // Live enrichment for Music (Spotify / iTunes cover) and Games (Steam fresh link/image)
                if (string.Equals(category, "MÜZİK", StringComparison.OrdinalIgnoreCase))
                {
                    var enriched = await provider.SearchAsync(localRec.Title, localRec.Mood, localRec.Description, false).ConfigureAwait(false);
                    if (enriched != null)
                    {
                        if (!string.IsNullOrWhiteSpace(enriched.ImagePath)) localRec.ImagePath = enriched.ImagePath;
                        if (!string.IsNullOrWhiteSpace(enriched.ActionLink)) localRec.ActionLink = enriched.ActionLink;
                        localRec.SourcePlatform = enriched.SourcePlatform;
                    }
                }
                else if (string.Equals(category, "OYUNLAR", StringComparison.OrdinalIgnoreCase) &&
                         string.IsNullOrWhiteSpace(localRec.ImagePath))
                {
                    var enriched = await provider.SearchAsync(localRec.Title, localRec.Mood, localRec.Description, false).ConfigureAwait(false);
                    if (enriched != null)
                    {
                        localRec.ImagePath = enriched.ImagePath;
                        localRec.ActionLink = enriched.ActionLink;
                        localRec.SourcePlatform = "Steam";
                    }
                }

                SaveHistory(username, localRec, moodText);
            }

            return localRec;
        }

        public static Recommendation GetRecommendation(string username, string category, string mood)
        {
            var trackedTitles = GetTrackedTitles(username);
            var moodAnalysis = SmartRecommendationEngine.AnalyzeMood(mood, category);
            return GetLocalRecommendation(trackedTitles, category, moodAnalysis);
        }

        private static IPlatformProvider CreateProvider(string category)
        {
            switch ((category ?? "").ToUpperInvariant())
            {
                case "OYUNLAR":
                    return new SteamProvider();
                case "MÜZİK":
                case "MUZIK":
                    return new SpotifyProvider();
                default:
                    return new NetflixProvider(category);
            }
        }

        private static HashSet<string> GetTrackedTitles(string username)
        {
            var trackedTitles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                using (var con = DbConnection.GetUserConnection())
                {
                    con.Open();
                    using (var cmd = new SQLiteCommand("SELECT Title FROM UserActions WHERE Username = @u", con))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                                trackedTitles.Add(reader["Title"].ToString());
                        }
                    }
                }
            }
            catch
            {
            }
            return trackedTitles;
        }

        private static Recommendation GetLocalRecommendation(
            HashSet<string> trackedTitles,
            string category,
            Models.MoodAnalysisResult moodAnalysis)
        {
            var targetMoods = new HashSet<string>(moodAnalysis.Mood, StringComparer.OrdinalIgnoreCase);
            if (targetMoods.Count == 0) targetMoods.Add("Mutlu");

            // Add close fallback aliases only for games whose older dataset used Enerjik/Gergin
            var aliasMoods = new HashSet<string>(targetMoods, StringComparer.OrdinalIgnoreCase);
            if (aliasMoods.Contains("Heyecanlı") || aliasMoods.Contains("Öfkeli")) aliasMoods.Add("Enerjik");
            if (aliasMoods.Contains("Stresli") || aliasMoods.Contains("Üzgün") || aliasMoods.Contains("Yalnız")) aliasMoods.Add("Gergin");
            if (aliasMoods.Contains("Yorgun") || aliasMoods.Contains("Sıkılmış")) aliasMoods.Add("Mutlu");

            var filteredRecs = new List<Recommendation>();
            try
            {
                using (var con = DbConnection.GetCatalogConnection())
                {
                    con.Open();
                    string query = @"SELECT * FROM Recommendations WHERE Category = @c";
                    using (var cmd = new SQLiteCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@c", category);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string title = reader["Title"].ToString();
                                if (trackedTitles.Contains(title)) continue;

                                var rec = new Recommendation
                                {
                                    Category = reader["Category"].ToString(),
                                    Mood = reader["Mood"].ToString(),
                                    Title = title,
                                    Description = reader["Description"].ToString(),
                                    ImagePath = reader["ImagePath"].ToString(),
                                    ActionLink = reader["ActionLink"].ToString(),
                                    IsAiGenerated = false
                                };
                                rec.SourcePlatform = rec.ToEntity().GetPlatformDisplayName() + " (Yerel)";
                                filteredRecs.Add(rec);
                            }
                        }
                    }
                }
            }
            catch
            {
                return null;
            }

            if (filteredRecs.Count == 0) return null;

            // Priority 1: Exact mood match
            var exactMatches = filteredRecs.Where(r => targetMoods.Contains(r.Mood)).ToList();
            if (exactMatches.Count > 0)
                return exactMatches[_rng.Next(exactMatches.Count)];

            // Priority 2: Related mood alias match (for legacy Enerjik/Gergin game rows)
            var aliasMatches = filteredRecs.Where(r => aliasMoods.Contains(r.Mood)).ToList();
            if (aliasMatches.Count > 0)
                return aliasMatches[_rng.Next(aliasMatches.Count)];

            // Priority 3: Genre keyword match in description
            if (moodAnalysis.PreferredGenres != null && moodAnalysis.PreferredGenres.Count > 0)
            {
                var genreMatches = filteredRecs.Where(r =>
                    moodAnalysis.PreferredGenres.Any(g =>
                        (r.Description ?? "").IndexOf(g, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
                if (genreMatches.Count > 0)
                    return genreMatches[_rng.Next(genreMatches.Count)];
            }

            return filteredRecs[_rng.Next(filteredRecs.Count)];
        }

        private static void SaveHistory(string username, Recommendation rec, string moodText)
        {
            if (string.IsNullOrWhiteSpace(username) || rec == null) return;
            try
            {
                using (var con = DbConnection.GetUserConnection())
                {
                    con.Open();
                    using (var cmd = new SQLiteCommand(
                        @"INSERT INTO RecommendationHistory (Username, Category, MoodInput, Title, SourcePlatform, ActionLink, Timestamp)
                          VALUES (@u, @c, @m, @t, @p, @a, @tm)", con))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        cmd.Parameters.AddWithValue("@c", rec.Category ?? "");
                        cmd.Parameters.AddWithValue("@m", moodText ?? "");
                        cmd.Parameters.AddWithValue("@t", rec.Title ?? "");
                        cmd.Parameters.AddWithValue("@p", rec.SourcePlatform ?? "");
                        cmd.Parameters.AddWithValue("@a", rec.ActionLink ?? "");
                        cmd.Parameters.AddWithValue("@tm", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                // Non-critical history logging
            }
        }
    }
}
