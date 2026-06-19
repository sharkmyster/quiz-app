using QuizApp.Application.Interfaces;
using QuizApp.Domain;

public class QuestionService : IQuestionService
{

    private readonly IQuizRepository _quizRepo;

    public QuestionService(IQuizRepository quizRepo)
    {
        _quizRepo = quizRepo;
    }

    // public async Task<Quiz> CreateQuizAsync(string title, string? description)
    // {
    //     if (string.IsNullOrWhiteSpace(title))
    //         throw new ArgumentException("Quiz title cannot be empty");

    //     var quiz = new Quiz
    //     {
    //         Title = title,
    //         Description = description
    //     };

    //     await _quizRepo.AddAsync(quiz);
    //     return quiz;
    // }

    public Task<Question> CreateQuestionAsync(string title, string? description, List<Answer> answers)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Question title cannot be empty");
        }
    }

    public Task DeleteQuestionAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Question?> GetQuestionByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Question>> GetQuestionsAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Question?> UpdateQuestionAsync(int id, string title, string? description)
    {
        throw new NotImplementedException();
    }
}