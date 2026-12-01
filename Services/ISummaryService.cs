using CodingPortfolio.DTOs;

namespace CodingPortfolio.Services
{
    public interface ISummaryService
    {
        Task<PortfolioSummaryResponse> GetSummaryAsync(int developerId);
    }
}