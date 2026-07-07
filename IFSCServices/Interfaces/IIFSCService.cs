using IFSCServices.DTOs;

namespace IFSCServices.Interfaces
{
    public interface IIFSCService
    {
        Task<IFSCResponseDto> GetIfscDetailsAsync(string ifsc);
    }
}
