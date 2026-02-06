using Microsoft.EntityFrameworkCore;
// ВНИМАНИЕ: Если твои папки называются иначе, проверь эти строки:
using CollegeSchedule.Data;
using CollegeSchedule.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Загрузка DotNetEnv (убедись, что пакет установлен через NuGet)
try
{
    DotNetEnv.Env.Load();
}
catch { }

// 2. Сборка строки подключения
var connectionString = $"Host={Environment.GetEnvironmentVariable("DB_HOST")};" +
                       $"Port={Environment.GetEnvironmentVariable("DB_PORT")};" +
                       $"Database={Environment.GetEnvironmentVariable("DB_NAME")};" +
                       $"Username={Environment.GetEnvironmentVariable("DB_USER")};" +
                       $"Password={Environment.GetEnvironmentVariable("DB_PASSWORD")}";

// 3. Регистрация сервисов
// Если ошибка на AppDbContext — проверь, как называется класс в папке Data
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

// Регистрация сервиса (если ошибка здесь — значит нет файла IScheduleService.cs)
builder.Services.AddScoped<IScheduleService, ScheduleService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 4. Настройка Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();