namespace QuizApp.Domain;

public class Question : BaseDomainModel
{
    public required string Body { get; set; }
    public required Category Category { get; set; }
    public required QuestionType Type { get; set; }

    public ICollection<Answer> Answers { get; set; } = [];
    public ICollection<QuizQuestion> QuizQuestions { get; set; } = [];
}

