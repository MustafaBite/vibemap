using System;
using System.Configuration;
using System.Data.SQLite;

namespace VibeMap.Utils
{
    /// <summary>
    /// Reads API keys and provider settings with priority:
    /// 1. User-saved AppSettings table in UserStore.db
    /// 2. App.config appSettings
    /// 3. Environment variables
    /// </summary>
    public static class ConfigManager
    {
        public static string GeminiApiKey
        {
            get { return GetSetting("GeminiApiKey", "GEMINI_API_KEY"); }
            set { SaveSetting("GeminiApiKey", value); }
        }

        public static string GeminiModel
        {
            get
            {
                string model = GetSetting("GeminiModel", "GEMINI_MODEL");
                return string.IsNullOrWhiteSpace(model) ? "gemini-2.5-flash" : model;
            }
            set { SaveSetting("GeminiModel", value); }
        }

        public static string OpenAiApiKey
        {
            get { return GetSetting("OpenAiApiKey", "OPENAI_API_KEY"); }
            set { SaveSetting("OpenAiApiKey", value); }
        }

        public static string OpenAiModel
        {
            get
            {
                string model = GetSetting("OpenAiModel", "OPENAI_MODEL");
                return string.IsNullOrWhiteSpace(model) ? "gpt-4o-mini" : model;
            }
            set { SaveSetting("OpenAiModel", value); }
        }

        public static string SpotifyClientId
        {
            get { return GetSetting("SpotifyClientId", "SPOTIFY_CLIENT_ID"); }
            set { SaveSetting("SpotifyClientId", value); }
        }

        public static string SpotifyClientSecret
        {
            get { return GetSetting("SpotifyClientSecret", "SPOTIFY_CLIENT_SECRET"); }
            set { SaveSetting("SpotifyClientSecret", value); }
        }

        public static string TmdbApiKey
        {
            get { return GetSetting("TmdbApiKey", "TMDB_API_KEY"); }
            set { SaveSetting("TmdbApiKey", value); }
        }

        public static bool HasAiKey =>
            !string.IsNullOrWhiteSpace(GeminiApiKey) || !string.IsNullOrWhiteSpace(OpenAiApiKey);

        public static bool HasSpotifyKeys =>
            !string.IsNullOrWhiteSpace(SpotifyClientId) && !string.IsNullOrWhiteSpace(SpotifyClientSecret);

        public static bool HasTmdbKey => !string.IsNullOrWhiteSpace(TmdbApiKey);

        public static string GetSetting(string key, string envVarName = null)
        {
            try
            {
                using (var con = DbConnection.GetUserConnection())
                {
                    con.Open();
                    using (var cmd = new SQLiteCommand("SELECT SettingValue FROM AppSettings WHERE SettingKey = @k", con))
                    {
                        cmd.Parameters.AddWithValue("@k", key);
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            string dbVal = result.ToString().Trim();
                            if (!string.IsNullOrEmpty(dbVal))
                                return dbVal;
                        }
                    }
                }
            }
            catch
            {
                // Table may not exist yet during early initialization
            }

            string cfgVal = ConfigurationManager.AppSettings[key];
            if (!string.IsNullOrWhiteSpace(cfgVal))
                return cfgVal.Trim();

            if (!string.IsNullOrWhiteSpace(envVarName))
            {
                string envVal = Environment.GetEnvironmentVariable(envVarName);
                if (!string.IsNullOrWhiteSpace(envVal))
                    return envVal.Trim();
            }

            return string.Empty;
        }

        public static void SaveSetting(string key, string value)
        {
            using (var con = DbConnection.GetUserConnection())
            {
                con.Open();
                using (var cmd = new SQLiteCommand(
                    @"INSERT INTO AppSettings (SettingKey, SettingValue) VALUES (@k, @v)
                      ON CONFLICT(SettingKey) DO UPDATE SET SettingValue = excluded.SettingValue;", con))
                {
                    cmd.Parameters.AddWithValue("@k", key);
                    cmd.Parameters.AddWithValue("@v", (value ?? string.Empty).Trim());
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
