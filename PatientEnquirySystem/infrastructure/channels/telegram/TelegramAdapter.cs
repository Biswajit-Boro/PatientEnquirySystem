using System.Net;
using System.Text;

namespace PatientEnquirySystem.infrastructure.channels.telegram
{
    public class TelegramAdapter
    {
        private readonly string _botToken;

        public TelegramAdapter(string botToken)
        {
            _botToken = botToken;
        }

        public void Send(string chatId, string message)
        {
            var url = $"https://api.telegram.org/bot{_botToken}/sendMessage";

            var json =
                "{ \"chat_id\": \"" + chatId + "\", " +
                "\"text\": \"" + Escape(message) + "\" }";

            using (var client = new WebClient())
            {
                client.Headers.Add("Content-Type", "application/json");
                client.UploadString(url, json);
            }
        }

        private string Escape(string text)
        {
            return text
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"");
        }
    }
}
