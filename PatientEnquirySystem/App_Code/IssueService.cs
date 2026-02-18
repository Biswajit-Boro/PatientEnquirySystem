using System;
using System.Configuration;
using System.Data.SqlClient;
using PatientEnquirySystem.infrastructure.channels.telegram;

namespace PatientEnquirySystem
{
    public static class IssueService
    {
        public static void ReplyToIssue(Guid issueId, string staffId, string replyText)
        {
            // 1. Persist staff reply (append-only)
            StaffReplyRepository.AddReply(issueId, staffId, replyText);

            // 2. Log workflow status (append-only)
            LogStatus(issueId, "REPLIED", staffId);

            // 3. Resolve routing info
            var routing = GetRoutingInfo(issueId);

            // 4. Send reply via Telegram (transport only)
            SendToTelegram(routing.ConversationId, replyText);

            // 5. Log delivery attempt
            LogDeliveryAttempt(routing.ReplyId, routing.ConversationId);
        }

        // -------------------- helpers --------------------

        private static void LogStatus(Guid issueId, string status, string actor)
        {
            using (var con = Db.GetConnection())
            {
                con.Open();

                var cmd = new SqlCommand(@"
                    INSERT INTO issue_status_log
                    VALUES (@id, @issue, @status, @actor, SYSDATETIME())
                ", con);

                cmd.Parameters.AddWithValue("@id", Guid.NewGuid());
                cmd.Parameters.AddWithValue("@issue", issueId);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@actor", actor);

                cmd.ExecuteNonQuery();
            }
        }

        private static ReplyRoutingInfo GetRoutingInfo(Guid issueId)
        {
            using (var con = Db.GetConnection())
            {
                con.Open();

                var cmd = new SqlCommand(@"
            SELECT TOP 1
                i.conversation_id,
                sr.reply_id
            FROM issues i
            JOIN staff_replies sr ON sr.issue_id = i.issue_id
            WHERE i.issue_id = @id
        ", con);

                cmd.Parameters.AddWithValue("@id", issueId);

                using (var rdr = cmd.ExecuteReader())
                {
                    if (!rdr.Read())
                        throw new InvalidOperationException("Routing info not found.");

                    return new ReplyRoutingInfo
                    {
                        ConversationId = rdr["conversation_id"].ToString(),
                        ReplyId = (Guid)rdr["reply_id"]
                    };
                }
            }
        }


        private static void SendToTelegram(string conversationId, string message)
        {
            var token = AppSettings.TelegramBotToken();
            if (string.IsNullOrWhiteSpace(token))
                throw new InvalidOperationException("Telegram bot token is not configured.");

            var adapter = new TelegramAdapter(token);
            adapter.Send(conversationId, message);
        }


        private static void LogDeliveryAttempt(Guid replyId, string conversationId)
        {
            using (var con = Db.GetConnection())
            {
                con.Open();

                var cmd = new SqlCommand(@"
                    INSERT INTO delivery_attempts
                    VALUES (@id, @reply, 'TELEGRAM', @conv, 1, 'SUCCESS', SYSDATETIME(), NULL)
                ", con);

                cmd.Parameters.AddWithValue("@id", Guid.NewGuid());
                cmd.Parameters.AddWithValue("@reply", replyId);
                cmd.Parameters.AddWithValue("@conv", conversationId);

                cmd.ExecuteNonQuery();
            }
        }
    }
}
