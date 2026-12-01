namespace CodingPortfolio.DTOs
{
    public record PortfolioSummaryResponse(
        int TotalProjects,
        int TotalTasks,
        int CompletedTasks,
        int RemainingTasks
    );

}
