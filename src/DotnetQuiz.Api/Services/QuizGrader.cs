using DotnetQuiz.Api.Models;

namespace DotnetQuiz.Api.Services;

public sealed class QuizGrader(QuestionBank bank)
{
    public QuizResult Grade(IReadOnlyList<QuizAnswer>? answers)
    {
        if (answers is null || answers.Count == 0)
            throw new ArgumentException("At least one answer is required.");

        if (answers.Select(a => a.QuestionId).Distinct().Count() != answers.Count)
            throw new ArgumentException("Each question can be answered only once.");

        List<QuestionFeedback> feedback = [];
        foreach (var answer in answers)
        {
            var question = bank.Find(answer.QuestionId)
                ?? throw new ArgumentException($"Unknown question ID: {answer.QuestionId}.");

            if (string.IsNullOrWhiteSpace(answer.OptionId) ||
                !question.Options.Any(o => o.Id.Equals(answer.OptionId, StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException($"Invalid option for question {answer.QuestionId}.");

            var correct = question.CorrectOptionId.Equals(answer.OptionId, StringComparison.OrdinalIgnoreCase);
            feedback.Add(new QuestionFeedback(question.Id, answer.OptionId.ToUpperInvariant(),
                question.CorrectOptionId, correct, question.Explanation));
        }

        var correctCount = feedback.Count(f => f.IsCorrect);
        var percentage = Math.Round(100m * correctCount / feedback.Count, 2);
        return new QuizResult(feedback.Count, correctCount, percentage, feedback);
    }
}
