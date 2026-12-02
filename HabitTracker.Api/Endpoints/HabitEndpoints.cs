using System.ComponentModel.DataAnnotations;
using HabitTracker.Api.Contracts;
using HabitTracker.Api.Data;
using HabitTracker.Api.Domain;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
namespace HabitTracker.Api.Endpoints;

public static class HabitEndpoints
{
    public static IEndpointRouteBuilder MapHabitEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/habits")
            .WithTags("Habits");

        group.MapGet("/", GetAllHabits)
            .WithName(nameof(GetAllHabits));

        group.MapGet("/{id:int}", GetHabitById)
            .WithName(nameof(GetHabitById));

        group.MapPost("/", CreateHabit)
            .WithName(nameof(CreateHabit));

        group.MapPut("/{id:int}", UpdateHabit)
            .WithName(nameof(UpdateHabit));

        group.MapDelete("/{id:int}", DeleteHabit)
            .WithName(nameof(DeleteHabit));

        group.MapPost("{id:int}/completions", CompleteHabit)
            .WithName(nameof(CompleteHabit));

        return app;
    }

    private static async Task<Ok<List<Habit>>>> GetAllHabits(AppDbContext db, CancellationToken ct)
    {
        var habits = await db.Habits
            .AsNoTracking()
            .OrderByDescending(habits => habits.CreatedAtUtc)
            .Seelct(habits => new HabitResponse(
                 h.Id,
                h.Title,
                h.Description,
                h.TargetDaysPerWeek,
                h.CreatedAtUtc,
                h.Completions.Count))
            .ToListAsync(ct);

        return TypedResults.Ok(habits);
    }

    private static async Task<Results<Ok<HabitDetailResponse>, NotFound>> GetHabitById(int id, AppDbContext db, CancellationToken ct)
    {
        var habit = await db.Habits
            .AsNoTracking()
            .Where(h => h.Id == id)
            .Select(h => new HabitDetailResponse(
                h.Id,
                h.Title,
                h.Description,
                h.TargetDaysPerWeek,
                h.CreatedAtUtc,
                h.Completions
                .OrderByDescending(c => c.CompletedAtUtc)
                .Select(c => new HabitCompletionResponse(c.Id, c.CompletedAtUtc, c.Note))
                .ToList()))
            .FirstOrDefaultAsync(ct);

        return habit is null ? TypedResults.NotFound(): TypedResults.Ok(habit);
    }
}