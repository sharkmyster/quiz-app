
namespace QuizApp.Api.DTOs.Requests;

public class QuestionSearchParams
{
    public string? Body { get; set; }           // fuzzy search term
    public int? CategoryId { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}