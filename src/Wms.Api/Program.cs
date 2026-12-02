using Microsoft.AspNetCore.Http.HttpResults;
using System.Numerics;
using Wms.Api.Endpoints;
using Wms.Api.Options;
using Wms.Api.Storage;
using Wms.Application.Interfaces;
using Wms.Application.Services;

var builder = WebApplication.CreateBuilder(args);

// Register OpenAPI document generation
builder.Services.AddOpenApi();

// WarehouseOption registration
builder.Services.Configure<WarehouseOptions>(
    builder.Configuration.GetSection(WarehouseOptions.SectionName));

// Add singeltons: IWarehouseSlotStore 
builder.Services.AddSingleton<IWarehouseSlotStore, InMemoryWarehouseSlotStore>();
// Add scoped: IInventoryService
builder.Services.AddScoped<IInventoryService, InventoryService>();

var app = builder.Build();

// Expose the JSON specification at /openapi/v1.json in Development
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Custom Request-Timing Middleware: measures request execution time
app.Use(async (context, next) =>
{
    var sw = System.Diagnostics.Stopwatch.StartNew();
    context.Response.OnStarting(() => 
    {
        context.Response.Headers["X-Execution-Time-Ms"] = sw.ElapsedMilliseconds.ToString();
        return Task.CompletedTask;

    });
    await next(context);
});

// Minimal API Endpoints: 
app.MapSlotEndpoints();


app.Run();
