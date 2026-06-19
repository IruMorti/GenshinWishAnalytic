using GenshinWishAnalytic.Components.Models;
using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace GenshinWishAnalytic.Components.Services
{
    public class UrlBuilder
    {
        private NotificationService _notify;

        public UrlBuilder(NotificationService notify)
            => _notify = notify;

        public async Task<string> FetchApiUrlAsync()
        {
            _notify.ShowWaitingForGame(true);

            using (var tiemr = new PeriodicTimer(TimeSpan.FromSeconds(5)))
            {
                do
                {
                    if (GetGenshinWishUrl(out string url))
                    {
                        if (await ValidateApiUrlAsync(url))
                        {
                            _notify.ShowWaitingForGame(false);
                            return url;
                        }
                    }
                } while (await tiemr.WaitForNextTickAsync());
            }
            return string.Empty;
        }

        private bool GetGenshinWishUrl(out string url)
        {
            url = string.Empty;

            string logPath = GetGenshinLogPath();
            if (logPath == null)
            {
                Console.WriteLine("Cannot find Genshin Impact log file.");
                return false;
            }

            string log = string.Empty;
            using (FileStream fs = new(
                logPath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.ReadWrite))

            using (StreamReader sr = new(fs))
            {
                log = sr.ReadToEnd();
            }

            var match = Regex.Match(log, @".:/.*?(GenshinImpact_Data|YuanShen_Data)");
            if (match.Success is false)
            {
                Console.WriteLine("Cannot find game path in log.");
                return false;
            }

            string gameDataPath = match.Value.Replace("\\", "/");
            string cacheFolder = Path.Combine(gameDataPath, "webCaches");
            if (!Directory.Exists(cacheFolder))
            {
                Console.WriteLine("Cache folder not found.");
                return false;
            }

            var newest = new DirectoryInfo(cacheFolder)
                .GetDirectories()
                .OrderByDescending(d => d.LastWriteTime)
                .FirstOrDefault();

            if (newest == null) return false;

            string cacheData = Path.Combine(newest.FullName, "Cache/Cache_Data/data_2");
            if (File.Exists(cacheData) is false) return false;

            if (File.GetLastWriteTime(cacheData) < DateTime.Now.AddDays(-2)) return false;

            string tmp = Path.GetTempFileName();
            File.Copy(cacheData, tmp, true);
            string content = File.ReadAllText(tmp);
            File.Delete(tmp);

            var split = content.Split("1/0/").LastOrDefault();
            if (split == null) return false;

            var urlMatch = Regex.Match(split, @"https.+?game_biz=hk4e_(global)");
            if (!urlMatch.Success)
                return false;

            url = $"{urlMatch.Value}&page=1&size=20";
            return true;
        }

        private async Task<bool> ValidateApiUrlAsync(string apiUrl)
        {
            using HttpClient client = new();

            var response = await client.GetAsync(apiUrl.Replace("size=20", "size=1"));
            if (response.IsSuccessStatusCode is false)
                return false;

            string content = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                NumberHandling = JsonNumberHandling.AllowReadingFromString
            };

            RootResponse? root = JsonSerializer.Deserialize<RootResponse>(content, options);
            if (root?.Data is null || root.Retcode == -101)
                return false;

            return true;
        }

        private string Expand(string p) => Environment.ExpandEnvironmentVariables(p);

        private string GetGenshinLogPath()
        {
            string global = Expand("%userprofile%/AppData/LocalLow/miHoYo/Genshin Impact/output_log.txt");

            if (File.Exists(global) is true)
                return global;

            return string.Empty;
        }
    }
}