using Microsoft.AspNetCore.Mvc;
using AdCampaignDashboard.Models;
using AdCampaignDashboard.Services;

namespace AdCampaignDashboard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CampaignsController : ControllerBase
    {
        private readonly CampaignService _campaignService;

        public CampaignsController(CampaignService campaignService)
        {
            _campaignService = campaignService;
        }

        [HttpGet]
        public ActionResult<List<Campaign>> GetCampaigns()
        {
            var campaigns = _campaignService.GetAllCampaigns();
            return Ok(campaigns);
        }

        [HttpPost("{id}/status")]
        public async Task<IActionResult> UpdateCampaignStatus(
            int id, 
            [FromBody] StatusUpdateRequest request)
        {
            await Task.Delay(2000);

            if (string.IsNullOrWhiteSpace(request.NewStatus))
            {
                return BadRequest(new ErrorResponse 
                { 
                    Error = "NewStatus is required" 
                });
            }

            var (success, error) = _campaignService.UpdateCampaignStatus(id, request.NewStatus);

            if (!success)
            {
                return BadRequest(new ErrorResponse { Error = error ?? "Update failed" });
            }

            var updatedCampaign = _campaignService.GetCampaignById(id);
            return Ok(updatedCampaign);
        }
    }
}
