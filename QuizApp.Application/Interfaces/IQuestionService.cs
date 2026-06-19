using QuizApp.Domain;

namespace QuizApp.Application.Interfaces;

public interface IQuestionService
{
    Task<IEnumerable<Question>> GetQuestionsAsync();
    Task<Question?> GetQuestionByIdAsync(int id);
    Task<Question> CreateQuestionAsync(string body, string? description, List<Answer> answers);
    Task<Question?> UpdateQuestionAsync(int id, string title, string? description);
    Task DeleteQuestionAsync(int id);
}