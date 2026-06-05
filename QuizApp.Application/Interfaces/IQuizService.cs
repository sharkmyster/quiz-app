using QuizApp.Domain;

namespace QuizApp.Application.Interfaces;

public interface IQuizService
{
    Task<IEnumerable<Quiz>> GetQuizzesAsync();
    Task<Quiz?> GetQuizByIdAsync(int id);
    Task<Quiz> CreateQuizAsync(string title, string? description);
    Task<Quiz?> UpdateQuizAsync(int id, string title, string? description);
    Task DeleteQuizAsync(int id);
}