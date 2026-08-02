// Part 2 — minimal app used for the App Service deployment walkthrough.
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Ok(new
{
    message = "Deployed to Azure App Service 🎉",
    environment = app.Environment.EnvironmentName,
    machine = Environment.MachineName
}));
app.MapGet("/healthz", () => Results.Ok("healthy"));

app.Run();
