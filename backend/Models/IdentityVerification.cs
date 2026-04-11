namespace GrtTorchBearer.Core.Models;

/// <summary>
/// Represents an identity verification entity for KYC
/// </summary>
public class IdentityVerification
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string UserId { get; set; }
    public string IdentificationType { get; set; } // Passport, DriverLicense, NationalId, etc.
    public string IdentificationNumber { get; set; }
    public string IssuingCountry { get; set; }
    public DateTime IssueDate { get; set; }
    public DateTime ExpirationDate { get; set; }
    public string DocumentFrontUrl { get; set; }
    public string DocumentBackUrl { get; set; }
    public string VerificationStatus { get; set; } = "Pending"; // Pending, Verified, Rejected, Expired
    public string VerificationMethod { get; set; } = "Manual"; // Manual, Automated, BiometricMatch
    public string RejectionReason { get; set; }
    public double ConfidenceScore { get; set; }
    public string VerifiedBy { get; set; }
    public DateTime? VerificationDate { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedDate { get; set; }
    public int AttemptsCount { get; set; }
    public DateTime? LastAttemptDate { get; set; }
}
