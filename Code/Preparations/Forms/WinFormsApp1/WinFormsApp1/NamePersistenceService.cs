using Newtonsoft.Json;

namespace WinFormsApp1
{
    internal class UserPreferences
    {
        public string Name { get; set; } = string.Empty;
    }

    internal static class NamePersistenceService
    {
        private static readonly string FilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "AweChat",
            "userpreferences.json");

        public static void Save(string name)
        {
            string? directory = Path.GetDirectoryName(FilePath);
            if (directory != null)
            {
                Directory.CreateDirectory(directory);
            }

            string json = JsonConvert.SerializeObject(new UserPreferences { Name = name });
            File.WriteAllText(FilePath, json);
        }

        public static void Clear()
        {
            if (File.Exists(FilePath))
            {
                File.Delete(FilePath);
            }
        }

        public static string? Load()
        {
            if (!File.Exists(FilePath))
            {
                return null;
            }

            string json = File.ReadAllText(FilePath);
            UserPreferences? preferences = JsonConvert.DeserializeObject<UserPreferences>(json);
            return preferences?.Name;
        }
    }
}
