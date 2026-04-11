namespace GrtTorchBearer.Core.Models;

/// <summary>
/// Represents a user registration entity
/// </summary>
public class UserRegistration
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string UserId { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string MiddleName { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string Country { get; set; }
    public string State { get; set; }
    public string City { get; set; }
    public string PostalCode { get; set; }
    public string StreetAddress { get; set; }
    public int CurrentStep { get; set; }
    public int CompletionPercentage { get; set; }
    public bool IsEmailVerified { get; set; }
    public bool IsPhoneVerified { get; set; }
    public DateTime RegistrationStartDate { get; set; }
    public DateTime? RegistrationCompletionDate { get; set; }
    public string RegistrationStatus { get; set; } = "InProgress"; // InProgress, Completed, Abandoned
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedDate { get; set; }
}
