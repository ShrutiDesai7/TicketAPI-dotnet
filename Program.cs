using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using TicketAPI.Data;
using TicketAPI.Repositories;
using TicketAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Controllers + JSON (enums as strings: Open/InProgress/Closed)
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database (SQLite + EF Core)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=tickets.db";

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

// Repositories
builder.Services.AddScoped<ITicketRepository, TicketRepository>();
builder.Services.AddScoped<ICommentRepository, CommentRepository>();

// Services
builder.Services.AddScoped<ITicketService, TicketService>();
builder.Services.AddScoped<ICommentService, CommentService>();

var app = builder.Build();

// Apply migrations automatically (creates/updates SQLite DB on startup)
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();
}

// Enable Swagger
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();

app.Run();
