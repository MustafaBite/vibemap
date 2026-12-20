using System;
using System.Collections.Generic;
using System.Linq;
using VibeMap.Models;

namespace VibeMap.Services
{
    /// <summary>
    /// Smart Recommendation Engine - Local, offline mood analysis and genre matching system.
    /// Supports all 8 VibeMap moods and all 4 categories (FİLMLER, DİZİLER, OYUNLAR, MÜZİK).
    /// </summary>
    public static class SmartRecommendationEngine
    {
        private static readonly string[] CanonicalMoods =
        {
            "Mutlu", "Üzgün", "Yorgun", "Stresli", "Yalnız", "Sıkılmış", "Heyecanlı", "Öfkeli"
        };

        private static readonly Dictionary<string, Dictionary<string, double>> KeywordWeights =
            new Dictionary<string, Dictionary<string, double>>(StringComparer.OrdinalIgnoreCase)
            {
                // Mutlu / Keyifli
                { "mutlu", new Dictionary<string, double> { { "Mutlu", 30 } } },
                { "keyifli", new Dictionary<string, double> { { "Mutlu", 28 } } },
                { "harika", new Dictionary<string, double> { { "Mutlu", 22 }, { "Heyecanlı", 12 } } },
                { "güzel", new Dictionary<string, double> { { "Mutlu", 18 } } },
                { "neşeli", new Dictionary<string, double> { { "Mutlu", 26 } } },
                { "huzurlu", new Dictionary<string, double> { { "Mutlu", 16 }, { "Yorgun", 10 } } },
                { "sakin", new Dictionary<string, double> { { "Yorgun", 18 }, { "Mutlu", 10 } } },
                { "iyi", new Dictionary<string, double> { { "Mutlu", 14 } } },

                // Heyecanlı / Enerjik
                { "heyecanlı", new Dictionary<string, double> { { "Heyecanlı", 30 } } },
                { "heyecan", new Dictionary<string, double> { { "Heyecanlı", 26 } } },
                { "enerjik", new Dictionary<string, double> { { "Heyecanlı", 28 }, { "Mutlu", 10 } } },
                { "motive", new Dictionary<string, double> { { "Heyecanlı", 24 }, { "Mutlu", 10 } } },
                { "coşkulu", new Dictionary<string, double> { { "Heyecanlı", 28 }, { "Mutlu", 12 } } },
                { "aksiyon", new Dictionary<string, double> { { "Heyecanlı", 22 } } },

                // Üzgün
                { "üzgün", new Dictionary<string, double> { { "Üzgün", 30 } } },
                { "hüzünlü", new Dictionary<string, double> { { "Üzgün", 28 } } },
                { "hüzün", new Dictionary<string, double> { { "Üzgün", 24 } } },
                { "ağlamak", new Dictionary<string, double> { { "Üzgün", 25 } } },
                { "kötü", new Dictionary<string, double> { { "Üzgün", 18 }, { "Stresli", 10 } } },
                { "kırgın", new Dictionary<string, double> { { "Üzgün", 24 }, { "Yalnız", 12 } } },
                { "mutsuz", new Dictionary<string, double> { { "Üzgün", 26 } } },

                // Yorgun
                { "yorgun", new Dictionary<string, double> { { "Yorgun", 30 } } },
                { "bitkin", new Dictionary<string, double> { { "Yorgun", 28 } } },
                { "uykulu", new Dictionary<string, double> { { "Yorgun", 26 } } },
                { "tükenmiş", new Dictionary<string, double> { { "Yorgun", 24 }, { "Stresli", 14 } } },
                { "dinlenmek", new Dictionary<string, double> { { "Yorgun", 22 } } },

                // Stresli
                { "stresli", new Dictionary<string, double> { { "Stresli", 30 } } },
                { "stres", new Dictionary<string, double> { { "Stresli", 28 } } },
                { "gergin", new Dictionary<string, double> { { "Stresli", 26 } } },
                { "kaygılı", new Dictionary<string, double> { { "Stresli", 26 } } },
                { "endişeli", new Dictionary<string, double> { { "Stresli", 24 } } },
                { "bunalmış", new Dictionary<string, double> { { "Stresli", 25 }, { "Yorgun", 10 } } },
                { "panik", new Dictionary<string, double> { { "Stresli", 28 } } },
                { "sınav", new Dictionary<string, double> { { "Stresli", 18 } } },

                // Yalnız
                { "yalnız", new Dictionary<string, double> { { "Yalnız", 30 } } },
                { "tek", new Dictionary<string, double> { { "Yalnız", 14 } } },
                { "özledim", new Dictionary<string, double> { { "Yalnız", 24 }, { "Üzgün", 12 } } },
                { "özlem", new Dictionary<string, double> { { "Yalnız", 22 }, { "Üzgün", 12 } } },
                { "sessiz", new Dictionary<string, double> { { "Yalnız", 14 }, { "Yorgun", 10 } } },

                // Sıkılmış
                { "sıkılmış", new Dictionary<string, double> { { "Sıkılmış", 30 } } },
                { "sıkıldım", new Dictionary<string, double> { { "Sıkılmış", 30 } } },
                { "sıkkın", new Dictionary<string, double> { { "Sıkılmış", 24 } } },
                { "bunaldım", new Dictionary<string, double> { { "Sıkılmış", 20 }, { "Stresli", 14 } } },
                { "boşluk", new Dictionary<string, double> { { "Sıkılmış", 18 }, { "Yalnız", 14 } } },
                { "monoton", new Dictionary<string, double> { { "Sıkılmış", 25 } } },

                // Öfkeli
                { "öfkeli", new Dictionary<string, double> { { "Öfkeli", 30 } } },
                { "sinirli", new Dictionary<string, double> { { "Öfkeli", 28 } } },
                { "kızgın", new Dictionary<string, double> { { "Öfkeli", 28 } } },
                { "sinir", new Dictionary<string, double> { { "Öfkeli", 24 } } },
                { "gıcık", new Dictionary<string, double> { { "Öfkeli", 18 } } },
                { "nefret", new Dictionary<string, double> { { "Öfkeli", 22 } } }
            };

