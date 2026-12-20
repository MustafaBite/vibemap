using System.Threading.Tasks;

namespace VibeMap.Services
{
    public interface IPlatformProvider
    {
        string PlatformName { get; }
        Task<Recommendation> SearchAsync(string query, string moodTag, string aiReason, bool isAiGenerated);
    }
}
