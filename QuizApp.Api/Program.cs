using Microsoft.EntityFrameworkCore;
using QuizApp.Application.Interfaces;
using QuizApp.Application.Services;
using QuizApp.Data;
using QuizApp.Data.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<QuizDbContext>(options =>
        options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

// Dependency Injection - "when someone needs IQuizRepository, give them QuizRepository
builder.Services.AddScoped<IQuizRepository, QuizRepository>();

// Dependency Injection - "when someone needs IQuizService, give them QuizService
builder.Services.AddScoped<IQuizService, QuizService>();

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
