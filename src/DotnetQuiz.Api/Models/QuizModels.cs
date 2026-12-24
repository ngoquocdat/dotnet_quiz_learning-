namespace DotnetQuiz.Api.Models;

// Internal model includes the answer key; never return this record from public question endpoints.
public sealed record Question(
    int Id,
    string Topic,
    string Prompt,
    IReadOnlyList<AnswerOption> Options,
    string CorrectOptionId,
    string Explanation);

public sealed record AnswerOption(string Id, string Text);
public sealed record PublicQuestion(int Id, string Topic, string Prompt, IReadOnlyList<AnswerOption> Options);
public sealed record QuizAnswer(int QuestionId, string OptionId);
public sealed record SubmitQuizRequest(IReadOnlyList<QuizAnswer>? Answers);
public sealed record QuestionFeedback(int QuestionId, string SubmittedOptionId, string CorrectOptionId, bool IsCorrect, string Explanation);
public sealed record QuizResult(int Total, int Correct, decimal Percentage, IReadOnlyList<QuestionFeedback> Feedback);
