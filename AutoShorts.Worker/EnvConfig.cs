using System;

namespace AutoShorts.Worker
{
    public static class EnvConfig
    {
        public static string LlmApiKey => GetRequired("LLM_API_KEY");
        public static string LlmModel => GetOptional("LLM_MODEL", "gemini-1.5-pro");
        public static string ElevenLabsApiKey => GetRequired("ELEVENLABS_API_KEY");
        public static string ElevenLabsVoiceId => GetOptional("ELEVENLABS_VOICE_ID", "pNInz6obpgDQGcFmaJgB");
        public static string RedditClientId => GetRequired("REDDIT_CLIENT_ID");
        public static string OutputPath => GetOptional("OUTPUT_PATH", "./exports");

        private static string GetRequired(string key)
        {
            var value = Environment.GetEnvironmentVariable(key);
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidOperationException($"Missing required environment variable: {key}");
            }
            return value;
        }

        private static string GetOptional(string key, string defaultValue)
        {
            var value = Environment.GetEnvironmentVariable(key);
            return string.IsNullOrWhiteSpace(value) ? defaultValue : value;
        }

        public static void LoadEnv(string filePath = ".env")
        {
            if (!System.IO.File.Exists(filePath)) return;
            foreach (var line in System.IO.File.ReadAllLines(filePath))
            {
                var parts = line.Split('=', 2);
                if (parts.Length != 2) continue;
                Environment.SetEnvironmentVariable(parts[0], parts[1]);
            }
        }
    }
}