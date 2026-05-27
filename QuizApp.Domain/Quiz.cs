namespace QuizApp.Domain;

public class Quiz : BaseDomainModel
{
    public required string Title { get; set; }
    public ICollection<QuizQuestion> QuizQuestions { get; set; } = [];
}
