namespace GrtTorchBearer.Core.DTOs
{
    public class CreateBusinessAccountRequest
    {
        public string BusinessName { get; set; } = string.Empty;
        public string RegistrationNumber { get; set; } = string.Empty;
        public string TaxId { get; set; } = string.Empty;
        public string Industry { get; set; } = string.Empty;
        public decimal AnnualRevenue { get; set; }
        public string Website { get; set; } = string.Empty;
    }

    public class UpdateBusinessAccountRequest
    {
        public string? BusinessName { get; set; }
        public string? Industry { get; set; }
        public decimal? AnnualRevenue { get; set; }
        public string? Website { get; set; }
    }

    public class BusinessAccountDto
    {
        public string Id { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string BusinessName { get; set; } = string.Empty;
        public string RegistrationNumber { get; set; } = string.Empty;
        public string TaxId { get; set; } = string.Empty;
        public string Industry { get; set; } = string.Empty;
        public decimal AnnualRevenue { get; set; }
        public string Website { get; set; } = string.Empty;
        public bool IsVerified { get; set; }
        public string VerificationStatus { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
    }

    public class BusinessTransactionDto
    {
        public string Id { get; set; } = string.Empty;
        public string BusinessId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string TransactionType { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; }
        public string? Description { get; set; }
    }

    public class BusinessAnalyticsDto
    {
        public string BusinessId { get; set; } = string.Empty;
        public decimal TotalRevenue { get; set; }
        public int TotalTransactions { get; set; }
        public decimal AverageTransactionValue { get; set; }
        public int ActiveListings { get; set; }
        public double ReputationScore { get; set; }
    }

    public class BusinessVerificationRequest
    {
        public string DocumentUrl { get; set; } = string.Empty;
        public string DocumentType { get; set; } = string.Empty;
        public string VerificationNotes { get; set; } = string.Empty;
    }
}
