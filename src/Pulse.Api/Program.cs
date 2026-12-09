using Microsoft.EntityFrameworkCore;
using Pulse.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// Строка подключения: User Secrets локально, переменная окружения в Docker
var connectionString = builder.Configuration.GetConnectionString("Postgres")
    ?? throw new InvalidOperationException("Нет строки подключения ConnectionStrings:Postgres");

// EF Core на PostgreSQL, имена таблиц и колонок в snake_case
builder.Services.AddDbContext<AppDbContext>(options => options
    .UseNpgsql(connectionString)
    .UseSnakeCaseNamingConvention());

// Проверки здоровья: процесс жив и база отвечает
builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>();

var app = builder.Build();

// Схема базы обновляется при старте, до приёма запросов (D8)
using (var scope = app.Services.CreateScope())
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();

app.MapHealthChecks("/health");

app.Run();
