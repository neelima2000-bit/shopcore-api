using Scalar.AspNetCore;
using Microsoft.EntityFrameworkCore;
using ShopCore.Api.Data;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// The notebook file always sits in the ShopCore.Api folder,
// no matter which folder PowerShell started from.
var dbPath = Path.Combine(builder.Environment.ContentRootPath, "shopcore.db");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));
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
app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "ShopCore.Api" }));
app.Run();
