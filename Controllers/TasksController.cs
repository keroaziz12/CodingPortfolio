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
            var developerId = GetCurrentDeveloperId();
            if (developerId is null)
                return Unauthorized();

            var task = await _taskService.CreateTaskAsync(
                projectId,
                developerId.Value,
                request);

            if (task is null)
                return NotFound();

            return StatusCode(StatusCodes.Status201Created, task);
        }

        [HttpGet("projects/{projectId:int}/tasks")]
        public async Task<IActionResult> GetTasks(int projectId)
        {
            var developerId = GetCurrentDeveloperId();
            if (developerId is null)
                return Unauthorized();

            var tasks = await _taskService.GetTasksByProjectAsync(
                projectId,
                developerId.Value);

            if (tasks is null)
                return NotFound();

            return Ok(tasks);
        }

        [HttpPut("tasks/{id:int}")]
        public async Task<IActionResult> UpdateTask(
            int id,
            [FromBody] UpdateTaskRequest request)
        {
            var developerId = GetCurrentDeveloperId();
            if (developerId is null)
                return Unauthorized();

            var task = await _taskService.UpdateTaskAsync(
                id,
                developerId.Value,
                request);

            if (task is null)
                return NotFound();

            return Ok(task);
        }

        [HttpPut("tasks/{id:int}/toggle")]
        public async Task<IActionResult> ToggleTask(int id)
        {
            var developerId = GetCurrentDeveloperId();
            if (developerId is null)
                return Unauthorized();

            var task = await _taskService.ToggleTaskAsync(id, developerId.Value);

            if (task is null)
                return NotFound();

            return Ok(task);
        }

        [HttpDelete("tasks/{id:int}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var developerId = GetCurrentDeveloperId();
            if (developerId is null)
                return Unauthorized();

            var deleted = await _taskService.DeleteTaskAsync(id, developerId.Value);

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
