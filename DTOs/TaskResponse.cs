using CodingPortfolio.Models;

namespace CodingPortfolio.DTOs
{
    public record TaskResponse(

        int TaskId,
            string Title,
            TaskPriority Priority,
            bool IsCompleted,
            DateTime? DueDate
    );
}
