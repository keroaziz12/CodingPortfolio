
using System.Security.Claims;
using CodingPortfolio.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CodingPortfolio.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DevelopersController : ControllerBase
    {
        private readonly IProjectService _projectService;

        public DevelopersController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(idClaim, out var developerId))
                return Unauthorized();

            var profile = await _projectService.GetProfileAsync(developerId);
            if (profile is null)
                return NotFound();

            return Ok(profile);
        }
    }
}