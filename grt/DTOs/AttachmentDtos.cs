namespace GrtTorchBearer.Core.DTOs
{
    public class AttachmentDto
    {
        public string Id { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long Size { get; set; }
        public string Url { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; }
    }

    public class AttachmentUploadResponseDto
    {
        public bool Success { get; set; }
        public string AttachmentId { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}
