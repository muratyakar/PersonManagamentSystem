using LeaveWebUI.Models;
using System.Text.Json;

namespace LeaveWebUI.Services
{
    public class LeaveApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public LeaveApiService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;
        }

        
        public async Task<List<LeaveResponse>> GetLeavesByPersonelIdAsync(int personelId)
        {
            var endpointTemplate = _config["ApiSettings:LeavesByPersonelEndpoint"]; 
            var gatewayUrl = _config["ApiSettings:GatewayUrl"]; 

            if (string.IsNullOrWhiteSpace(endpointTemplate) || string.IsNullOrWhiteSpace(gatewayUrl))
                throw new Exception("API ayarları eksik: GatewayUrl veya LeavesByPersonelEndpoint tanımlanmamış.");

            var url = $"{gatewayUrl.TrimEnd('/')}/{endpointTemplate.Replace("{personelId}", personelId.ToString())}";
            Console.WriteLine($"WebUI: Calling API URL: {url}");

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"WebUI: API Error: {response.StatusCode}");
                return new List<LeaveResponse>();
            }

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<LeaveResponse>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<LeaveResponse>();
        }

    
        public async Task<LeaveResponse?> GetLeaveById(int id)
        {
            var endpointTemplate = _config["ApiSettings:LeaveByIdEndpoint"]; 
            var gatewayUrl = _config["ApiSettings:GatewayUrl"];

            if (string.IsNullOrWhiteSpace(endpointTemplate) || string.IsNullOrWhiteSpace(gatewayUrl))
                throw new Exception("API ayarları eksik: GatewayUrl veya LeaveByIdEndpoint tanımlanmamış.");

            var url = $"{gatewayUrl.TrimEnd('/')}/{endpointTemplate.Replace("{id}", id.ToString())}";
            Console.WriteLine($"WebUI: Calling API URL: {url}");

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"WebUI: API Error: {response.StatusCode}");
                return null;
            }

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<LeaveResponse>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }

      
        public async Task<List<LeaveResponse>> GetAllLeavesAsync()
        {
            var endpoint = _config["ApiSettings:LeaveGetAllEndpoint"]; 
            var gatewayUrl = _config["ApiSettings:GatewayUrl"];

            if (string.IsNullOrWhiteSpace(endpoint) || string.IsNullOrWhiteSpace(gatewayUrl))
                throw new Exception("API ayarları eksik: GatewayUrl veya LeaveGetAllEndpoint tanımlanmamış.");

            var url = $"{gatewayUrl.TrimEnd('/')}/{endpoint.TrimStart('/')}";
            Console.WriteLine($"WebUI: Calling API URL: {url}");

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"WebUI: API Error: {response.StatusCode}");
                return new List<LeaveResponse>();
            }

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<LeaveResponse>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<LeaveResponse>();
        }

       
        public async Task<PagedLeaveResponse> GetPagedLeavesAsync(int page, int pageSize)
        {
            var endpoint = _config["ApiSettings:LeavePagedEndpoint"]; 
            var gatewayUrl = _config["ApiSettings:GatewayUrl"];

            if (string.IsNullOrWhiteSpace(endpoint) || string.IsNullOrWhiteSpace(gatewayUrl))
                throw new Exception("API ayarları eksik: GatewayUrl veya LeavePagedEndpoint tanımlanmamış.");

            var url = $"{gatewayUrl.TrimEnd('/')}/{endpoint.TrimStart('/')}?page={page}&pageSize={pageSize}";
            Console.WriteLine($"WebUI: Calling API URL: {url}");

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"WebUI: API Error: {response.StatusCode}");
                return new PagedLeaveResponse { Data = new List<LeaveResponse>(), TotalCount = 0 };
            }

            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"WebUI: API Response: {content}");

            return JsonSerializer.Deserialize<PagedLeaveResponse>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new PagedLeaveResponse { Data = new List<LeaveResponse>(), TotalCount = 0 };
        }
    }
}
