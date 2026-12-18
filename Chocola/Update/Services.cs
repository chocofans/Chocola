using System;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Xml.Serialization;

namespace Chocola.Update
{
    public static class Services
    {
        public static readonly string LandingPageUrl =
            "https://raw.githubusercontent.com/chocofans/Chocola/beta-main/";
        //or "https://raw.githubusercontent.com/chocofans/Chocola/beta-dev/";

        public static readonly string UpdateUrl = LandingPageUrl + "UpdateInfo.xml";

        public static UpdateInfo CheckForUpdates()
        {
            using (System.Net.WebClient client = new System.Net.WebClient())
            {
                try
                {
                    string updateInfoFile = client.DownloadString(UpdateUrl);
                    XmlSerializer serializer = new XmlSerializer(typeof(UpdateInfo));
                    UpdateInfo updateInfo = (UpdateInfo)serializer.Deserialize(new StringReader(updateInfoFile));

                    if (Version.TryParse(updateInfo.Version, out var latest) &&
                        Version.TryParse(VersionInfo.Core, out var current) && latest > current)
                    {
                        return updateInfo;
                    }
                }
                catch
                {
                    // Ignore exceptions thrown when downloading the update info file
                }
            }

            return UpdateInfo.Empty;
        }

        public static void CleanOldFiles()
        {
            foreach (string file in Directory.GetFiles(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "*.old", SearchOption.TopDirectoryOnly))
            {
                File.Delete(file);
            }
        }

        public static void UpdateFiles(string path)
        {
            string file = path + "\\Updates\\Update";
            using (ZipArchive archive = ZipFile.OpenRead(file))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    if (!entry.Name.Contains("/"))
                        path = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

                    if (File.Exists(path + "\\" + entry.Name))
                        File.Move(path + "\\" + entry.Name, path + "\\" + entry.Name + ".old");

                    entry.ExtractToFile(string.Format(@"{0}\{1}", path, entry.Name));
                }
            }
        }
    }
}
