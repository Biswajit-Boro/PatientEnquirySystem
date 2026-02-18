using System;
using System.Configuration;

namespace PatientEnquirySystem
{
    public static class AppSettings
    {
        public static string TelegramBotToken()
        {
            var envToken = Environment.GetEnvironmentVariable("TELEGRAM_BOT_TOKEN");
            if (!string.IsNullOrWhiteSpace(envToken))
                return envToken;

            return ConfigurationManager.AppSettings["TelegramBotToken"];
        }
    }
}
