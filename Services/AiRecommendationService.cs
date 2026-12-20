using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using VibeMap.Utils;

namespace VibeMap.Services
{
    public class AiSuggestion
    {
        public string Title { get; set; }
        public string SearchQuery { get; set; }
        public string Creator { get; set; }
        public string MoodTag { get; set; }
        public string Reason { get; set; }
        public string ProviderName { get; set; }
    }

    /// <summary>
    /// Calls Google Gemini or OpenAI (depending on which API key is configured)
    /// to pick a real movie, series, game, or song matching the user's mood.
    /// Returns null cleanly when no API key is set or when the request fails.
    /// </summary>
    public static class AiRecommendationService
    {
        private static readonly HttpClient Http = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(18)
        };

        public static async Task<AiSuggestion> GetSuggestionAsync(
            string category,
            string moodText,
            IEnumerable<string> excludedTitles)
        {
            if (!ConfigManager.HasAiKey)
                return null;

            string prompt = BuildPrompt(category, moodText, excludedTitles);

            try
            {
                if (!string.IsNullOrWhiteSpace(ConfigManager.GeminiApiKey))
                {
                    var geminiResult = await CallGeminiAsync(prompt).ConfigureAwait(false);
                    if (geminiResult != null) return geminiResult;
                }

                if (!string.IsNullOrWhiteSpace(ConfigManager.OpenAiApiKey))
                {
                    var openAiResult = await CallOpenAiAsync(prompt).ConfigureAwait(false);
                    if (openAiResult != null) return openAiResult;
                }
            }
            catch
            {
                // Fall back to local recommendation engine
            }

            return null;
        }

        private static string BuildPrompt(string category, string moodText, IEnumerable<string> excludedTitles)
        {
            string platformRule;
            switch ((category ?? "").ToUpperInvariant())
            {
                case "OYUNLAR":
                    platformRule = "Steam'de satılan veya ücretsiz erişilebilen GERÇEK bir bilgisayar oyunu öner. 'title' orijinal oyun adı, 'searchQuery' Steam aramasında kesin bulacak kısa ad olsun.";
                    break;
                case "MÜZİK":
                case "MUZIK":
                    platformRule = "Spotify'da bulunan GERÇEK bir şarkı öner. 'title' şarkı adı, 'creator' sanatçı adı, 'searchQuery' 'şarkı adı sanatçı adı' formatında olsun.";
                    break;
                case "DİZİLER":
                case "DIZILER":
                    platformRule = "Netflix'te izlenebilen GERÇEK bir dizi öner. 'title' dizinin yaygın adı, 'searchQuery' Netflix araması için kısa orijinal ad olsun.";
                    break;
                default:
                    platformRule = "Netflix'te izlenebilen GERÇEK bir film öner. 'title' filmin yaygın adı, 'searchQuery' Netflix araması için kısa orijinal ad olsun.";
                    break;
            }

            string excluded = string.Empty;
            if (excludedTitles != null)
            {
                var list = new List<string>();
                foreach (var t in excludedTitles)
                {
                    if (!string.IsNullOrWhiteSpace(t))
                    {
                        list.Add(t);
                        if (list.Count >= 25) break;
                    }
                }
                if (list.Count > 0)
                    excluded = "Şu içerikleri ASLA önerme (daha önce görüldü): " + string.Join(", ", list) + ".\n";
            }

            return
                "Sen VibeMap uygulamasının akıllı öneri asistanısın.\n" +
                "Kategori: " + category + "\n" +
                "Kullanıcının ruh hali / notu: " + moodText + "\n" +
                platformRule + "\n" +
                excluded +
                "Spoiler verme. Sadece aşağıdaki JSON nesnesini döndür, başka açıklama veya markdown ekleme:\n" +
                "{\"title\":\"...\",\"creator\":\"...\",\"searchQuery\":\"...\",\"moodTag\":\"Mutlu|Üzgün|Yorgun|Stresli|Yalnız|Sıkılmış|Heyecanlı|Öfkeli\",\"reason\":\"Kullanıcının ruh haline neden uyduğunu anlatan 1-2 cümlelik Türkçe spoilersız açıklama\"}";
        }

        private static async Task<AiSuggestion> CallGeminiAsync(string prompt)
        {
            string apiKey = ConfigManager.GeminiApiKey;
            string model = ConfigManager.GeminiModel;
            string url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={Uri.EscapeDataString(apiKey)}";

            var body = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[] { new { text = prompt } }
                    }
                },
                generationConfig = new
                {
                    temperature = 0.85,
                    responseMimeType = "application/json"
                }
            };

            string jsonBody = JsonConvert.SerializeObject(body);
            using (var content = new StringContent(jsonBody, Encoding.UTF8, "application/json"))
            using (var response = await Http.PostAsync(url, content).ConfigureAwait(false))
            {
                if (!response.IsSuccessStatusCode) return null;

                string respText = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                var obj = JObject.Parse(respText);
                string text = obj.SelectToken("candidates[0].content.parts[0].text")?.ToString();
                return ParseSuggestionJson(text, "Gemini AI");
            }
        }

        private static async Task<AiSuggestion> CallOpenAiAsync(string prompt)
        {
            string apiKey = ConfigManager.OpenAiApiKey;
            string model = ConfigManager.OpenAiModel;

            var body = new
            {
                model = model,
                temperature = 0.85,
                response_format = new { type = "json_object" },
                messages = new[]
                {
                    new { role = "system", content = "Sadece geçerli JSON döndüren, spoilersız içerik öneri asistanısın." },
                    new { role = "user", content = prompt }
                }
            };

            using (var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions"))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                request.Content = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");

                using (var response = await Http.SendAsync(request).ConfigureAwait(false))
                {
                    if (!response.IsSuccessStatusCode) return null;

                    string respText = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    var obj = JObject.Parse(respText);
                    string text = obj.SelectToken("choices[0].message.content")?.ToString();
                    return ParseSuggestionJson(text, "OpenAI");
                }
            }
        }

        private static AiSuggestion ParseSuggestionJson(string rawText, string providerName)
        {
            if (string.IsNullOrWhiteSpace(rawText)) return null;

            string cleaned = rawText.Trim();
            if (cleaned.StartsWith("```"))
            {
                int firstBrace = cleaned.IndexOf('{');
                int lastBrace = cleaned.LastIndexOf('}');
                if (firstBrace >= 0 && lastBrace > firstBrace)
                    cleaned = cleaned.Substring(firstBrace, lastBrace - firstBrace + 1);
            }

            var obj = JObject.Parse(cleaned);
            string title = obj["title"]?.ToString()?.Trim();
            if (string.IsNullOrWhiteSpace(title)) return null;

            string creator = obj["creator"]?.ToString()?.Trim() ?? string.Empty;
            string query = obj["searchQuery"]?.ToString()?.Trim();
            if (string.IsNullOrWhiteSpace(query)) query = title;

            return new AiSuggestion
            {
                Title = title,
                Creator = creator,
                SearchQuery = query,
                MoodTag = obj["moodTag"]?.ToString()?.Trim() ?? "Mutlu",
                Reason = obj["reason"]?.ToString()?.Trim() ?? string.Empty,
                ProviderName = providerName
            };
        }
    }
}
