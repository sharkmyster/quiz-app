namespace QuizApp.Domain;

public class Quiz : BaseDomainModel
{
    public required string Title { get; set; }
    public string? Description { get; set; }

    public ICollection<QuizQuestion> QuizQuestions { get; set; } = [];

    // public required int AuthorId { get; set; }
    // public User Author { get; set; } = null!;
}
