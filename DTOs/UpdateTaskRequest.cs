using System.ComponentModel.DataAnnotations;
using CodingPortfolio.Models;

namespace CodingPortfolio.DTOs
{
    public class UpdateTaskRequest
    {
        [Required, StringLength(200, MinimumLength = 2)]
        public string Title { get; set; } = string.Empty;

        public TaskPriority Priority { get; set; } = TaskPriority.Medium;

        public DateTime? DueDate { get; set; }
    }
}
