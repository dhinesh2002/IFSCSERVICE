using IFSCServices.DTOs;
using IFSCServices.HttpClients;
using IFSCServices.Interfaces;
using System.Text.Json;

namespace IFSCServices.Services
{
    public class IFSCService : IIFSCService
    {
        private readonly IFSCClient _client;

        public IFSCService(IFSCClient client)
        {
            _client = client;
        }

        public async Task<IFSCResponseDto> GetIfscDetailsAsync(string ifsc)
        {
            var result = await _client.GetIFSCDataAsync(ifsc);

            return JsonSerializer.Deserialize<IFSCResponseDto>(result);
        }
    }
}
