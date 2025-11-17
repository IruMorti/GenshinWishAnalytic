using System.Text.RegularExpressions;

namespace GenshinWishAnalytic.Components.Services
{
    public class UrlBuilder
    {
        public string Expand(string p) => Environment.ExpandEnvironmentVariables(p);

        public string GetGenshinLogPath()
        {
            string global = Expand("%userprofile%/AppData/LocalLow/miHoYo/Genshin Impact/output_log.txt");

            if (File.Exists(global) is true)
                return global;

            return string.Empty;
        }

        //public static async Task<string?> ValidateWishUrl(string url)
        //{
        //    url = $"{url}&page=1&size=5&gacha_type=301";

        //    if (url.Contains("hk4e_global"))
        //        url = Regex.Replace(url, @"https:\/\/gs\.hoyoverse\.com.+?html\?", "https://public-operation-hk4e-sg.hoyoverse.com/gacha_info/api/getGachaLog?");
        //    else
        //        url = Regex.Replace(url, @"https:\/\/webstatic.+?html\?", "https://public-operation-hk4e.mihoyo.com/gacha_info/api/getGachaLog?");

        //    try
        //    {
        //        using var http = new HttpClient();
        //        var json = await http.GetStringAsync(url);
        //        if (!json.Contains("\"OK\"")) return null;
        //        return url;
        //    }
        //    catch
        //    {
        //        return null;
        //    }
        //}

        public string? GetGenshinWishUrl()
        {
            string logPath = GetGenshinLogPath();
            if (logPath == null)
            {
                Console.WriteLine("Cannot find Genshin Impact log file.");
                return null;
            }

            string log = string.Empty;
            using (FileStream fs = new FileStream(
                logPath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.ReadWrite))
            using (StreamReader sr = new StreamReader(fs))
            {
                log = sr.ReadToEnd();              
            }

            var match = Regex.Match(log, @".:/.*?(GenshinImpact_Data|YuanShen_Data)");
            if (match.Success is false)
            {
                Console.WriteLine("Cannot find game path in log.");
                return null;
            }

            string gameDataPath = match.Value.Replace("\\", "/");
            string cacheFolder = Path.Combine(gameDataPath, "webCaches");
            if (!Directory.Exists(cacheFolder))
            {
                Console.WriteLine("Cache folder not found.");
                return null;
            }

            var newest = new DirectoryInfo(cacheFolder)
                .GetDirectories()
                .OrderByDescending(d => d.LastWriteTime)
                .FirstOrDefault();

            if (newest == null) return null;

            string cacheData = Path.Combine(newest.FullName, "Cache/Cache_Data/data_2");
            if (File.Exists(cacheData) is false) return null;

            if (File.GetLastWriteTime(cacheData) < DateTime.Now.AddDays(-2)) return null;

            string tmp = Path.GetTempFileName();
            File.Copy(cacheData, tmp, true);
            string content = File.ReadAllText(tmp);
            File.Delete(tmp);

            var split = content.Split("1/0/").LastOrDefault();
            if (split == null) return null;

            var urlMatch = Regex.Match(split, @"https.+?game_biz=hk4e_(global)");
            if (!urlMatch.Success) return null;

            //Console.WriteLine("Validating wish URL...");

            //var finalUrl = await ValidateWishUrl(urlMatch.Value);
            //if (finalUrl == null)
            //{
            //    Console.WriteLine("URL invalid or expired.");
            //    return null;
            //}
            return $"{urlMatch.Value}&page=1&size=20";
        }
    }
}