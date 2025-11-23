using Newtonsoft.Json;

namespace MiniERP.Models
{
    public class UserConfig
    {
        public string? UserName { get; set; }
        public string? UserEmail { get; set; }
        public string? UserPhone { get; set; }
        public string? UserCode { get; set; }

        public static void SaveConfig(UserConfig config, string filePath)
        {
            var json = JsonConvert.SerializeObject(config, Newtonsoft.Json.Formatting.Indented);
            File.WriteAllText(filePath, json);
        }

        public static UserConfig LoadConfig(string filePath)
        {
            if (!File.Exists(filePath))
                return new UserConfig();

            var json = File.ReadAllText(filePath);
            var config = JsonConvert.DeserializeObject<UserConfig>(json);
            return config ?? new UserConfig();
        }
    }
}
