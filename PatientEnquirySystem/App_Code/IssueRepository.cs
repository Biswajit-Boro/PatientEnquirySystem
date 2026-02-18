using System;
using System.Data;
using System.Data.SqlClient;

namespace PatientEnquirySystem
{
    public static class IssueRepository
    {
        // =========================
        // EXISTING METHODS (UNCHANGED)
        // =========================

        public static DataTable GetOpenIssues()
        {
            using (var con = Db.GetConnection())
            using (var cmd = new SqlCommand(@"
                SELECT i.issue_id, i.patient_id, i.issue_text, i.captured_at
                FROM issues i
                WHERE NOT EXISTS (
                    SELECT 1 FROM staff_replies sr
                    WHERE sr.issue_id = i.issue_id
                )
                ORDER BY i.captured_at
            ", con))
            using (var da = new SqlDataAdapter(cmd))
            {
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataRow GetIssueById(Guid issueId)
        {
            using (var con = Db.GetConnection())
            using (var cmd = new SqlCommand(@"
        SELECT * FROM issues WHERE issue_id = @id
    ", con))
            {
                cmd.Parameters.AddWithValue("@id", issueId);
                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count == 0)
                    return null;

                return dt.Rows[0];
            }
        }


        // =========================
        // NEW METHODS (FOR TELEGRAM FSM)
        // =========================

        /// <summary>
        /// Returns an open issue (no staff reply yet) for a Telegram conversation.
        /// Returns null if none exists.
        /// </summary>
        public static OpenIssueContext GetOpenIssueByConversation(string conversationId)
        {
            using (var con = Db.GetConnection())
            {
                con.Open();

                var cmd = new SqlCommand(@"
                    SELECT TOP 1 i.issue_id, i.patient_id
                    FROM issues i
                    WHERE i.conversation_id = @conv
                      AND NOT EXISTS (
                          SELECT 1 FROM staff_replies sr
                          WHERE sr.issue_id = i.issue_id
                      )
                    ORDER BY i.captured_at DESC
                ", con);

                cmd.Parameters.AddWithValue("@conv", conversationId);

                using (var rdr = cmd.ExecuteReader())
                {
                    if (!rdr.Read())
                        return null;

                    return new OpenIssueContext
                    {
                        IssueId = (Guid)rdr["issue_id"],
                        PatientId = rdr["patient_id"].ToString()
                    };
                }
            }
        }

        /// <summary>
        /// Creates a new issue record after Patient ID is accepted.
        /// Issue text is intentionally empty at this stage.
        /// </summary>
        public static void CreatePendingIssue(
            string patientId,
            string channel,
            string conversationId)
        {
            using (var con = Db.GetConnection())
            {
                con.Open();

                var issueId = Guid.NewGuid();

                var cmd = new SqlCommand(@"
                    INSERT INTO issues (
                        issue_id,
                        patient_id,
                        issue_text,
                        channel,
                        conversation_id,
                        captured_at
                    )
                    VALUES (
                        @iid,
                        @pid,
                        '',
                        @channel,
                        @conv,
                        SYSDATETIME()
                    )
                ", con);

                cmd.Parameters.AddWithValue("@iid", issueId);
                cmd.Parameters.AddWithValue("@pid", patientId);
                cmd.Parameters.AddWithValue("@channel", channel);
                cmd.Parameters.AddWithValue("@conv", conversationId);

                cmd.ExecuteNonQuery();

                // Initial workflow status (append-only)
                var statusCmd = new SqlCommand(@"
                    INSERT INTO issue_status_log
                    VALUES (@id, @issue, 'NEW', 'system', SYSDATETIME())
                ", con);

                statusCmd.Parameters.AddWithValue("@id", Guid.NewGuid());
                statusCmd.Parameters.AddWithValue("@issue", issueId);

                statusCmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Finalises the issue by writing the issue text exactly once.
        /// </summary>
        public static void FinalizeIssue(Guid issueId, string issueText)
        {
            using (var con = Db.GetConnection())
            {
                con.Open();

                // Write issue text ONCE
                var cmd = new SqlCommand(@"
                    UPDATE issues
                    SET issue_text = @text
                    WHERE issue_id = @id
                      AND issue_text = ''
                ", con);

                cmd.Parameters.AddWithValue("@id", issueId);
                cmd.Parameters.AddWithValue("@text", issueText);

                var rows = cmd.ExecuteNonQuery();

                if (rows != 1)
                    throw new InvalidOperationException(
                        "Issue already finalised or does not exist."
                    );
            }
        }
    }

    // =========================
    // SUPPORT TYPE (IN SAME FILE)
    // =========================

    public sealed class OpenIssueContext
    {
        public Guid IssueId { get; set; }
        public string PatientId { get; set; }
    }
}
