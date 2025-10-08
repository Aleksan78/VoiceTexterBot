using System;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Telegram.Bot;
using VoiceTexterBot.Controllers;
using VoiceTexterBot.Services;
using VoiceTexterBot.Configuration;

namespace VoiceTexterBot
{
    public class Program
    {
        public static async Task Main()
        {
            Console.OutputEncoding = Encoding.Unicode;

            // Объект, отвечающий за постоянный жизненный цикл приложения
            var host = new HostBuilder()
                .ConfigureServices((hostContext, services) => ConfigureServices(services)) // Задаем конфигурацию
                .UseConsoleLifetime() // Позволяет поддерживать приложение активным в консоли
                .Build(); // Собираем

            Console.WriteLine("Сервис запущен");
            // Запускаем сервис
            await host.RunAsync();
            Console.WriteLine("Сервис остановлен");
        }

        //static void ConfigureServices(IServiceCollection services)
        //{
        //    //var token = "8388822322:AAFYQoyXseLk07tejjxH-Z3FuCCqNCUmrd8";
        //    // Регистрируем объект TelegramBotClient c токеном подключения
        //    services.AddSingleton<ITelegramBotClient>(provider => new TelegramBotClient("8388822322:AAFYQoyXseLk07tejjxH-Z3FuCCqNCUmrd8"));
        //    // Регистрируем постоянно активный сервис бота
        //    services.AddHostedService<Bot>();
        //}

        static AppSettings BuildAppSettings()
        {
            //return new AppSettings()
            //{
            //    BotToken = "8388822322:AAFYQoyXseLk07tejjxH-Z3FuCCqNCUmrd8"
            //};
            return new AppSettings()
            {
                DownloadsFolder = "C:\\Users\\User\\Downloads",
                BotToken = "8388822322:AAFYQoyXseLk07tejjxH-Z3FuCCqNCUmrd8",
                AudioFileName = "audio",
                InputAudioFormat = "ogg",
                OutputAudioFormat = "wav", // Новое поле
                InputAudioBitrate = 48000,

            };
        }
        static void ConfigureServices(IServiceCollection services)
        {
            AppSettings appSettings = BuildAppSettings();
            services.AddSingleton(appSettings);
            services.AddSingleton<IFileHandler, AudioFileHandler>();

            services.AddSingleton<IStorage, MemoryStorage>();
            // Подключаем контроллеры сообщений и кнопок
            services.AddTransient<DefaultMessageController>();
            services.AddTransient<VoiceMessageController>();
            services.AddTransient<TextMessageController>();
            services.AddTransient<InlineKeyboardController>();
            services.AddSingleton<IStorage, MemoryStorage>();

            //services.AddSingleton<ITelegramBotClient>(provider => new TelegramBotClient("8388822322:AAFYQoyXseLk07tejjxH-Z3FuCCqNCUmrd8"));
            //services.AddHostedService<Bot>();
            services.AddSingleton<ITelegramBotClient>(provider => new TelegramBotClient(appSettings.BotToken));
            services.AddHostedService<Bot>();
        }

    }
}