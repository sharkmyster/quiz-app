using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using QuizApp.Data;
using QuizApp.Domain;

var verbose = args.Contains("--verbose");
var reset = args.Contains("--reset");

var folder = Environment.SpecialFolder.LocalApplicationData;
var path = Environment.GetFolderPath(folder);
var dbPath = Path.Combine(path, "quizdatabase.db");

var optionsBuilder = new DbContextOptionsBuilder<QuizDbContext>()
    .UseSqlite($"Data Source={dbPath}");

if (verbose)
{
    optionsBuilder
        .LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information)
        .EnableSensitiveDataLogging();
}

var options = optionsBuilder.Options;

await using var db = new QuizDbContext(options);

// Ensure the database is created / migrations applied
if (reset)
{
    await db.Database.EnsureDeletedAsync();
    Console.WriteLine("Database deleted.");
}
await db.Database.EnsureCreatedAsync();

// --- Sandbox area: add DbContext commands below ---

await SeedUser("Daniel", Role.Admin);
await SeedUser("Issy", Role.Author);
await SeedUser("Lochlan");

var author = await db.Users.FirstAsync(u => u.Role == Role.Author);

await SeedQuiz("First Quiz", author.Id);
await SeedQuestion("What is the capital of Finland?", ["Helsinki", "London", "Dublin", "Tokyo"]);

var users = await db.Users.ToListAsync();
Console.WriteLine($"Users: {users.Count}");

var quizzes = await db.Quizzes.ToListAsync();
Console.WriteLine($"Quizzes: {quizzes.Count}");

var questions = await db.Questions.ToListAsync();
Console.WriteLine($"Questions: {questions.Count}");

var quiz = await db.Quizzes
            .Include(quiz => quiz.QuizQuestions)
            .ThenInclude(qq => qq.Question)
            .ThenInclude(question => question.Answers)
            .FirstOrDefaultAsync();

if (quiz is not null)
{
    Console.WriteLine("\n----------------------\n");
    Console.WriteLine(quiz.Title);
    Console.WriteLine();
    foreach (var qq in quiz.QuizQuestions)
    {
        Console.WriteLine(qq.Question.Body);

        foreach (var answer in qq.Question.Answers)
        {
            Console.WriteLine(answer.Body);
        }
        Console.WriteLine();
    }
    Console.WriteLine();
}

async Task SeedUser(string username, Role? role = null)
{
    var exists = await db.Users.AnyAsync(u => u.Username == username);
    if (exists) return;

    var newUser = new User { Username = username };

    if (role != null)
    {
        newUser.Role = role.Value;
    }

    await db.Users.AddAsync(newUser);
    await db.SaveChangesAsync();
}

async Task SeedQuiz(string title, int authorId)
{
    var exists = await db.Quizzes.AnyAsync(q => q.Title == title);
    if (exists) return;

    var quiz = new Quiz { Title = title, AuthorId = authorId };

    for (int i = 0; i < 8; i++)
    {
        var question = new Question
        {
            Body = $"Question {i + 1}",
            Category = Category.CreativeArts,
            Answers = [
                new Answer { Body = "Answer A", IsCorrect = true},
                new Answer { Body = "Answer B", IsCorrect = false},
                new Answer { Body = "Answer C", IsCorrect = false},
                new Answer { Body = "Answer D", IsCorrect = false},

            ]
        };

        quiz.QuizQuestions.Add(new QuizQuestion
        {
            Quiz = quiz,
            Question = question,
            Order = i + 1
        });

    }

    await db.Quizzes.AddAsync(quiz);
    await db.SaveChangesAsync();
}

async Task SeedQuestion(string body, string[] answers)
{
    var exists = await db.Questions.AnyAsync(q => q.Body == body);
    if (exists) return;

    var answersCollection = answers.Select((a, i) => new Answer { Body = a, IsCorrect = i == 0 }).ToList();

    await db.Questions.AddAsync(new Question { Body = body, Category = Category.CreativeArts, Answers = answersCollection });
    await db.SaveChangesAsync();
}

