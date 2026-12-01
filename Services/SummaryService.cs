using CodingPortfolio.Data;
using CodingPortfolio.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CodingPortfolio.Services
{
    public class SummaryService : ISummaryService
    {
        private readonly ApplicationDbContext _context;

        public SummaryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PortfolioSummaryResponse> GetSummaryAsync(int developerId)
        {
            var totalProjects = await _context.Projects
                .CountAsync(p => p.DeveloperId == developerId);

            var totalTasks = await _context.ProjectTasks
                .CountAsync(t => t.Project.DeveloperId == developerId);

            var completedTasks = await _context.ProjectTasks
                .CountAsync(t =>
                    t.Project.DeveloperId == developerId &&
                    t.IsCompleted);

            var remainingTasks = totalTasks - completedTasks;

            return new PortfolioSummaryResponse(
                totalProjects,
                totalTasks,
                completedTasks,
                remainingTasks);
        }
    }
}