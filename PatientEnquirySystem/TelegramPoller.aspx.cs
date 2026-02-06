using System;
using System.Net;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Configuration;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using PatientEnquirySystem;

namespace PatientEnquirySystem
{
    public partial class TelegramPoller : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            PollTelegram();
            Response.Write("Polling complete");
        }
        private void PollTelegram()
        {
            var token = ConfigurationManager.AppSettings["TelegramBotToken"];
            var offset = GetLastUpdateId() + 1;

            var url = $"https://api.telegram.org/bot{token}/getUpdates?offset={offset}";

            string json;
            using (var client = new WebClient())
            {
                json = client.DownloadString(url);
            }

            // VERY simple parsing (safe enough for demo)
            var matches = Regex.Matches(
                json,
                "\"update_id\":(\\d+).*?\"chat\":\\{.*?\"id\":(\\d+).*?\"text\":\"(.*?)\"",
                RegexOptions.Singleline
            );

            foreach (Match m in matches)
            {
                var updateId = long.Parse(m.Groups[1].Value);
                var chatId = m.Groups[2].Value;
                var text = HttpUtility.HtmlDecode(m.Groups[3].Value);

                // IMPORTANT: save offset FIRST
                SaveLastUpdateId(updateId);

                // Then process safely
                HandleMessage(chatId, text);
            }
        }


        private void HandleMessage(string chatId, string text)
        {
            // Ensure App_Data exists (defensive, safe)
            var dir = Server.MapPath("~/App_Data");
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            // Log raw inbound message (transport-level, non-clinical)
            File.AppendAllText(
                Path.Combine(dir, "polling.log"),
                $"[{DateTime.Now}] {chatId}: {text}\n"
            );

            // Hand off to conversation coordinator (FSM + DB)
            ConversationCoordinator.HandleTelegramMessage(
                chatId,
                text
            );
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
                return (long)cmd.ExecuteScalar();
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