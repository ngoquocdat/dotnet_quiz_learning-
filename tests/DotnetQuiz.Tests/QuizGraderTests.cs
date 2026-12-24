using DotnetQuiz.Api.Models;
using DotnetQuiz.Api.Services;
using Xunit;

namespace DotnetQuiz.Tests;

public sealed class QuizGraderTests
{
    private readonly QuestionBank _bank = new();
    private readonly QuizGrader _grader;

    public QuizGraderTests() => _grader = new QuizGrader(_bank);

    [Fact]
    public void Grade_ReturnsPerfectScore_ForCorrectAnswers()
    {
        var result = _grader.Grade([new QuizAnswer(1, "B"), new QuizAnswer(2, "A")]);

        Assert.Equal(2, result.Total);
        Assert.Equal(2, result.Correct);
        Assert.Equal(100m, result.Percentage);
        Assert.All(result.Feedback, item => Assert.True(item.IsCorrect));
    }

    [Fact]
    public void Grade_ReturnsPartialScore_ForMixedAnswers()
    {
        var result = _grader.Grade([new QuizAnswer(1, "B"), new QuizAnswer(2, "D")]);

        Assert.Equal(1, result.Correct);
        Assert.Equal(50m, result.Percentage);
    }

    [Fact]
    public void Grade_RejectsDuplicateQuestion()
    {
        Assert.Throws<ArgumentException>(() => _grader.Grade(
            [new QuizAnswer(1, "A"), new QuizAnswer(1, "B")]));
    }

    [Fact]
    public void Grade_RejectsUnknownQuestion()
    {
        Assert.Throws<ArgumentException>(() => _grader.Grade([new QuizAnswer(999, "A")]));
    }

    [Fact]
    public void Grade_RejectsInvalidOption()
    {
        Assert.Throws<ArgumentException>(() => _grader.Grade([new QuizAnswer(1, "Z")]));
    }

    [Fact]
    public void Grade_RejectsEmptyAttempt()
    {
        Assert.Throws<ArgumentException>(() => _grader.Grade([]));
    }

    [Fact]
    public void QuestionBank_DoesNotExposeAnswerKeysInPublicProjection()
    {
        var publicQuestion = Assert.Single(_bank.GetPublicQuestions("csharp", 1));

        Assert.Equal(1, publicQuestion.Id);
        Assert.False(typeof(PublicQuestion).GetProperties()
            .Any(property => property.Name.Contains("Correct", StringComparison.OrdinalIgnoreCase)));
    }
}
