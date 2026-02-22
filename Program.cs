using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using MedalsApi.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(opts =>
    {
        opts.JsonSerializerOptions.PropertyNamingPolicy =
            System.Text.Json.JsonNamingPolicy.CamelCase;
    });

var dbFolder = builder.Environment.IsProduction()
    ? "/home/data"
    : AppContext.BaseDirectory;

Directory.CreateDirectory(dbFolder);

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? $"Data Source={Path.Combine(dbFolder, "medals.db")}";

builder.Services.AddDbContext<MedalsDbContext>(opts =>
    opts.UseSqlite(connectionString));

var allowedOrigins = builder.Configuration
    .GetSection("AllowedOrigins")
    .Get<string[]>()
    ?? ["http://localhost:5173", "http://localhost:3000"];

builder.Services.AddCors(opts =>
    opts.AddDefaultPolicy(policy =>
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opts =>
    opts.SwaggerDoc("v1", new OpenApiInfo { Title = "Medals API", Version = "v1" }));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<MedalsDbContext>();
    dbContext.Database.Migrate();
}

app.UseSwagger();
app.UseSwaggerUI(opts =>
{
    opts.SwaggerEndpoint("/swagger/v1/swagger.json", "Medals API v1");
    opts.RoutePrefix = "swagger";
});

app.UseCors();
app.MapControllers();

app.Run();