using System.Security.Claims;
using CodingPortfolio.DTOs;
using CodingPortfolio.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CodingPortfolio.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DevelopersController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IProjectService _projectService;

        public DevelopersController(
            IAuthService authService,
            IProjectService projectService)
        {
            _authService = authService;
            _projectService = projectService;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var developer = await _authService.RegisterAsync(
                request.Name,
                request.Email,
                request.Password);

            if (developer is null)
                return Conflict(new { message = "Email already registered" });

            var response = new DeveloperResponse(
                developer.DeveloperId,
                developer.Name,
                developer.Email,
                developer.CreatedAt);

            return StatusCode(StatusCodes.Status201Created, response);
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var token = await _authService.LoginAsync(
                request.Email,
                request.Password);

            if (token is null)
                return Unauthorized(new { message = "Invalid email or password" });

            return Ok(new AuthResponse(token));
        }

        [HttpGet("profile")]
        [Authorize]
        public async Task<IActionResult> GetProfile()
        {
            var developerId = GetCurrentDeveloperId();
            if (developerId is null)
                return Unauthorized();

            var profile = await _projectService.GetProfileAsync(developerId.Value);

            if (profile is null)
                return NotFound();

            return Ok(profile);
        }

        [HttpPut("profile")]
        [Authorize]
        public async Task<IActionResult> UpdateProfile(
            [FromBody] UpdateProfileRequest request)
        {
            var developerId = GetCurrentDeveloperId();
            if (developerId is null)
                return Unauthorized();

            var profile = await _projectService
                .UpdateProfileAsync(developerId.Value, request);

            if (profile is null)
                return NotFound();

            return Ok(profile);
        }

        private int? GetCurrentDeveloperId()
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(idClaim, out var developerId) ? developerId : null;
        }
    }
}
