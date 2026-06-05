using QuizApp.Application.Interfaces;
using QuizApp.Domain;
using Microsoft.EntityFrameworkCore;

namespace QuizApp.Data.Repositories;

public class QuizRepository : IQuizRepository
{
    private readonly QuizDbContext _context;

    public QuizRepository(QuizDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Quiz>> GetAllAsync() => await _context.Quizzes.ToListAsync();

    public async Task<Quiz?> GetByIdAsync(int id) => await _context.Quizzes.FindAsync(id);

    public async Task AddAsync(Quiz quiz)
    {
        _context.Quizzes.Add(quiz);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Quiz quiz)
    {
        _context.Quizzes.Update(quiz);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var quiz = await _context.Quizzes.FindAsync(id);
        if (quiz != null) _context.Quizzes.Remove(quiz);
        await _context.SaveChangesAsync();
    }
}