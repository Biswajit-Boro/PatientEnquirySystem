using System;
using System.Net;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using PatientEnquirySystem;

namespace PatientEnquirySystem
{
    public partial class TelegramPoller : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                AppLogger.Info("Poller", "Polling started.");
                PollTelegram();
                AppLogger.Info("Poller", "Polling complete.");
                Response.Write("Polling complete");
            }
            catch (Exception ex)
            {
                AppLogger.Error("Poller", "Polling failed.", ex);
                Response.StatusCode = 500;
                Response.Write("Polling failed");
            }
        }

        private void PollTelegram()
        {
            var token = AppSettings.TelegramBotToken();
            if (string.IsNullOrWhiteSpace(token))
                throw new InvalidOperationException("Telegram bot token is not configured.");

            var offset = GetLastUpdateId() + 1;
            var url = $"https://api.telegram.org/bot{token}/getUpdates?offset={offset}";

            string json;
            using (var client = new WebClient())
            {
                json = client.DownloadString(url);
            }

            var matches = Regex.Matches(
                json,
                "\"update_id\":(\\d+).*?\"chat\":\\{.*?\"id\":(\\d+).*?\"text\":\"(.*?)\"",
                RegexOptions.Singleline
            );

            AppLogger.Info("Poller", $"Fetched updates count={matches.Count}, offset={offset}");

            foreach (Match m in matches)
            {
                var updateId = long.Parse(m.Groups[1].Value);
                var chatId = m.Groups[2].Value;
                var text = HttpUtility.HtmlDecode(m.Groups[3].Value);

                SaveLastUpdateId(updateId);
                AppLogger.Info("Poller", $"Processing update_id={updateId}, chat_id={chatId}");

                HandleMessage(chatId, text);
            }
        }

        private void HandleMessage(string chatId, string text)
        {
            var dir = Server.MapPath("~/App_Data");
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            File.AppendAllText(
                Path.Combine(dir, "polling.log"),
                $"[{DateTime.Now}] {chatId}: {text}\n"
            );

            ConversationCoordinator.HandleTelegramMessage(chatId, text);
        }

        private long GetLastUpdateId()
        {
            using (var con = Db.GetConnection())
            {
                con.Open();
                var cmd = new SqlCommand(
                    "SELECT last_update_id FROM telegram_polling_state WHERE id = 1",
                    con
                );

                var result = cmd.ExecuteScalar();
                if (result == null || result == DBNull.Value)
                    return 0;

                return Convert.ToInt64(result);
            }
        }

        private void SaveLastUpdateId(long updateId)
        {
            using (var con = Db.GetConnection())
            {
                con.Open();
                var cmd = new SqlCommand(
                    "UPDATE telegram_polling_state SET last_update_id = @id WHERE id = 1",
                    con
                );
                cmd.Parameters.AddWithValue("@id", updateId);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
