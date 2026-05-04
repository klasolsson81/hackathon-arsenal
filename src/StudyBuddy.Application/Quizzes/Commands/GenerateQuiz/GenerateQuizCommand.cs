using Mediator;
using StudyBuddy.Application.Common;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Quizzes.Commands.GenerateQuiz;

public sealed record GenerateQuizCommand(Guid CourseId, List<Guid>? MaterialIds) : ICommand<Result<QuizGeneratedDto>>;
