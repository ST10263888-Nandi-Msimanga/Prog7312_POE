namespace MunicipalServicesMvc.Models
{
    public enum IssueCategory { Sanitation, Roads, Utilities, Other }
    public enum IssueStatus { Open, InReview, Closed }

    public class Issue
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public IssueCategory Category { get; set; } = IssueCategory.Other;
        public IssueStatus Status { get; set; } = IssueStatus.Open;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public List<string> AttachmentPaths { get; set; } = new();
    }
}