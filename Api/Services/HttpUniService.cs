using System.Net.Http.Json;
using Api.Models;

namespace Api.Services
{
    public class HttpUniService
    {
        private readonly HttpClient _http;

        public HttpUniService(HttpClient http) => _http = http;

        public async Task<List<UniModel>> GetUniversitiesAsync(string country, CancellationToken ct = default)
        {
            // EscapeDataString turns "United States" into "United%20States"
            string url = $"search?country={Uri.EscapeDataString(country)}";
            return await _http.GetFromJsonAsync<List<UniModel>>(url, ct) ?? new();
        }
    }
}
