
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Api.Models
{
    public class ApiUnimodelresponse
    {
        [JsonPropertyName("status")]
        public string Status { get; set; }
        [JsonPropertyName("data")]
        public List<UniModel> Data { get; set; }
        public ApiUnimodelresponse(string status, List<UniModel> data)
        {
            Status = status;
            Data = data;
        }
    }
    public class UniModel
    {
        [JsonPropertyName("domains")]
        public string[] Domains { get; set; }

        [JsonPropertyName("state-province")]
        public object Stateprovince { get; set; }

        [JsonPropertyName("country")]
        public string Country { get; set; }

        [JsonPropertyName("alpha_two_code")]
        public string Alpha_two_code { get; set; }

        [JsonPropertyName("web_pages")]
        public string[] Web_pages { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        public UniModel(string[] domains, object stateprovince, string country, string alpha_two_code, string[] web_pages, string name)
        {
            Domains = domains;
            Stateprovince = stateprovince;
            Country = country;
            Alpha_two_code = alpha_two_code;
            Web_pages = web_pages;
            Name = name;
        }
    }
    
}
