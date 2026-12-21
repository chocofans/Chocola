using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Xml.Linq;
using Chocola.Model;

namespace Chocola
{
    internal static class TextMap
    {
        private static readonly Launcher_Ini Config = new Launcher_Ini($@"{Resource.docpath}/GSIConfig/Config/LauncherConfig.ini");
        private static readonly Dictionary<string, string> English = Load("EN");
        private static Dictionary<string, string> Entries = English;
        public static string Current { get; private set; }

        private static Dictionary<string, string> Load(string language)
        {
            using var stream = typeof(TextMap).Assembly.GetManifestResourceStream($"Chocola.TextMap_{language}.xml");
            return XDocument.Load(stream).Root.Elements("Text").ToDictionary(item => (string)item.Attribute("Key"), item => item.Value);
        }

        public static string Get(string key)
        {
            return Entries.TryGetValue(key, out string text) ? text : English[key];
        }

        public static void Initialize()
        {
            Apply(Config.IniReadValue("Style", "Language"), false);
        }

        public static void Apply(string language, bool save = true)
        {
            language = language is "EN" or "PL" ? language : "CN";
            if (language == Current) return;

            Entries = language == "EN" ? English : Load(language);
            Current = language;
            foreach (string key in English.Keys)
                Application.Current.Resources["Text." + key] = Get(key);

            if (save) Config.IniWriteValue("Style", "Language", Current);
        }
    }
}
