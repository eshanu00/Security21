using System.Text.Json.Serialization;

namespace DataLibrary
{
    [Serializable]
    public class Report
    {
        [JsonPropertyName("fileName")]
        public string FileName { get; set; }

        [JsonPropertyName("files")]
        public List<string> Files { get; set; }

        [JsonPropertyName("times")]
        public List<string> Times { get; set; }
    }
}
