using System.ComponentModel.DataAnnotations;

namespace QuizApp.Api.DTOs.Requests;

public class CreateAnswerRequest
{
    [Required]
    [MinLength(1)]
    public string Text { get; set; } = string.Empty;

    [Required]
    public bool IsCorrect { get; set; }
}