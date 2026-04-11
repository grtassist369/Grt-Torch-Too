namespace GrtTorchBearer.Core.Models;

/// <summary>
/// Represents a user profile entity
/// </summary>
public class UserProfile
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string UserId { get; set; }
    public string Bio { get; set; }
    public string ProfileImageUrl { get; set; }
    public string CoverImageUrl { get; set; }
    public string Headline { get; set; }
    public string Location { get; set; }
    public string Website { get; set; }
    public string LinkedInUrl { get; set; }
    public string TwitterHandle { get; set; }
    public string GitHubUrl { get; set; }
    public string PortfolioUrl { get; set; }
    public List<string> Skills { get; set; } = new();
    public List<string> Certifications { get; set; } = new();
    public string ProfessionalTitle { get; set; }
    public string Industry { get; set; }
    public int YearsOfExperience { get; set; }
    public bool IsPublic { get; set; } = true;
    public int ProfileCompleteness { get; set; }
    public int ViewCount { get; set; }
    public int EndorsementCount { get; set; }
    public double AverageRating { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedDate { get; set; }
}
