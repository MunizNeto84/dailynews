using DailyNews.Infrastructure.Persistence;
using DailyNews.Application.DTOs;
using DailyNews.Application.Interfaces.Repositories;
using DailyNews.Application.Validators;
using DailyNews.Infrastructure.Persistence.Repositories;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<DailyNewsDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<ISourceRepository, SourceRepository>();
builder.Services.AddScoped<IValidator<CreateSourceRequest>, CreateSourceRequestValidator>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
