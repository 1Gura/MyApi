using Microsoft.EntityFrameworkCore;
using MyApi.Data;
using MyApi.Services;
using MyApi.Middleware;
using Mapster;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();


// Swagger (нужно поле AddSwaggerGen)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DI
builder.Services.AddScoped<IUserService, UserService>();

// PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
    options.UseSnakeCaseNamingConvention();
});

builder.Services.AddMapster();

var app = builder.Build();


// Custom middleware
app.UseMiddleware<RequestLoggingMiddleware>();

// Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapUsersEndpoints(); // <<< подключили
// app.MapControllers();

app.Run();
