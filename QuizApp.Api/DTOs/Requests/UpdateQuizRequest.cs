using System.ComponentModel.DataAnnotations;

namespace QuizApp.Api.DTOs.Requests;

public class UpdateQuizRequest
{
    [Required]
    [StringLength(200, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }
}