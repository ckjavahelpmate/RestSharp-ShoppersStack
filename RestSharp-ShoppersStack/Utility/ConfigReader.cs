using System.Text.Json;

namespace RestSharp_ShoppersStack.Utility
{
    public static class ConfigReader
    {
        public static string GetBaseUrl()
        {
            string json = File.ReadAllText("Config/appsettings.json");

            JsonDocument document = JsonDocument.Parse(json);

            return document
                .RootElement
                .GetProperty("BaseUrl")
                .GetString()!;
        }
    }
}
