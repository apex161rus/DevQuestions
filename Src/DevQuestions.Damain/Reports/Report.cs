namespace DevQuestions.Domain.Reports;

public class Report
{
    public Guid Id { get; set; }

    public required Guid UseerId { get; set; }
    public required Guid ReportedUserId { get; set; }
    public required string Reason { get; set; }

    public Status Status { get; set; } = Status.Open;
    public DateTime CreatedAt { get; set; }

    public DateTime? UpdateAt { get; set; }
    public Guid? ResolvedBuUserId { get; set; }
}
