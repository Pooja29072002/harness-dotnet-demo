var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var items = new List<Item>
{
    new(1, "Laptop"),
    new(2, "Keyboard"),
};

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));
app.MapGet("/items", () => items);
app.MapPost("/items", (Item item) =>
{
    items.Add(item);
    return Results.Created($"/items/{item.Id}", item);
});

app.Run();

public record Item(int Id, string Name);

// Needed so the test project can boot the app in memory.
public partial class Program { }
