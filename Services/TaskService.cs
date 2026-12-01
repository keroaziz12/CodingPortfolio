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

            return new TaskResponse(
                task.TaskId,
                task.Title,
                task.Priority,
                task.IsCompleted,
                task.DueDate);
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

            return new TaskResponse(
                task.TaskId,
                task.Title,
                task.Priority,
                task.IsCompleted,
                task.DueDate);
        }
    }
}
