using IFSCServices.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IFSCServices.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IFSCController : ControllerBase
    {
        private readonly IIFSCService _ifscService;
        
        public IFSCController(IIFSCService iFSCService)
        {
            _ifscService = iFSCService;
        }

        [HttpGet("{ifsc}")]
        public async Task<IActionResult> Get(string ifsc)
        {
            var result = await _ifscService.GetIfscDetailsAsync(ifsc);
            return Ok(result);
        }
    }
}
