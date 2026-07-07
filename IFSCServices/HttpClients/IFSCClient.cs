namespace IFSCServices.HttpClients
{
    public class IFSCClient
    {
        private readonly HttpClient _httpClient;
        public IFSCClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> GetIFSCDataAsync(string ifsc)
        {
            var response = await _httpClient.GetAsync($"{ifsc}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
            
        }
    }
}
