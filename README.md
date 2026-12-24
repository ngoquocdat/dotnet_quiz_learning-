# Dotnet Quiz Learning

A beginner-friendly **ASP.NET Core (.NET 10)** REST API for practicing C# and backend fundamentals.

## Features

- Browse quiz topics and multiple-choice questions.
- Never disclose correct answers when fetching questions.
- Submit answers, receive a score and per-question explanations.
- In-memory question bank with C#, async/await, dependency injection, EF Core, and DDD topics.
- Unit tests for grading rules, GitHub Actions CI, and Docker support.

> Learning scaffold: quiz content is stored in memory. There are no accounts, database, or saved attempts yet.

## Requirements

- .NET 10 SDK (or Docker with Docker Compose).

## Run locally

```bash
dotnet restore src/DotnetQuiz.Api/DotnetQuiz.Api.csproj
dotnet run --project src/DotnetQuiz.Api --urls http://localhost:5080
```

Open http://localhost:5080/swagger for the OpenAPI UI if available in a future extension. The current project deliberately has **no Swagger dependency**. Endpoints can be tested with curl:

```bash
curl http://localhost:5080/health
curl http://localhost:5080/api/topics
curl "http://localhost:5080/api/questions?topic=csharp&count=3"
curl -X POST http://localhost:5080/api/quizzes/submit \
  -H 'Content-Type: application/json' \
  -d '{"answers":[{"questionId":1,"optionId":"B"},{"questionId":2,"optionId":"A"}]}'
```

### API

| Method | Endpoint | Purpose |
| --- | --- | --- |
| GET | `/health` | Health check |
| GET | `/api/topics` | Available topics |
| GET | `/api/questions?topic=csharp&count=5` | Public questions (no answer keys); count 1–50 |
| POST | `/api/quizzes/submit` | Grade submitted answers |

The submit endpoint rejects empty attempts, duplicate question IDs, unknown IDs, and invalid option IDs with HTTP 400. The grade is the percentage of correct answers, rounded to two decimals.

## Tests

```bash
dotnet test tests/DotnetQuiz.Tests/DotnetQuiz.Tests.csproj
```

## Docker

```bash
docker compose up --build
curl http://localhost:5080/health
docker compose down
```

## Architecture

- `Models`: API contracts and quiz domain records.
- `Services/QuestionBank`: local question catalog and public projections.
- `Services/QuizGrader`: grading rules independent of HTTP.
- `Program.cs`: DI registrations, endpoint routes, and HTTP validation.

## Next steps

Introduce persistence (EF Core + SQLite/PostgreSQL), authenticated profiles, progress tracking, random quiz sessions, topic administration, and a React frontend.
