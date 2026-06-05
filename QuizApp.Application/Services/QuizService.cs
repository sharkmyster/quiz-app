using QuizApp.Application.Interfaces;
using QuizApp.Domain;

namespace QuizApp.Application.Services;

public class QuizService : IQuizService
{
    private readonly IQuizRepository _quizRepo;

    public QuizService(IQuizRepository quizRepo)
    {
        _quizRepo = quizRepo;
    }

    public async Task<IEnumerable<Quiz>> GetQuizzesAsync()
    {
        return await _quizRepo.GetAllAsync();
    }

    public async Task<Quiz?> GetQuizByIdAsync(int id)
    {
        return await _quizRepo.GetByIdAsync(id);
    }

    public async Task<Quiz> CreateQuizAsync(string title, string? description)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Quiz title cannot be empty");

        var quiz = new Quiz
        {
            Title = title,
            Description = description
        };

        await _quizRepo.AddAsync(quiz);
        return quiz;
    }

    public async Task<Quiz?> UpdateQuizAsync(int id, string title, string? description)
    {
        var quiz = await _quizRepo.GetByIdAsync(id);
        if (quiz is null) return null;

        quiz.Title = title;
        quiz.Description = description;

        await _quizRepo.UpdateAsync(quiz);
        return quiz;
    }

    public async Task DeleteQuizAsync(int id)
    {
        await _quizRepo.DeleteAsync(id);
    }
}