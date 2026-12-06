using CodingPortfolio.Data;
using CodingPortfolio.DTOs;
using CodingPortfolio.Models;
using Microsoft.EntityFrameworkCore;

namespace CodingPortfolio.Services
{
    public class TaskService : ITaskService
    {
        private readonly ApplicationDbContext _context;

        public TaskService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<TaskResponse?> CreateTaskAsync(
            int projectId,
            int developerId,
            CreateTaskRequest request)
        {
            var project = await _context.Projects
                .FirstOrDefaultAsync(p =>
                    p.ProjectId == projectId &&
                    p.DeveloperId == developerId);

            if (project is null)
                return null;

            var task = new ProjectTask
            {
                Title = request.Title.Trim(),
                Priority = request.Priority,
                DueDate = request.DueDate,
                ProjectId = project.ProjectId
            };

            _context.ProjectTasks.Add(task);
            await _context.SaveChangesAsync();

            return MapToResponse(task);
        }

        public async Task<TaskResponse?> ToggleTaskAsync(
            int taskId,
            int developerId)
        {
            var task = await _context.ProjectTasks
                .FirstOrDefaultAsync(t =>
                    t.TaskId == taskId &&
                    t.Project.DeveloperId == developerId);

            if (task is null)
                return null;

            task.IsCompleted = !task.IsCompleted;
            await _context.SaveChangesAsync();

            return MapToResponse(task);
        }

        public async Task<IEnumerable<TaskResponse>?> GetTasksByProjectAsync(
            int projectId,
            int developerId)
        {
            var projectExists = await _context.Projects
                .AnyAsync(p =>
                    p.ProjectId == projectId &&
                    p.DeveloperId == developerId);

            if (!projectExists)
                return null;

            var tasks = await _context.ProjectTasks
                .AsNoTracking()
                .Where(t => t.ProjectId == projectId)
                .OrderBy(t => t.IsCompleted)
                .ThenBy(t => t.DueDate)
                .ToListAsync();

            return tasks.Select(MapToResponse);
        }

        public async Task<TaskResponse?> UpdateTaskAsync(
            int taskId,
            int developerId,
            UpdateTaskRequest request)
        {
            var task = await _context.ProjectTasks
                .FirstOrDefaultAsync(t =>
                    t.TaskId == taskId &&
                    t.Project.DeveloperId == developerId);

            if (task is null)
                return null;

            task.Title = request.Title.Trim();
            task.Priority = request.Priority;
            task.DueDate = request.DueDate;

            await _context.SaveChangesAsync();

            return MapToResponse(task);
        }

        public async Task<bool> DeleteTaskAsync(int taskId, int developerId)
        {
            var task = await _context.ProjectTasks
                .FirstOrDefaultAsync(t =>
                    t.TaskId == taskId &&
                    t.Project.DeveloperId == developerId);

            if (task is null)
                return false;

            _context.ProjectTasks.Remove(task);
            await _context.SaveChangesAsync();

            return true;
        }

        private static TaskResponse MapToResponse(ProjectTask t) => new(
            t.TaskId,
            t.Title,
            t.Priority,
            t.IsCompleted,
            t.DueDate
        );
    }
}
