using System.Security.Claims;
using CodingPortfolio.DTOs;
using CodingPortfolio.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CodingPortfolio.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;

        public ProjectsController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var developerId = GetCurrentDeveloperId();
            if (developerId is null)
                return Unauthorized();

            var projects = await _projectService
                .GetProjectsByDeveloperAsync(developerId.Value);

            return Ok(projects);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var developerId = GetCurrentDeveloperId();
            if (developerId is null)
                return Unauthorized();

            var project = await _projectService
                .GetProjectByIdAsync(id, developerId.Value);

            if (project is null)
                return NotFound();

            return Ok(project);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProjectRequest request)
        {
            var developerId = GetCurrentDeveloperId();
            if (developerId is null)
                return Unauthorized();

            var created = await _projectService
                .CreateProjectAsync(request, developerId.Value);

            return CreatedAtAction(nameof(GetById), new { id = created.ProjectId }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateProjectRequest request)
        {
            var developerId = GetCurrentDeveloperId();
            if (developerId is null)
                return Unauthorized();

            var updated = await _projectService
                .UpdateProjectAsync(id, request, developerId.Value);

            if (updated is null)
                return NotFound();

            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var developerId = GetCurrentDeveloperId();
            if (developerId is null)
                return Unauthorized();

            var deleted = await _projectService
                .DeleteProjectAsync(id, developerId.Value);

            if (!deleted)
                return NotFound();

            return NoContent();
        }

        private int? GetCurrentDeveloperId()
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(idClaim, out var developerId) ? developerId : null;
        }
    }
}
