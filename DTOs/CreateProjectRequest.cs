using System.ComponentModel.DataAnnotations;
using CodingPortfolio.Models;

namespace CodingPortfolio.DTOs
{
    public class CreateProjectRequest
    {
        [Required, StringLength(150, MinimumLength = 2)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(2000, MinimumLength = 5)]
        public string Description { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Technologies { get; set; }

        [Url, StringLength(300)]
        public string? GitHubUrl { get; set; }

        [Url, StringLength(300)]
        public string? LiveDemoUrl { get; set; }

        public ProjectStatus Status { get; set; } = ProjectStatus.Planning;
    }
}
