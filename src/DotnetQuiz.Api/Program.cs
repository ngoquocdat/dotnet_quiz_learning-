using DotnetQuiz.Api.Models;
using DotnetQuiz.Api.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<QuestionBank>();
builder.Services.AddSingleton<QuizGrader>();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.MapGet("/api/topics", (QuestionBank bank) => Results.Ok(bank.GetTopics()));

app.MapGet("/api/questions", (string? topic, int? count, QuestionBank bank) =>
{
    if (count is < 1 or > 50)
        return Results.BadRequest(new { error = "count must be between 1 and 50." });

    if (!string.IsNullOrWhiteSpace(topic) &&
        !bank.GetTopics().Contains(topic, StringComparer.OrdinalIgnoreCase))
        return Results.BadRequest(new { error = "Unknown topic." });

    return Results.Ok(bank.GetPublicQuestions(topic, count ?? 10));
});

app.MapPost("/api/quizzes/submit", (SubmitQuizRequest request, QuizGrader grader) =>
{
    try
    {
        return Results.Ok(grader.Grade(request.Answers));
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.Run();

// Exposes the entry point for future ASP.NET Core integration tests.
public partial class Program { }