        private static readonly Dictionary<string, string[]> GenreMappings =
            new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
            {
                // FİLMLER
                { "FİLMLER_Mutlu", new[] { "Komedi", "Romantik Komedi", "Aile", "Animasyon", "Gizem" } },
                { "FİLMLER_Heyecanlı", new[] { "Aksiyon", "Macera", "Bilim Kurgu", "Gerilim" } },
                { "FİLMLER_Stresli", new[] { "Gerilim", "Psikolojik Gerilim", "Gizem", "Bilim Kurgu" } },
                { "FİLMLER_Üzgün", new[] { "Drama", "Biyografi", "Savaş", "Sanat Filmi" } },
                { "FİLMLER_Yorgun", new[] { "Hafif Drama", "Sakin Macera", "Aile", "Animasyon" } },
                { "FİLMLER_Öfkeli", new[] { "Aksiyon", "İntikam", "Suç", "Western" } },
                { "FİLMLER_Yalnız", new[] { "Drama", "Gizem", "Romantik" } },
                { "FİLMLER_Sıkılmış", new[] { "Macera", "Gizem", "Animasyon", "Bilim Kurgu" } },

                // DİZİLER
                { "DİZİLER_Mutlu", new[] { "Komedi", "Sitcom", "Romantik Komedi", "Reality" } },
                { "DİZİLER_Heyecanlı", new[] { "Aksiyon", "Macera", "Bilim Kurgu", "Fantastik" } },
                { "DİZİLER_Stresli", new[] { "Suç", "Gerilim", "Gizem", "Psikolojik" } },
                { "DİZİLER_Üzgün", new[] { "Drama", "Mini Dizi", "Kara Komedi" } },
                { "DİZİLER_Yorgun", new[] { "Animasyon", "Belgesel", "Hafif Drama" } },
                { "DİZİLER_Öfkeli", new[] { "Aksiyon", "Suç", "Gerilim" } },
                { "DİZİLER_Yalnız", new[] { "Bilim Kurgu", "Drama", "Gizem" } },
                { "DİZİLER_Sıkılmış", new[] { "Antoloji", "Bilim Kurgu", "Fantastik", "Korku" } },

                // OYUNLAR
                { "OYUNLAR_Mutlu", new[] { "Simülasyon", "Platform", "Casual", "Strateji" } },
                { "OYUNLAR_Heyecanlı", new[] { "Aksiyon", "FPS", "RPG", "Yarış" } },
                { "OYUNLAR_Stresli", new[] { "Hayatta Kalma", "Korku", "Taktik", "Souls-like" } },
                { "OYUNLAR_Üzgün", new[] { "Hikaye Odaklı", "Indie", "Macera" } },
                { "OYUNLAR_Yorgun", new[] { "Rahatlatıcı", "Simülasyon", "Puzzle", "Casual" } },
                { "OYUNLAR_Öfkeli", new[] { "Aksiyon", "FPS", "Dövüş", "Hack and Slash" } },
                { "OYUNLAR_Yalnız", new[] { "Hikaye Odaklı", "Keşif", "RPG", "Indie" } },
                { "OYUNLAR_Sıkılmış", new[] { "Roguelike", "Açık Dünya", "Çok Oyunculu", "Strateji" } },

                // MÜZİK
                { "MÜZİK_Mutlu", new[] { "Pop", "Indie Pop", "Funk", "Dance" } },
                { "MÜZİK_Heyecanlı", new[] { "Elektronik", "Hip-Hop", "Rock", "Pop" } },
                { "MÜZİK_Stresli", new[] { "Lo-Fi", "Ambient", "Klasik", "Acoustic" } },
                { "MÜZİK_Üzgün", new[] { "Ballad", "Indie", "R&B", "Soft Rock" } },
                { "MÜZİK_Yorgun", new[] { "Lo-Fi", "Chill", "Jazz", "Ambient" } },
                { "MÜZİK_Öfkeli", new[] { "Metal", "Hard Rock", "Rap", "Punk" } },
                { "MÜZİK_Yalnız", new[] { "Indie Folk", "Alternatif", "Piano", "R&B" } },
                { "MÜZİK_Sıkılmış", new[] { "Synthwave", "Elektronik", "Alternatif Rock", "Disco" } }
            };

