namespace OnlineStore.Models
{
    public class Feedback
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;
        public string Subject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string? Email { get; set; }
        public FeedbackStatus Status { get; set; } = FeedbackStatus.New;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? RespondedAt { get; set; }
        public string? Response { get; set; }
    }

    public enum FeedbackStatus
    {
        New = 0,
        InProgress = 1,
        Resolved = 2,
        Closed = 3
    }
}
