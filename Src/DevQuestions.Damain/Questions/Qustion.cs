using System.Dynamic;

namespace DevQuestions.Domain.Questions;

public class Questions
{

    public Guid Id { get; set; }
    public required string Title { get; set; }
    public required string Text { get; set; }
    public required Guid UserId { get; set; }

    public Guid? ScreenshotId { get; set; }
    public List<Answer> Answers { get; set; } = [];
    public Answer? Solution { get; set; }
    public List<Guid> Tegs { get; set; } = [];
}


// public class Answer
// {
//     public required Guid Id { get; set; }
//     public required Guid UserId { get; set; }
//     public required string Text { get; set; }
//     public required Questions Questions { get; set; }

// }