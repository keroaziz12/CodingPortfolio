using CodingPortfolio.Models;

namespace CodingPortfolio.DTOs
{
    public record ProjectResponse(
        int ProjectId,
        string Title,
        string Description,
        string? Technologies,
        string? GitHubUrl,
        string? LiveDemoUrl,
        ProjectStatus Status,
        int DeveloperId
    );
}
