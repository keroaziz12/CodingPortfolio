using CodingPortfolio.DTOs;

namespace CodingPortfolio.Services
{
    public interface ITaskService
    {
        Task<TaskResponse?> CreateTaskAsync(
            int projectId,
            int DeveloperId,
            CreateTaskRequest request
        );
        Task<TaskResponse?> ToggleTaskAsync(
         int taskId,
         int developerId);
    }
}
