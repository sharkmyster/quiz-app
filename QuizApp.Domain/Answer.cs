namespace QuizApp.Domain;

public class Answer : BaseDomainModel
{
    public required string Body { get; set; }
    public required bool IsCorrect { get; set; }

    public int QuestionId { get; set; }
    public Question Question { get; set; } = null!;
}