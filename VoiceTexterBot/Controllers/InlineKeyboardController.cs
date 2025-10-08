using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using VoiceTexterBot.Services;

namespace VoiceTexterBot.Controllers
{
    public class InlineKeyboardController
    {
        private readonly IStorage _memoryStorage;//сохранение данных

        private readonly ITelegramBotClient _telegramClient;

        public InlineKeyboardController(ITelegramBotClient telegramBotClient, IStorage memoryStorage)
        {
            _telegramClient = telegramBotClient;
            _memoryStorage = memoryStorage;//сохранение данных
        }
        //public async Task Handle(CallbackQuery? callbackQuery, CancellationToken ct)
        //{
        //    Console.WriteLine($"Контроллер {GetType().Name} обнаружил нажатие на кнопку");

        //    await _telegramClient.SendMessage(callbackQuery.From.Id, $"Обнаружено нажатие на кнопку", cancellationToken: ct);
        //}

        public async Task Handle(CallbackQuery? callbackQuery, CancellationToken ct)
        {
            if (callbackQuery?.Data == null)
                return;

            // Обновление пользовательской сессии новыми данными
            _memoryStorage.GetSession(callbackQuery.From.Id).LanguageCode = callbackQuery.Data;

            // Генерим информационное сообщение
            string languageText = callbackQuery.Data switch
            {
                "ru" => " Русский",
                "en" => " Английский",
                "fr" => " Французский",
                _ => String.Empty
            };

            //Console.WriteLine($"Контроллер {GetType().Name} получил сообщение");
            //await _telegramClient.SendMessage(callbackQuery.From.Id, $"Обнаружено нажатие на кнопку {callbackQuery.Data}", cancellationToken: ct);
            // Отправляем в ответ уведомление о выборе
            await _telegramClient.SendMessage(callbackQuery.From.Id,
                $"<b>Язык аудио - {languageText}.{Environment.NewLine}</b>" +
                $"{Environment.NewLine}Можно поменять в главном меню.", cancellationToken: ct, parseMode: ParseMode.Html);
        }
    }
}
