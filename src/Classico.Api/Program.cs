using Classico.Application.Books;
using Classico.Application.Ports;
using Classico.Infrastructure.Persistence;
using Classico.Infrastructure.Source;
using Classico.Infrastructure.Time;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// ⏰ Time
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IClock, SystemClock>();

// 📚 Persistence
builder.Services.AddSingleton<IBookRepository, InMemoryBookRepository>();

// ⛲ Sources
builder.Services.AddSingleton<IBookSource, SampleBookSource>();

// 🎯 Use cases
builder.Services.AddScoped<ImportBookFromSource>();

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
