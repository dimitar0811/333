using System.Text.Json.Serialization;

namespace MovieApiTests.Models
{
    public class APIResponseDTO
    {
        [JsonPropertyName("msg")]
        public string Msg { get; set; }

        [JsonPropertyName("movie")]
        public MovieDTO Movie { get; set; }
    }
}