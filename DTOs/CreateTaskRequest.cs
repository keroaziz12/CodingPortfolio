

using CodingPortfolio.Models;
using System.ComponentModel.DataAnnotations;

namespace CodingPortfolio.DTOs
{
    public class CreateTaskRequest
    {
        [Required]
        [StringLength(200, MinimumLength = 2)]
        public string Title { get; set; } = string.Empty;
        public TaskPriority Priority { get; set; } = TaskPriority.Medium;
        public DateTime? DueDate { get; set; }
    }
}
