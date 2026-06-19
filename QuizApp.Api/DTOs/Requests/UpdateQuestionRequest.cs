
namespace QuizApp.Api.DTOs.Requests;

public class UpdateQuestionDto
{
    public string? Body { get; set; }
    public Guid? CategoryId { get; set; }
    public List<CreateAnswerRequest>? Answers { get; set; }
}