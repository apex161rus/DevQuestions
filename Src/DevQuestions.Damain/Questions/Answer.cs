namespace DevQuestions.Domain.Questions;

public class Answer
{
    public required Guid Id { get; set; }
    public required Guid UserId { get; set; }
    public required string Text { get; set; }
    public required Questions Questions { get; set; }
    public required Answer Parent { get; set; }
    public List<Guid> Comments { get; set; } = [];

}