using Microsoft.EntityFrameworkCore;
using Rectangles;
using Rectangles.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Standard configuration pipeline: appsettings.json, appsettings.{Environment}.json,
// user secrets and environment variables (e.g. ConnectionStrings__DefaultConnection).
builder.Services.AddDbContext<RectanglesDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddMemoryCache();
builder.Services.AddScoped<IIntersectionService, IntersectionService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler();
    app.UseHsts();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

// Exposed for WebApplicationFactory-based tests.
public partial class Program { }
