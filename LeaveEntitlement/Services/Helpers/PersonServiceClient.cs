namespace LeaveEntitlementService.Services.Helpers
{
    public class PersonServiceClient : IPersonServiceClient
    {
        private readonly HttpClient _httpClient;

        public PersonServiceClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> PersonExistsAsync(int personId)
        {
            var response = await _httpClient.GetAsync($"/api/Person/{personId}/exists");
            return response.IsSuccessStatusCode;
        }
    }
}
