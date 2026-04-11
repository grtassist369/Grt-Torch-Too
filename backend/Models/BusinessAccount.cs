namespace GrtTorchBearer.Core.Models;

/// <summary>
/// Represents a business account entity
/// </summary>
public class BusinessAccount
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string OwnerId { get; set; }
    public string BusinessName { get; set; }
    public string BusinessRegistrationNumber { get; set; }
    public string TaxIdentificationNumber { get; set; }
    public string LogoUrl { get; set; }
    public string Website { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
    public string Industry { get; set; }
    public string BusinessType { get; set; } // Sole Trader, Partnership, Company, etc.
    public int EmployeeCount { get; set; }
    public decimal AnnualRevenue { get; set; }
    public string RegistrationCountry { get; set; }
    public string RegistrationState { get; set; }
    public string RegistrationCity { get; set; }
    public bool IsVerified { get; set; }
    public string VerificationStatus { get; set; } = "Pending"; // Pending, Verified, Rejected
    public DateTime? VerificationDate { get; set; }
    public string VerifiedBy { get; set; }
    public double ReputationScore { get; set; }
    public int TotalTransactions { get; set; }
    public decimal TotalVolume { get; set; }
    public bool IsPremium { get; set; }
    public DateTime PremiumExpiryDate { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedDate { get; set; }
}
