using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Wms.Api.Endpoints;
using Wms.Api.Options;
using Wms.Application.Interfaces;
using Wms.Application.Services;
using Wms.Domain.Entities;
using Wms.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Register OpenAPI document generation
builder.Services.AddOpenApi();

// WarehouseOption registration
builder.Services.Configure<WarehouseOptions>(
    builder.Configuration.GetSection(WarehouseOptions.SectionName));

var connectionString = builder.Configuration.GetConnectionString("WmsDatabase")
    ?? throw new InvalidOperationException("Connection string 'WmsDatabase' not found.");

builder.Services.AddDbContext<WmsDbContext>(opt => opt.UseSqlite(connectionString));

//Register your EF Core repository as Scoped (replacing the old AddSingleton in-memory store!)
builder.Services.AddScoped<IWarehouseSlotStore, EfWarehouseSlotStore>();
// Add scoped: IInventoryService
builder.Services.AddScoped<IInventoryService, InventoryService>();

var app = builder.Build();

// Expose the JSON specification at /openapi/v1.json in Development
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

await SeedDatabaseAsync(app);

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

static async Task SeedDatabaseAsync(WebApplication app)
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<WmsDbContext>();

    // Optional: automatically applies pending migrations on startup (great for Docker/dev)
    await db.Database.MigrateAsync();

    // Idempotency guard: only seed if the table is empty
    if (!await db.Slots.AnyAsync())
    {
        var options = scope.ServiceProvider.GetRequiredService<IOptions<WarehouseOptions>>().Value;

        List<WarehouseSlot> initialSlots =
        [
            new WarehouseSlot() {
                SlotCode = $"{options.WarehouseName}-01.001.001.001",
                MaxWeightKg = 2 * options.DefaultMaxWeightKg,
                MaxVolumeCm3 = 2 * options.DefaultMaxVolumeCm3
            },
            new WarehouseSlot() {
                SlotCode = $"{options.WarehouseName}-01.001.001.002",
                MaxWeightKg = options.DefaultMaxWeightKg,
                MaxVolumeCm3 = options.DefaultMaxVolumeCm3
            },
            new WarehouseSlot() {
                SlotCode = $"{options.WarehouseName}-01.001.002.001",
                MaxWeightKg = options.DefaultMaxWeightKg,
                MaxVolumeCm3 = options.DefaultMaxVolumeCm3
            },
            new WarehouseSlot() {
                SlotCode = $"{options.WarehouseName}-02.001.001.001",
                MaxWeightKg = 2 * options.DefaultMaxWeightKg,
                MaxVolumeCm3 = 2 *  options.DefaultMaxVolumeCm3
            },
            new WarehouseSlot() {
                SlotCode = $"{options.WarehouseName}-02.001.002.001",
                MaxWeightKg = options.DefaultMaxWeightKg,
                MaxVolumeCm3 = options.DefaultMaxVolumeCm3
            },
            new WarehouseSlot() {
                SlotCode = $"{options.WarehouseName}-02.001.003.001",
                MaxWeightKg = options.DefaultMaxWeightKg,
                MaxVolumeCm3 = options.DefaultMaxVolumeCm3
            }
        ];
        await db.Slots.AddRangeAsync(initialSlots);
        await db.SaveChangesAsync();

    }

}