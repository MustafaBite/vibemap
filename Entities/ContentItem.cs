namespace VibeMap.Entities
{
    /// <summary>
    /// Base domain entity for all recommendable media items (OOP inheritance & polymorphism).
    /// </summary>
    public abstract class ContentItem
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

        public abstract string GetPlatformDisplayName();
        public abstract string GetActionButtonText();

        public static ContentItem Create(
            string category,
            string mood,
            string title,
            string description,
            string imagePath,
            string actionLink,
            string sourcePlatform = null,
            string aiReason = null,
            bool isAiGenerated = false)
        {
            ContentItem item;
            switch ((category ?? "").ToUpperInvariant())
            {
                case "OYUNLAR":
                    item = new GameItem();
                    break;
                case "MÜZİK":
                case "MUZIK":
                    item = new MusicItem();
                    break;
                case "DİZİLER":
                case "DIZILER":
                    item = new SeriesItem();
                    break;
                default:
                    item = new MovieItem();
                    break;
            }

            item.Category = category;
            item.Mood = mood;
            item.Title = title;
            item.Description = description;
            item.ImagePath = imagePath;
            item.ActionLink = actionLink;
            item.SourcePlatform = string.IsNullOrWhiteSpace(sourcePlatform)
                ? item.GetPlatformDisplayName()
                : sourcePlatform;
            item.AiReason = aiReason;
            item.IsAiGenerated = isAiGenerated;
            return item;
        }
    }

    public class MovieItem : ContentItem
    {
        public MovieItem()
        {
            Category = "FİLMLER";
        }

        public override string GetPlatformDisplayName() => "Netflix";
        public override string GetActionButtonText() => "Netflix'te İzle";
    }

    public class SeriesItem : ContentItem
    {
        public SeriesItem()
        {
            Category = "DİZİLER";
        }

        public override string GetPlatformDisplayName() => "Netflix";
        public override string GetActionButtonText() => "Netflix'te İzle";
    }

    public class GameItem : ContentItem
    {
        public GameItem()
        {
            Category = "OYUNLAR";
        }

        public override string GetPlatformDisplayName() => "Steam";
        public override string GetActionButtonText() => "Steam'de Aç";
    }

    public class MusicItem : ContentItem
    {
        public MusicItem()
        {
            Category = "MÜZİK";
        }

        public override string GetPlatformDisplayName() => "Spotify";
        public override string GetActionButtonText() => "Spotify'da Dinle";
    }
}
