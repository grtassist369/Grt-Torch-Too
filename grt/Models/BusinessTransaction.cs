namespace GrtTorchBearer.Infrastructure.Data
{
    public class BusinessTransaction
    {
        public string Id { get; set; } = string.Empty;
        public string BusinessId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string TransactionType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
