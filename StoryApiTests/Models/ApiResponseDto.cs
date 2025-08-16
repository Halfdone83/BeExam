using System.Text.Json.Serialization;

namespace StoryTestsApi.Models
{
    internal class ApiResponseDto
    {
        [JsonPropertyName("msg")]

        public string? Message { get; set; }

        [JsonPropertyName("storyId")]

        public string? storyId { get; set; }


    }
}
