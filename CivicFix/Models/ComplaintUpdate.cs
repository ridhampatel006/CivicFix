namespace CivicFix.Models;

public class ComplaintUpdate
{
    public int Id { get; set; }
    public int ComplaintId { get; set; }
    public Complaint? Complaint { get; set; }
    public ComplaintStatus Status { get; set; }
    public string? Remark { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
    public string? UpdatedById { get; set; }
}