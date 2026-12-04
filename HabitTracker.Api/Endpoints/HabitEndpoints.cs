using HabitTracker.Api.Contracts;
using HabitTracker.Api.Data;
using HabitTracker.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace HabitTracker.Api.Endpoints;

public static class HabitEndpoints
{
    public static IEndpointRouteBuilder MapHabitEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/habits").WithTags("Habits");

        group.MapGet("/", GetAll);
        group.MapGet("/{id:int}", GetById).WithName("GetHabitById");
        group.MapPost("/", Create);
        group.MapPut("/{id:int}", Update);
        group.MapDelete("/{id:int}", Delete);
        group.MapPost("/{id:int}/completions", Complete);

        return app;
    }

    private static async Task<IResult> GetAll(AppDbContext db, CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var habits = await db.Habits
            .AsNoTracking()
            .OrderByDescending(h => h.CreatedAtUtc)
            .Select(h => new HabitResponse(
                h.Id,
                h.Title,
                h.Description,
                h.TargetDaysPerWeek,
                h.CreatedAtUtc,
                h.Completions.Count,
                h.Completions.Any(c => c.CompletedAtUtc == today)))
            .ToListAsync(ct);

        return Results.Ok(habits);
    }

    private static async Task<IResult> GetById(int id, AppDbContext db, CancellationToken ct)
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

        return habit is null ? Results.NotFound() : Results.Ok(habit);
    }

    private static async Task<IResult> Create(CreateHabitRequest request, AppDbContext db, CancellationToken ct)
    {
        var habit = Habit.Create(request.Title, request.Description, request.TargetDaysPerWeek);

        db.Habits.Add(habit);
        await db.SaveChangesAsync(ct);

        var response = new HabitResponse(
           habit.Id, habit.Title, habit.Description, habit.TargetDaysPerWeek, habit.CreatedAtUtc, 0, false);   

        return Results.CreatedAtRoute("GetHabitById", new { id = habit.Id }, response);
    }

    private static async Task<IResult> Update(int id, UpdateHabitRequest request, AppDbContext db, CancellationToken ct)
    {
        var habit = await db.Habits.FirstOrDefaultAsync(h => h.Id == id, ct);
        if (habit is null) return Results.NotFound();

        habit.Update(request.Title, request.Description, request.TargetDaysPerWeek);
        await db.SaveChangesAsync(ct);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var totalCompletions = await db.HabitCompletions.CountAsync(c => c.HabitId == id, ct);
        var isCompletedToday = await db.HabitCompletions.AnyAsync(c => c.HabitId == id && c.CompletedAtUtc == today, ct);

        return Results.Ok(new HabitResponse(
            habit.Id, habit.Title, habit.Description, habit.TargetDaysPerWeek, habit.CreatedAtUtc, totalCompletions, isCompletedToday));
    }

    private static async Task<IResult> Delete(int id, AppDbContext db, CancellationToken ct)
    {
        var habit = await db.Habits.FirstOrDefaultAsync(h => h.Id == id, ct);
        if (habit is null) return Results.NotFound();

        db.Habits.Remove(habit);
        await db.SaveChangesAsync(ct);

        return Results.NoContent();
    }

    private static async Task<IResult> Complete(int id, CompleteHabitRequest request, AppDbContext db, CancellationToken ct)
    {
        var exists = await db.Habits.AnyAsync(h => h.Id == id, ct);
        if (!exists) return Results.NotFound();

        var date = request.CompletedDate ?? DateOnly.FromDateTime(DateTime.UtcNow);

        var alreadyDone = await db.HabitCompletions
            .AnyAsync(c => c.HabitId == id && c.CompletedAtUtc == date, ct);
        if (alreadyDone) return Results.Conflict($"Habit {id} is already completed on {date:yyyy-MM-dd}.");

        var completion = HabitCompletion.Create(id, date, request.Note);
        db.HabitCompletions.Add(completion);
        await db.SaveChangesAsync(ct);

        var response = new HabitCompletionResponse(completion.Id, completion.CompletedAtUtc, completion.Note);
        return Results.Created($"/api/habits/{id}/completions/{completion.Id}", response);
    }
}