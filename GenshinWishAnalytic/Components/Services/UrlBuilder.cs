using System.Text.RegularExpressions;

namespace GenshinWishAnalytic.Components.Services
{
    public class UrlBuilder
    {
        private string Expand(string p) => Environment.ExpandEnvironmentVariables(p);

        private string GetGenshinLogPath()
        {
            string global = Expand("%userprofile%/AppData/LocalLow/miHoYo/Genshin Impact/output_log.txt");

            if (File.Exists(global) is true)
                return global;

            return string.Empty;
        }
     
        public bool GetGenshinWishUrl(out string url)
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
    }
}