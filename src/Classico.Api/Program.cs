using System.Text.Json.Serialization;
using Classico.Api.Errors;
using Classico.Application.Books;
using Classico.Application.Ports;
using Classico.Infrastructure.Persistence;
using Classico.Infrastructure.Sources.Wikisource;
using Classico.Infrastructure.Time;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder
    .Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter())
    );

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// ⏰ Time
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IClock, SystemClock>();

// 📚 Persistence
builder.Services.AddSingleton<IBookRepository, InMemoryBookRepository>();

// ⛲ Sources
builder
    .Services.AddHttpClient<IBookSource, WikisourceBookSource>(client =>
    {
        client.BaseAddress = new Uri("https://fr.wikisource.org/");
        client.DefaultRequestHeaders.UserAgent.ParseAdd(
            "Classico/0.1 (https://github.com/thibautizard; thibaut.izard@gmail.com)"
        );
    })
    .AddStandardResilienceHandler();

// ❌ Errors
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ClassicoExceptionHandler>();

// 🎯 Use cases
builder.Services.AddScoped<ImportBookFromSource>();
builder.Services.AddScoped<GetBookById>();

// ===============================================

var app = builder.Build();

// ❌
app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
