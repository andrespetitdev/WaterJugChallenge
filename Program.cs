using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using WaterJugAPI.Models;
using WaterJugAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<WaterJugService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Water test",
        Version = "v1",
        Description = "water test"
    });
});

var app = builder.Build();

// Middleware Swagger
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Water Jug API v1");
    c.RoutePrefix = string.Empty;
});

app.MapPost("/api/waterjug/solve", (WaterJugRequest request, WaterJugService service) =>
{
    try
    {
        var result = service.Solve(request.XCapacity, request.YCapacity, request.ZAmountWanted);
        return Results.Ok(result);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
    catch (InvalidOperationException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
})
.WithName("SolveWaterJug");

app.Run();
