using Microsoft.EntityFrameworkCore;
using MmorpgAuth.Data;
using MmorpgAuthBackend.Services;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Подключение EF Core
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DbConnectionString"))
    .EnableSensitiveDataLogging()   // Показывает значения параметров
    .LogTo(Console.WriteLine, LogLevel.Information));

// 🔹 Подключение сервисов
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddTransient<UsersDataService>();

// 🔹 Добавление контроллеров
builder.Services.AddControllers();

// 🔹 Добавление Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 🔹 Middleware
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage(); // подробные ошибки в dev
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapControllers();

app.Run();

