using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using PatientEnquirySystem.infrastructure.channels.telegram;

namespace PatientEnquirySystem
{
    public static class TelegramSender
    {
        public static void Send(string chatId, string message)
        {
            var token = AppSettings.TelegramBotToken();
            if (string.IsNullOrWhiteSpace(token))
                throw new System.InvalidOperationException("Telegram bot token is not configured.");

            var adapter = new TelegramAdapter(token);
            adapter.Send(chatId, message);
        }
    }
}
