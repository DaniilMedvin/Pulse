var builder = WebApplication.CreateBuilder(args);

// Проверки здоровья: пока только «процесс жив», проверка базы добавится в S1.2
builder.Services.AddHealthChecks();

var app = builder.Build();

app.MapHealthChecks("/health");

app.Run();
