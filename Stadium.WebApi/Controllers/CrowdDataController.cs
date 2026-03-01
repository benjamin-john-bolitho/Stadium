using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stadium.BusinessLayer.DTO;
using Stadium.BusinessLayer.Interfaces;

namespace Stadium.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    //Authorization has purposely not been implemented for this controller but could be added by implementing an authentication service (most likely a JWT token).
    //[Authorize]
    public class CrowdDataController : ControllerBase
    {
        private readonly ILogger<CrowdDataController> _logger;
        private readonly ICrowdDataService _crowdDataService;

        public CrowdDataController(ILogger<CrowdDataController> logger, ICrowdDataService crowdDataService)
        {
            _logger = logger;
            _crowdDataService = crowdDataService;
        }

        [HttpGet(Name = "CrowdData")]
        public async Task<ActionResult<IEnumerable<CrowdDataDTO>>> Get(
            [FromQuery] string? gate,
            [FromQuery] string? type,
            [FromQuery] DateTime? startTime,
            [FromQuery] DateTime? endTime)
        {
            string correlationId = Guid.NewGuid().ToString();

            try
            {
                var result = await _crowdDataService.GetCrowdDataAsync(correlationId, gate, type, startTime, endTime);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Controller CrowdData: correlationId={CorrelationId}, gate={Gate}, type={Type}, startTime={StartTime}, endTime={EndTime}", correlationId, gate, type, startTime, endTime);
                return StatusCode(500, "An unexpected error occurred.");
            }
        }
    }
}
