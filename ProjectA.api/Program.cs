using Microsoft.EntityFrameworkCore;
using ProjectA.api.Extensions;
using ProjectA.Database.Data;
using ProjectA.Database.Services;
using ProjectA.Domain.Interfaces;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
});

//Serilog Configuring
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("Log/log.txt",
        rollingInterval: RollingInterval.Hour,
        rollOnFileSizeLimit: true)
    .CreateLogger();

builder.Host.UseSerilog();
builder.Services.MapAuth(builder.Configuration);

builder.Services.AddScoped<IAuthService,AuthService>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
