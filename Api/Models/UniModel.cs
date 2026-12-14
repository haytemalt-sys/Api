using System.Text.Json.Serialization;

namespace Api.Models
{
    // The Hipo API returns a plain JSON array of these, so no wrapper class is needed.
    public class UniModel
    {
        [JsonPropertyName("name")] public string Name { get; set; } = string.Empty;
        [JsonPropertyName("country")] public string Country { get; set; } = string.Empty;
        [JsonPropertyName("alpha_two_code")] public string AlphaTwoCode { get; set; } = string.Empty;
        [JsonPropertyName("state-province")] public string? StateProvince { get; set; }   // often null
        [JsonPropertyName("domains")] public string[] Domains { get; set; } = [];
        [JsonPropertyName("web_pages")] public string[] WebPages { get; set; } = [];

        // helpers for the view (not part of the JSON)
        [JsonIgnore] public string FirstWebPage => WebPages.FirstOrDefault() ?? string.Empty;
        [JsonIgnore]
        public string Subtitle =>
            string.IsNullOrWhiteSpace(StateProvince) ? Country : $"{StateProvince}, {Country}";
    }
}
