namespace GrtTorchBearer.Infrastructure.Data
{
    public class BusinessAccount
    {
        public string Id { get; set; } = string.Empty;
        public string OwnerId { get; set; } = string.Empty;
        public string BusinessName { get; set; } = string.Empty;
        public string RegistrationNumber { get; set; } = string.Empty;
        public string TaxId { get; set; } = string.Empty;
        public string Industry { get; set; } = string.Empty;
        public decimal AnnualRevenue { get; set; }
        public string Website { get; set; } = string.Empty;
        public bool IsVerified { get; set; }
        public string VerificationStatus { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
