using System.Net;
using System.Net.Http.Json;
using CommandExample.Domain.Todos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CommandExample.Tests;

/// <summary>Runs the real app in memory. Each test gets its own app, and so its own empty list.</summary>
public sealed class TodoApiTests : IDisposable
{
    private readonly WebApplicationFactory<Program> _factory = new();
    private readonly HttpClient _client;

    public TodoApiTests() => _client = _factory.CreateClient();

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [Fact]
    public async Task The_list_starts_empty()
    {
        var items = await _client.GetFromJsonAsync<List<TodoItem>>("/api/todos", Token);

        items.Should().BeEmpty();
    }

    [Fact]
    public async Task An_item_can_be_created_updated_and_deleted()
    {
        var created = await _client.PostAsJsonAsync("/api/todos", new { title = "Buy milk" }, Token);
        created.StatusCode.Should().Be(HttpStatusCode.Created);
        created.Headers.Location.Should().Be("/api/todos/1");

        var updated = await _client.PutAsJsonAsync(
            "/api/todos/1", new { title = "Buy oat milk", isDone = true }, Token);
        updated.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var item = await _client.GetFromJsonAsync<TodoItem>("/api/todos/1", Token);
        item.Should().Be(new TodoItem(1, "Buy oat milk", IsDone: true));

        var deleted = await _client.DeleteAsync("/api/todos/1", Token);
        deleted.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var items = await _client.GetFromJsonAsync<List<TodoItem>>("/api/todos", Token);
        items.Should().BeEmpty();
    }

    [Theory]
    [InlineData("GET")]
    [InlineData("PUT")]
    [InlineData("DELETE")]
    public async Task A_missing_item_returns_404_with_problem_details(string method)
    {
        using var request = new HttpRequestMessage(new HttpMethod(method), "/api/todos/99");
        if (method == "PUT")
        {
            request.Content = JsonContent.Create(new { title = "Buy milk", isDone = false });
        }

        var response = await _client.SendAsync(request, Token);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/problem+json");
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    public async Task A_blank_title_returns_400(string? title)
    {
        var created = await _client.PostAsJsonAsync("/api/todos", new { title }, Token);
        var updated = await _client.PutAsJsonAsync("/api/todos/1", new { title, isDone = false }, Token);

        created.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        updated.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var problem = await created.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(Token);
        problem!.Errors.Should().ContainKey("title").WhoseValue.Should().Equal("A title is required.");
    }
}
