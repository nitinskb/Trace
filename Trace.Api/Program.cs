using Microsoft.EntityFrameworkCore;
using Serilog;
using Trace.Api.Data;
using Trace.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<TraceDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IStudyService, StudyService>();
builder.Services.AddScoped<IAiStudyService, AiStudyService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor", policy =>
    {
        policy.WithOrigins("https://localhost:7220", "http://localhost:5230") // Blazor ports
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        var context = services.GetRequiredService<TraceDbContext>();
        await SeedData.Initialize(context);
    }
}

app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.UseCors("AllowBlazor");
app.UseAuthorization();
app.MapControllers();
app.MapGet("/", () => "Welcome to the Trace API!").ExcludeFromDescription();

try
{
    Log.Information("Starting Trace API...");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Trace API terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
