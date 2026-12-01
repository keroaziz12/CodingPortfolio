
namespace CodingPortfolio.DTOs
{
    public record DeveloperProfileResponse(
        int DeveloperId,
        string Name,
        string Email,
        string? Bio,
        string? GitHubUrl,
        DateTime CreatedAt
    );
}