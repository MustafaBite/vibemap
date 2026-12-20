using System;
using System.Collections.Concurrent;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

namespace VibeMap.Utils
{
    /// <summary>
    /// Non-blocking, cached image loader supporting both remote HTTP URLs
    /// and portable local asset paths relative to the application base directory.
    /// </summary>
    public static class ImageLoader
    {
        private static readonly HttpClient Http = CreateHttpClient();
        private static readonly ConcurrentDictionary<string, byte[]> ByteCache =
            new ConcurrentDictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);

        private static HttpClient CreateHttpClient()
        {
            var client = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(10)
            };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("VibeMap/1.0 (.NET Framework)");
            return client;
        }

        public static string ResolveLocalPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return null;
            if (Path.IsPathRooted(path)) return path;
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path);
        }

        public static Image LoadLocalCopy(string path)
        {
            string resolved = ResolveLocalPath(path);
            if (string.IsNullOrEmpty(resolved) || !File.Exists(resolved))
                return null;

            byte[] bytes = File.ReadAllBytes(resolved);
            using (var ms = new MemoryStream(bytes))
            using (var img = Image.FromStream(ms))
            {
                return new Bitmap(img);
            }
        }

        public static async Task<Image> LoadImageAsync(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return null;

            try
            {
                byte[] data;
                if (ByteCache.TryGetValue(path, out data))
                {
                    return CreateBitmap(data);
                }

                if (path.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                    path.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                {
                    data = await Http.GetByteArrayAsync(path).ConfigureAwait(false);
                    if (data != null && data.Length > 0)
                    {
                        ByteCache[path] = data;
                        return CreateBitmap(data);
                    }
                    return null;
                }

                string resolved = ResolveLocalPath(path);
                if (!string.IsNullOrEmpty(resolved) && File.Exists(resolved))
                {
                    data = await Task.Run(() => File.ReadAllBytes(resolved)).ConfigureAwait(false);
                    if (data != null && data.Length > 0)
                    {
                        ByteCache[path] = data;
                        return CreateBitmap(data);
                    }
                }
            }
            catch
            {
                // Ignore broken images and let caller display placeholder/fallback
            }

            return null;
        }

        private static Image CreateBitmap(byte[] data)
        {
            using (var ms = new MemoryStream(data))
            using (var img = Image.FromStream(ms))
            {
                return new Bitmap(img);
            }
        }
    }
}
