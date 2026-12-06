using System.ComponentModel.DataAnnotations;

namespace CodingPortfolio.DTOs
{
    public class UpdateProfileRequest
    {
        [Required, StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Bio { get; set; }

        [Url, StringLength(300)]
        public string? GitHubUrl { get; set; }
    }
}