        public static MoodAnalysisResult AnalyzeMood(string userMoodText, string category)
        {
            if (string.IsNullOrWhiteSpace(userMoodText))
            {
                return GetDefaultMoodResult(category);
            }

            var scores = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
            foreach (var m in CanonicalMoods)
                scores[m] = 0;

            string normalized = userMoodText.ToLower(new System.Globalization.CultureInfo("tr-TR"));
            string[] tokens = normalized.Split(
                new[] { ' ', ',', '.', '!', '?', '/', '\\', '-', '_', ';', ':', '\n', '\r', '\t' },
                StringSplitOptions.RemoveEmptyEntries);

            foreach (var token in tokens)
            {
                Dictionary<string, double> direct;
                if (KeywordWeights.TryGetValue(token, out direct))
                {
                    AddScores(scores, direct, 1.0);
                    continue;
                }

                foreach (var kvp in KeywordWeights)
                {
                    if (token.Length >= 3 && kvp.Key.Length >= 3 &&
                        (token.Contains(kvp.Key) || kvp.Key.Contains(token)))
                    {
                        AddScores(scores, kvp.Value, 0.65);
                    }
                }
            }

            var primaryMoods = scores
                .Where(kv => kv.Value > 0)
                .OrderByDescending(kv => kv.Value)
                .Take(3)
                .Select(kv => kv.Key)
                .ToList();

            if (primaryMoods.Count == 0)
                primaryMoods.Add("Mutlu");

            string energyLevel = DetermineEnergyLevel(primaryMoods);
            var genres = MapMoodsToGenres(primaryMoods, category);

            return new MoodAnalysisResult
            {
                Mood = primaryMoods,
                EnergyLevel = energyLevel,
                PreferredGenres = genres
            };
        }

        private static void AddScores(
            Dictionary<string, double> total,
            Dictionary<string, double> add,
            double multiplier)
        {
            foreach (var kv in add)
            {
                if (!total.ContainsKey(kv.Key)) total[kv.Key] = 0;
                total[kv.Key] += kv.Value * multiplier;
            }
        }

        private static string DetermineEnergyLevel(List<string> moods)
        {
            if (moods.Contains("Heyecanlı") || moods.Contains("Öfkeli"))
                return "high";
            if (moods.Contains("Yorgun") || moods.Contains("Üzgün") || moods.Contains("Yalnız"))
                return "low";
            return "medium";
        }

        private static List<string> MapMoodsToGenres(List<string> primaryMoods, string category)
        {
            var genres = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var mood in primaryMoods)
            {
                string key = $"{category}_{mood}";
                string[] mapped;
                if (GenreMappings.TryGetValue(key, out mapped))
                {
                    foreach (var g in mapped)
                        genres.Add(g);
                }
            }

            if (genres.Count == 0)
            {
                string[] fallback;
                if (GenreMappings.TryGetValue($"{category}_Mutlu", out fallback))
                {
                    foreach (var g in fallback)
                        genres.Add(g);
                }
            }

            return genres.ToList();
        }

        private static MoodAnalysisResult GetDefaultMoodResult(string category)
        {
            return new MoodAnalysisResult
            {
                Mood = new List<string> { "Mutlu" },
                EnergyLevel = "medium",
                PreferredGenres = MapMoodsToGenres(new List<string> { "Mutlu" }, category)
            };
        }
    }
}
