namespace QuizApp.Domain;

public class User : BaseDomainModel
{
    public required string Username { get; set; }
    public Role Role { get; set; } = Role.User;

    public ICollection<Quiz> AuthoredQuizzes { get; set; } = [];
}