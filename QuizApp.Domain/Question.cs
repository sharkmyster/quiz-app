namespace QuizApp.Domain;

public class Question : BaseDomainModel
{
    public required string Body { get; set; }
    public int? CorrectAnswerId { get; set; }
    public Answer? CorrectAnswer { get; set; }
    public ICollection<Answer>? Answers { get; set; }
}