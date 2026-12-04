using System.ComponentModel.DataAnnotations;

namespace HabitTracker.Api.Contracts;

public sealed record CreateHabitRequest(
    [property: Required(ErrorMessage ="Title is required")]
    [property: StringLength(100, MinimumLength =1, ErrorMessage = "Title must be between 1 and 100 characters")]
    string Title,

    [property: StringLength(500, ErrorMessage = "Description must be at most 500 characters")]
    string? Description,

    [property: Range(1,7, ErrorMessage = "Target days per week must be between 1 and 7")]
    int TargetDaysPerWeek);

public sealed record UpdateHabitRequest(
    [property: Required(ErrorMessage = "Title is required")]
    [property: StringLength(100, MinimumLength = 1, ErrorMessage = "Title must be between 1 and 100 characters")]
    string Title,

    [property: StringLength(500, ErrorMessage = "Description must be at most 500 characters")]
    string? Description,

    [property: Range(1, 7, ErrorMessage = "TargetDaysPerWeek must be between 1 and 7")]
    int TargetDaysPerWeek);

public sealed record CompleteHabitRequest(
    DateOnly? CompletedDate,

    [property: StringLength(500, ErrorMessage = "Note must be at most 500 characters")]
    string? Note);

public sealed record HabitResponse(
    int Id,
    string Title,
    string? Description,
    int TargetDaysPerWeek,
    DateTime CreatedAtUtc,
    int TotalCompletions,
    bool IsCompletedToday);

public sealed record HabitCompletionResponse(
    int Id,
    DateOnly CompletedAtUtc,
    string? Note);

public sealed record HabitDetailResponse(
    int Id,
    string Title,
    string? Description,
    int TargetDaysPerWeek,
    DateTime CreatedAtUtc,
    IReadOnlyList<HabitCompletionResponse> Completions);