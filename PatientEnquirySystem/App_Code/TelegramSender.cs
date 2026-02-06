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
            var token = ConfigurationManager.AppSettings["TelegramBotToken"];
            var adapter = new TelegramAdapter(token);
            adapter.Send(chatId, message);
        }
    }
}