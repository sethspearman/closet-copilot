using ClosetCopilot.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddControllers();
builder.Services.AddHealthChecks();
builder.Services.AddSingleton<SqliteDatabase>();
builder.Services.AddScoped<WardrobeStore>();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var database = scope.ServiceProvider.GetRequiredService<SqliteDatabase>();
    await database.InitializeAsync();
}

app.UseExceptionHandler();
app.UseAuthorization();

app.MapGet("/", () => Results.Ok(new
{
    name = "Closet Copilot API",
    status = "ok",
    docs = "See README for planned API surface",
}));
app.MapHealthChecks("/health");
app.MapControllers();

app.Run();
