namespace GrtTorchBearer.Core.Services.Interfaces;

/// <summary>
/// Service for managing business accounts and operations
/// </summary>
public interface IBusinessService
{
    /// <summary>
    /// Create new business account
    /// </summary>
    Task<BusinessAccountDto> CreateBusinessAccountAsync(string userId, CreateBusinessAccountDto business);

    /// <summary>
    /// Get business account details
    /// </summary>
    Task<BusinessAccountDto> GetBusinessAccountAsync(string businessId);

    /// <summary>
    /// Update business account
    /// </summary>
    Task<bool> UpdateBusinessAccountAsync(string businessId, UpdateBusinessAccountDto business);

    /// <summary>
    /// Get business transactions
    /// </summary>
    Task<List<BusinessTransactionDto>> GetTransactionsAsync(string businessId);

    /// <summary>
    /// Get business analytics
    /// </summary>
    Task<BusinessAnalyticsDto> GetAnalyticsAsync(string businessId);

    /// <summary>
    /// Verify business account
    /// </summary>
    Task<bool> VerifyBusinessAsync(string businessId, BusinessVerificationDto verification);
}

public class BusinessAccountDto
{
    public string Id { get; set; }
    public string UserId { get; set; }
    public string BusinessName { get; set; }
    public string RegistrationNumber { get; set; }
    public string TaxId { get; set; }
    public string Industry { get; set; }
    public bool IsVerified { get; set; }
    public decimal AnnualRevenue { get; set; }
    public DateTime CreatedDate { get; set; }
}

public class CreateBusinessAccountDto
{
    public string BusinessName { get; set; }
    public string RegistrationNumber { get; set; }
    public string TaxId { get; set; }
    public string Industry { get; set; }
    public decimal AnnualRevenue { get; set; }
}

public class UpdateBusinessAccountDto
{
    public string BusinessName { get; set; }
    public string Industry { get; set; }
    public decimal AnnualRevenue { get; set; }
}

public class BusinessTransactionDto
{
    public string Id { get; set; }
    public string BusinessId { get; set; }
    public decimal Amount { get; set; }
    public string TransactionType { get; set; }
    public DateTime TransactionDate { get; set; }
    public string Description { get; set; }
}

public class BusinessAnalyticsDto
{
    public string BusinessId { get; set; }
    public decimal TotalRevenue { get; set; }
    public int TotalTransactions { get; set; }
    public decimal AverageTransactionValue { get; set; }
    public int ActiveListings { get; set; }
    public double ReputationScore { get; set; }
}

public class BusinessVerificationDto
{
    public string DocumentUrl { get; set; }
    public string DocumentType { get; set; }
    public string VerificationNotes { get; set; }
}
