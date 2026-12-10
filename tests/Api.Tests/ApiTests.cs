using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

public class ApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ApiTests(WebApplicationFactory<Program> factory) => _client = factory.CreateClient();

    [Fact]
    public async Task Health_ReturnsOk()
    {
        var response = await _client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Items_ReturnsSeedData()
    {
        var items = await _client.GetFromJsonAsync<List<Item>>("/items");
        Assert.NotNull(items);
        Assert.True(items!.Count >= 2);
    }

    [Fact]
    public async Task PostItem_ReturnsCreated()
    {
        var response = await _client.PostAsJsonAsync("/items", new Item(99, "Mouse"));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
}
