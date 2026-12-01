using System.Security.Claims;
using CodingPortfolio.DTOs;
using CodingPortfolio.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CodingPortfolio.Controllers
{
    [ApiController]
    [Route("api")]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpPost("projects/{projectId:int}/tasks")]
        public async Task<IActionResult> CreateTask(
            int projectId,
            [FromBody] CreateTaskRequest request)
        {
            var developerIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(developerIdValue, out var developerId))
                return Unauthorized();

            var task = await _taskService.CreateTaskAsync(
                projectId,
                developerId,
                request);

            if (task is null)
                return NotFound();

            return StatusCode(StatusCodes.Status201Created, task);
        }

        [HttpPut("tasks/{id:int}/toggle")]
        public async Task<IActionResult> ToggleTask(int id)
        {
            var developerIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(developerIdValue, out var developerId))
                return Unauthorized();

            var task = await _taskService.ToggleTaskAsync(id, developerId);

            if (task is null)
                return NotFound();

            return Ok(task);
        }
    }
}