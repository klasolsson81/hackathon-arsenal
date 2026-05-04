using Mediator;
using StudyBuddy.Application.Common;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Courses.Commands.AddPdfMaterial;

public sealed record AddPdfMaterialCommand(Guid CourseId, string FileName, Stream PdfStream) : ICommand<Result<MaterialAddedDto>>;
