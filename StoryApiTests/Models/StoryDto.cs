using System.Text.Json.Serialization;

namespace StoryTestsApi.Models
{
    internal class StoryDto
    {
        [JsonPropertyName("title")]

        public string Title { get; set; }

        [JsonPropertyName("description")]

        public string Description { get; set; }

        [JsonPropertyName("url")]

        public string Url { get; set; }
    }
}
