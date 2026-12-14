
using System.Net.Http;
namespace Api.Models
{
    public class HttpHelper
    {
        public static string GetHttpResponse(string url)
        {
            using (var client = new HttpClient())
            {
                var response = client.GetAsync(url).Result;
                if (response.IsSuccessStatusCode)
                {
                    return response.Content.ReadAsStringAsync().Result;
                }
                else
                {
                    throw new Exception($"HTTP request failed with status code: {response.StatusCode}");
                }
            }
        }
    }
}
