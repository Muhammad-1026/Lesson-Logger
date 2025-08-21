using Microsoft.Extensions.Logging;
using Serilog;
using ILogger = Microsoft.Extensions.Logging.ILogger;

Log.Logger = new LoggerConfiguration()
          .WriteTo.File(
              "logs/log-.txt",                             // log папкаси, файл номи
              rollingInterval: RollingInterval.Minute,     // ҳар дақиқа янги файл
              fileSizeLimitBytes: 2048,                    // файл лимити (2 KB мисол учун)
              rollOnFileSizeLimit: true,                   // лимитга етса, янги файл яратади
              retainedFileCountLimit: 5                    // эски файлларни 5 тагача сақлайди
          )
          .CreateLogger();

using var loggerFactory = LoggerFactory.Create(builder =>
{
    builder.AddSerilog();
});

ILogger logger = loggerFactory.CreateLogger<Program>();

logger.LogInformation("Программа работает!");

Console.Write("Введите A: ");
string? inputA = Console.ReadLine();

Console.Write("Введите B: ");
string? inputB = Console.ReadLine();

try
{
    int a = int.Parse(inputA!);
    int b = int.Parse(inputB!);

    long result = a + b;
    logger.LogInformation($"Пользователь ввел {a} и {b}, результат{result}");

    Console.WriteLine($"Сумма: {result}");
}
catch (Exception ex)
{
    logger.LogError(ex, $"Пользователь ввел недопустимое значение: A={inputA}, B={inputB}");
}