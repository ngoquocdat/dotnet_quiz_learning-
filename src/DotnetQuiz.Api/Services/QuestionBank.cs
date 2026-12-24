using DotnetQuiz.Api.Models;

namespace DotnetQuiz.Api.Services;

public sealed class QuestionBank
{
    private readonly IReadOnlyList<Question> _questions =
    [
        new(1, "csharp", "What does the 'using' statement ensure for an IDisposable resource?",
            [new("A", "Automatic parallel execution"), new("B", "Disposal at the end of scope"), new("C", "Garbage collection immediately"), new("D", "A singleton lifetime")],
            "B", "A using statement ensures Dispose is called even when the body throws."),
        new(2, "csharp", "Which collection provides O(1) average-time lookup by a unique key?",
            [new("A", "Dictionary<TKey, TValue>"), new("B", "List<T>"), new("C", "Queue<T>"), new("D", "Stack<T>")],
            "A", "Dictionary uses a hash table for average constant-time lookups."),
        new(3, "async", "What typically happens during an awaited incomplete I/O operation?",
            [new("A", "A thread remains blocked"), new("B", "A new thread is always allocated"), new("C", "The calling thread can return to other work"), new("D", "The operation becomes synchronous")],
            "C", "Awaiting asynchronous I/O normally does not block a thread while waiting."),
        new(4, "async", "Does Task.Run guarantee a dedicated new OS thread?",
            [new("A", "Yes"), new("B", "No"), new("C", "Only for HTTP requests"), new("D", "Only with ConfigureAwait(false)")],
            "B", "Task.Run schedules work on the ThreadPool; it does not guarantee a dedicated thread."),
        new(5, "di", "What is the default lifetime for AddDbContext in ASP.NET Core?",
            [new("A", "Singleton"), new("B", "Transient"), new("C", "Scoped"), new("D", "Static")],
            "C", "AddDbContext registers the context as Scoped by default."),
        new(6, "di", "Why is injecting a scoped service into a singleton problematic?",
            [new("A", "It can capture a scoped dependency beyond its intended lifetime"), new("B", "It always causes a compiler error"), new("C", "It disables dependency injection"), new("D", "It turns the singleton into transient")],
            "A", "A singleton may hold a dependency past its intended scope; scope validation can detect this."),
        new(7, "efcore", "What does AsNoTracking() do for an EF Core query?",
            [new("A", "Disables SQL generation"), new("B", "Skips change tracking for returned entities"), new("C", "Adds a transaction"), new("D", "Caches results forever")],
            "B", "AsNoTracking avoids registering retrieved entities in the change tracker."),
        new(8, "efcore", "What is optimistic concurrency used for?",
            [new("A", "Preventing lost updates by detecting conflicting changes"), new("B", "Running every query in parallel"), new("C", "Removing indexes"), new("D", "Avoiding migrations")],
            "A", "A concurrency token lets EF detect when a row has changed since it was read."),
        new(9, "ddd", "What does a Bounded Context establish?",
            [new("A", "A physical database per class"), new("B", "A boundary where a domain model and language are consistent"), new("C", "A single API endpoint"), new("D", "A Kubernetes namespace")],
            "B", "A Bounded Context defines the boundary of a consistent domain model and its language."),
        new(10, "ddd", "Does a subdomain necessarily map one-to-one to a Bounded Context?",
            [new("A", "Always"), new("B", "Never"), new("C", "No; the boundaries serve different purposes"), new("D", "Only with microservices")],
            "C", "Subdomains describe business problem areas; Bounded Contexts are model boundaries.")
    ];

    public IReadOnlyList<string> GetTopics() =>
        _questions.Select(q => q.Topic).Distinct().OrderBy(x => x).ToArray();

    public IReadOnlyList<PublicQuestion> GetPublicQuestions(string? topic, int count) =>
        _questions
            .Where(q => string.IsNullOrWhiteSpace(topic) || q.Topic.Equals(topic, StringComparison.OrdinalIgnoreCase))
            .Take(count)
            .Select(q => new PublicQuestion(q.Id, q.Topic, q.Prompt, q.Options))
            .ToArray();

    public Question? Find(int id) => _questions.FirstOrDefault(q => q.Id == id);
}
