using QuizApp.Api.DTOs.Requests;
using QuizApp.Api.DTOs.Responses;
using QuizApp.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace QuizApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuizzesController : ControllerBase
{
    private readonly IQuizService _quizService;

    public QuizzesController(IQuizService quizService)
    {
        _quizService = quizService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var quizzes = await _quizService.GetQuizzesAsync();
        var response = quizzes.Select(QuizResponse.FromEntity);
        return Ok(response);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var quiz = await _quizService.GetQuizByIdAsync(id);
        if (quiz is null) return NotFound();  // 404
        return Ok(QuizResponse.FromEntity(quiz));  // 200
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateQuizRequest request)
    {
        // [ApiController] already validated the request DTO for us
        var quiz = await _quizService.CreateQuizAsync(request.Title, request.Description);
        var response = QuizResponse.FromEntity(quiz);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response); // 201
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateQuizRequest request)
    {
        var updated = await _quizService.UpdateQuizAsync(id, request.Title, request.Description);
        if (updated is null) return NotFound();
        return Ok(QuizResponse.FromEntity(updated));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _quizService.DeleteQuizAsync(id);

        return NoContent(); // 204
    }
}