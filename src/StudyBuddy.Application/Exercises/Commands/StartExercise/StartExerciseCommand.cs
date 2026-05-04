using Mediator;
using StudyBuddy.Application.Common;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Exercises.Commands.StartExercise;

public sealed record StartExerciseCommand(Guid CourseId, Guid ConceptId) : ICommand<Result<ExerciseStartedDto>>;
