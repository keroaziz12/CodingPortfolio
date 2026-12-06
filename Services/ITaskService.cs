using CodingPortfolio.DTOs;

namespace CodingPortfolio.Services
{
    public interface ITaskService
    {
        Task<TaskResponse?> CreateTaskAsync(
            int projectId,
            int developerId,
            CreateTaskRequest request);

        Task<TaskResponse?> ToggleTaskAsync(
            int taskId,
            int developerId);

        Task<IEnumerable<TaskResponse>?> GetTasksByProjectAsync(
            int projectId,
            int developerId);

        Task<TaskResponse?> UpdateTaskAsync(
            int taskId,
            int developerId,
            UpdateTaskRequest request);

        Task<bool> DeleteTaskAsync(
            int taskId,
            int developerId);
    }
}
