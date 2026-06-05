using QuizApp.Domain;

namespace QuizApp.Api.DTOs.Responses;

public class QuizResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public DateTime CreatedDate { get; set; }
    public int QuestionCount { get; set; } // computed field

    public static QuizResponse FromEntity(Quiz quiz)
    => new()
    {
        Id = quiz.Id,
        Title = quiz.Title,
        CreatedDate = quiz.CreatedDate,
        QuestionCount = quiz.QuizQuestions.Count
    };
}