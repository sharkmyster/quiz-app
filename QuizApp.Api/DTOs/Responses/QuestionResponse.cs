using QuizApp.Domain;

namespace QuizApp.Api.DTOs.Responses;

public class QuestionResponse
{
    public int Id { get; set; }
    public string Body { get; set; }
    public QuestionType Type { get; set; }
    public string Category { get; set; }
    public List<AnswerResponse> Answers { get; set; }
    public DateTime CreatedAt { get; set; }
}