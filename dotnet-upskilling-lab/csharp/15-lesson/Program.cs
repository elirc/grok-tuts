// 15 - Minimal API
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/tickets", () => new[] { "Bug 1", "Feature" });

app.Run();
