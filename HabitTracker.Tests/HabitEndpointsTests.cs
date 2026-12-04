using System.Net;
using System.Net.Http.Json;
using HabitTracker.Api.Contracts;
using HabitTracker.Api.Data;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HabitTracker.Tests;

public class HabitApiFixture : IAsyncLifetime
{
    private readonly string _dbPath = Path.Combine(
        Path.GetTempPath(), $"habit-tracker-test-{Guid.NewGuid()}.db");

    private WebApplicationFactory<Program> _factory = null!;
    public HttpClient Client { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseSetting("ConnectionStrings:DefaultConnection", $"Data Source={_dbPath}");
            });

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();

        Client = _factory.CreateClient();
    }

    public async Task DisposeAsync()
    {
        Client.Dispose();
        await _factory.DisposeAsync();
        SqliteConnection.ClearAllPools();
        if (File.Exists(_dbPath))
        {
            File.Delete(_dbPath);
        }
    }
}

public class HabitEndpointsTests(HabitApiFixture fixture) : IClassFixture<HabitApiFixture>
{
    private readonly HttpClient _client = fixture.Client;

    [Fact]
    public async Task PostHabit_WithEmptyTitle_ReturnsBadRequest()
    {
        var request = new CreateHabitRequest("", "Description", 5);

        var response = await _client.PostAsJsonAsync("/api/habits", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PostAndGetHabit_WorksEndToEnd()
    {
        var request = new CreateHabitRequest("Running", "30 min", 4);

        var createResponse = await _client.PostAsJsonAsync("/api/habits", request);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var created = await createResponse.Content.ReadFromJsonAsync<HabitResponse>();
        Assert.NotNull(created);
        Assert.Equal("Running", created.Title);

        var detailResponse = await _client.GetAsync($"/api/habits/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, detailResponse.StatusCode);
    }

    [Fact]
    public async Task CompleteHabit_TwiceOnSameDay_ReturnsConflict()
    {
        var create = await _client.PostAsJsonAsync("/api/habits", new CreateHabitRequest("Meditation", null, 7));
        var created = await create.Content.ReadFromJsonAsync<HabitResponse>();
        var date = new DateOnly(2026, 12, 3);

        var first = await _client.PostAsJsonAsync(
            $"/api/habits/{created!.Id}/completions",
            new CompleteHabitRequest(date, "First day"));

        var second = await _client.PostAsJsonAsync(
            $"/api/habits/{created.Id}/completions",
            new CompleteHabitRequest(date, "Retry"));

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }
}