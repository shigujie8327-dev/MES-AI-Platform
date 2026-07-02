using MES.Application.Interfaces;
using MES.Application.Models;
using MES.Application.Services;
using MES.Domain.Repositories;
using MES.Infrastructure;
using MES.Infrastructure.Repositories;
using MES.Shared.Common;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Postgres") ?? "Host=localhost;Port=5432;Database=mesdb;Username=postgres;Password=postgres";
builder.Services.AddDbContext<MesDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<IWorkItemRepository, EfCoreWorkItemRepository>();
builder.Services.AddScoped<IWorkItemService, WorkItemService>();

var app = builder.Build();

using var scope = app.Services.CreateScope();
var dbContext = scope.ServiceProvider.GetRequiredService<MesDbContext>();
await dbContext.Database.EnsureCreatedAsync();

app.MapGet("/api/workitems", async (IWorkItemService service, CancellationToken cancellationToken) =>
{
    var items = await service.GetAllAsync(cancellationToken);
    return Results.Ok(new ApiResponse<IReadOnlyList<WorkItemDto>>
    {
        Success = true,
        Message = "Retrieved successfully",
        Data = items
    });
});

app.MapGet("/api/workitems/{id:guid}", async (Guid id, IWorkItemService service, CancellationToken cancellationToken) =>
{
    var item = await service.GetByIdAsync(id, cancellationToken);
    return item is null
        ? Results.NotFound(new ApiResponse<string> { Success = false, Message = "Work item not found" })
        : Results.Ok(new ApiResponse<WorkItemDto>
        {
            Success = true,
            Message = "Retrieved successfully",
            Data = item
        });
});

app.MapPost("/api/workitems", async (CreateWorkItemRequest request, IWorkItemService service, CancellationToken cancellationToken) =>
{
    var created = await service.CreateAsync(request, cancellationToken);
    return Results.Created($"/api/workitems/{created.Id}", new ApiResponse<WorkItemDto>
    {
        Success = true,
        Message = "Created successfully",
        Data = created
    });
});

app.Run();
