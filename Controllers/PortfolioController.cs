using System.Security.Claims;
using CodingPortfolio.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CodingPortfolio.Controllers
{
    [ApiController]
    [Route("api/portfolio")]
    [Authorize]
    public class PortfolioController : ControllerBase
    {
        private readonly ISummaryService _summaryService;

        public PortfolioController(ISummaryService summaryService)
        {
            _summaryService = summaryService;
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var developerIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(developerIdValue, out var developerId))
                return Unauthorized();

            var summary = await _summaryService.GetSummaryAsync(developerId);

            return Ok(summary);
        }
    }
}