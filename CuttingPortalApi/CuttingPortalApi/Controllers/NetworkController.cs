using CuttingPortalApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CuttingPortalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NetworkController : ControllerBase
    {

        private readonly INetworkService _networkService;

        
        public NetworkController(INetworkService networkService)
        {
            _networkService = networkService;
        }

        
        [HttpGet("children")]
        public async Task<IActionResult> GetNetworkChildren([FromQuery] int? parentKey)
        {
          
            var nodes = await _networkService.GetChildrenAsync(parentKey);
            return Ok(nodes);
        }
    
}
}
