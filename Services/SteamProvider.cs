using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace VibeMap.Services
{
    /// <summary>
    /// Live Steam Store search provider (no API key required).
    /// </summary>
    public class SteamProvider : IPlatformProvider
    {
        private static readonly HttpClient Http = CreateClient();

        private static HttpClient CreateClient()
        {
            var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("VibeMap/1.0");
            return client;
        }

        public string PlatformName => "Steam";

        public async Task<Recommendation> SearchAsync(string query, string moodTag, string aiReason, bool isAiGenerated)
        {
            if (string.IsNullOrWhiteSpace(query)) return null;

            try
            {
                string url = "https://store.steampowered.com/api/storesearch/?term=" +
                             Uri.EscapeDataString(query) + "&l=turkish&cc=TR";

                string json = await Http.GetStringAsync(url).ConfigureAwait(false);
                var obj = JObject.Parse(json);
                var items = obj["items"] as JArray;
                if (items == null || items.Count == 0) return null;

                var first = items[0];
                string appId = first["id"]?.ToString();
                string name = first["name"]?.ToString();
                string tinyImage = first["tiny_image"]?.ToString();

                if (string.IsNullOrWhiteSpace(appId) || string.IsNullOrWhiteSpace(name))
                    return null;

                string headerImage = $"https://cdn.akamai.steamstatic.com/steam/apps/{appId}/header.jpg";
                string priceText = FormatSteamPrice(first["price"]);

                string desc = !string.IsNullOrWhiteSpace(aiReason)
                    ? aiReason
                    : $"Steam üzerinden canlı olarak bulundu.";
                if (!string.IsNullOrEmpty(priceText))
                    desc += " (" + priceText + ")";

                return new Recommendation
                {
                    Category = "OYUNLAR",
                    Mood = moodTag ?? "Mutlu",
                    Title = name,
                    Description = desc,
                    ImagePath = !string.IsNullOrWhiteSpace(headerImage) ? headerImage : tinyImage,
                    ActionLink = $"https://store.steampowered.com/app/{appId}/",
                    SourcePlatform = isAiGenerated ? "AI + Steam" : "Steam",
                    AiReason = aiReason,
                    IsAiGenerated = isAiGenerated
                };
            }
            catch
            {
                return null;
            }
        }

        private static string FormatSteamPrice(JToken priceToken)
        {
            if (priceToken == null || priceToken.Type == JTokenType.Null)
                return "Ücretsiz veya fiyat bilgisi yok";

            var finalToken = priceToken["final"];
            var currency = priceToken["currency"]?.ToString() ?? "USD";
            int cents;
            if (finalToken != null && int.TryParse(finalToken.ToString(), out cents))
            {
                if (cents == 0) return "Ücretsiz";
                return (cents / 100.0).ToString("0.00") + " " + currency;
            }
            return string.Empty;
        }
    }
}
