
using Api.Models;
using System.Net.Http.Json;
namespace Api.Services
{
    public class HttpUniService
    {
        private readonly HttpClient _httpClient;

        public HttpUniService(HttpClient httpClient) => _httpClient = httpClient;

        public async Task<ApiUnimodelresponse> GetUniversitiesAsync(string country)
        {
            HttpHelper.GetHttpResponse($"http://universities.hipolabs.com/search?country={country}");
            var url = $"http://universities.hipolabs.com/search?country={country}";
            var response = await _httpClient.GetFromJsonAsync<ApiUnimodelresponse>(url);
            return response;
        }

    }
}
