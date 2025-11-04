using CuttingPortalApi.Models;
using CuttingPortalApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CuttingPortalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IncidentsController : ControllerBase
    {


        private readonly IIncidentService _incidentService;

   
        public IncidentsController(IIncidentService incidentService)
        {
            _incidentService = incidentService;
        }

        
        [HttpGet("ignored")]
        public async Task<IActionResult> GetIgnoredIncidents()
        {
            var incidents = await _incidentService.GetIgnoredIncidentsAsync();
            return Ok(incidents); 
        }

      
        [HttpDelete("ignored/{id}")]
        public async Task<IActionResult> DeleteIgnoredIncident(int id)
        {
            await _incidentService.DeleteIgnoredIncidentAsync(id);
            return NoContent(); 
        }


        [HttpPost("manual")]
        public async Task<IActionResult> AddManualIncident([FromBody] AddManualIncidentRequest request)
        {
            try
            {
                await _incidentService.AddManualIncidentAsync(request);

               
                return Ok(new { Message = "Manual incident created successfully." });
            }
            catch (InvalidOperationException ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }



        [HttpPost("search")]
        public async Task<IActionResult> SearchIncidents([FromBody] IncidentSearchRequest request)
        {
            if (request == null)
            {
                return BadRequest("Search request cannot be null.");
            }

            try
            {
                var results = await _incidentService.SearchIncidentsAsync(request);

                return Ok(results);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred during search execution.", Details = ex.Message });
            }
        }
    }
}
