using System.ComponentModel.DataAnnotations;
using QuizApp.Domain;

namespace QuizApp.Api.DTOs.Requests;

public class CreateQuestion
{
    [Required]
    public string? Body { get; set; }

    [Required]
    public QuestionType Type { get; set; }


    public Guid CategoryId { get; set; }
    public List<CreateAnswerRequest> Answers { get; set; }
}