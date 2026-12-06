using CodingPortfolio.DTOs;

namespace CodingPortfolio.Services
{
    public interface IProjectService
    {
        Task<DeveloperProfileResponse?> GetProfileAsync(int developerId);

        Task<DeveloperProfileResponse?> UpdateProfileAsync(
            int developerId,
            UpdateProfileRequest request);

        Task<IEnumerable<ProjectResponse>> GetProjectsByDeveloperAsync(int developerId);

        Task<ProjectResponse?> GetProjectByIdAsync(int projectId, int developerId);

        Task<ProjectResponse> CreateProjectAsync(
            CreateProjectRequest request,
            int developerId);

        Task<ProjectResponse?> UpdateProjectAsync(
            int projectId,
            UpdateProjectRequest request,
            int developerId);

        Task<bool> DeleteProjectAsync(int projectId, int developerId);
    }
}
