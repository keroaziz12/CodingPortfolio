using CodingPortfolio.Data;
using CodingPortfolio.DTOs;
using CodingPortfolio.Models;
using Microsoft.EntityFrameworkCore;

namespace CodingPortfolio.Services
{
    public class ProjectService : IProjectService
    {
        private readonly ApplicationDbContext _context;

        public ProjectService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DeveloperProfileResponse?> GetProfileAsync(int developerId)
        {
            var developer = await _context.Developers
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.DeveloperId == developerId);

            return developer is null ? null : MapProfile(developer);
        }

        public async Task<DeveloperProfileResponse?> UpdateProfileAsync(
            int developerId,
            UpdateProfileRequest request)
        {
            var developer = await _context.Developers
                .FirstOrDefaultAsync(d => d.DeveloperId == developerId);

            if (developer is null)
                return null;

            developer.Name = request.Name.Trim();
            developer.Bio = request.Bio?.Trim();
            developer.GitHubUrl = request.GitHubUrl?.Trim();

            await _context.SaveChangesAsync();

            return MapProfile(developer);
        }

        public async Task<IEnumerable<ProjectResponse>> GetProjectsByDeveloperAsync(
            int developerId)
        {
            var projects = await _context.Projects
                .AsNoTracking()
                .Where(p => p.DeveloperId == developerId)
                .OrderByDescending(p => p.ProjectId)
                .ToListAsync();

            return projects.Select(MapToResponse);
        }

        public async Task<ProjectResponse?> GetProjectByIdAsync(
            int projectId,
            int developerId)
        {
            var project = await _context.Projects
                .AsNoTracking()
                .FirstOrDefaultAsync(p =>
                    p.ProjectId == projectId &&
                    p.DeveloperId == developerId);

            return project is null ? null : MapToResponse(project);
        }

        public async Task<ProjectResponse> CreateProjectAsync(
            CreateProjectRequest request,
            int developerId)
        {
            var project = new Project
            {
                Title = request.Title.Trim(),
                Description = request.Description.Trim(),
                Technologies = request.Technologies?.Trim(),
                GitHubUrl = request.GitHubUrl?.Trim(),
                LiveDemoUrl = request.LiveDemoUrl?.Trim(),
                Status = request.Status,
                DeveloperId = developerId
            };

            _context.Projects.Add(project);
            await _context.SaveChangesAsync();

            return MapToResponse(project);
        }

        public async Task<ProjectResponse?> UpdateProjectAsync(
            int projectId,
            UpdateProjectRequest request,
            int developerId)
        {
            var project = await _context.Projects
                .FirstOrDefaultAsync(p =>
                    p.ProjectId == projectId &&
                    p.DeveloperId == developerId);

            if (project is null)
                return null;

            project.Title = request.Title.Trim();
            project.Description = request.Description.Trim();
            project.Technologies = request.Technologies?.Trim();
            project.GitHubUrl = request.GitHubUrl?.Trim();
            project.LiveDemoUrl = request.LiveDemoUrl?.Trim();
            project.Status = request.Status;

            await _context.SaveChangesAsync();

            return MapToResponse(project);
        }

        public async Task<bool> DeleteProjectAsync(int projectId, int developerId)
        {
            var project = await _context.Projects
                .FirstOrDefaultAsync(p =>
                    p.ProjectId == projectId &&
                    p.DeveloperId == developerId);

            if (project is null)
                return false;

            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();

            return true;
        }

        private static DeveloperProfileResponse MapProfile(Developer d) => new(
            d.DeveloperId,
            d.Name,
            d.Email,
            d.Bio,
            d.GitHubUrl,
            d.CreatedAt
        );

        private static ProjectResponse MapToResponse(Project p) => new(
            p.ProjectId,
            p.Title,
            p.Description,
            p.Technologies,
            p.GitHubUrl,
            p.LiveDemoUrl,
            p.Status,
            p.DeveloperId
        );
    }
}
