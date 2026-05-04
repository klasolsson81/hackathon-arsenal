namespace StudyBuddy.Application.DTOs;

public record MaterialAddedDto(Guid MaterialId, string FileName, string Type, int ContentLength);
