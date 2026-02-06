using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;

namespace PatientEnquirySystem
{
    public static class StaffReplyRepository
    {
        public static void AddReply(Guid issueId, string staffId, string replyText)
        {
            using (var con = Db.GetConnection())
            {
                con.Open();

                var cmd = new SqlCommand(@"
                INSERT INTO staff_replies
                VALUES (@rid, @iid, @sid, @text, SYSDATETIME())
            ", con);

                cmd.Parameters.AddWithValue("@rid", Guid.NewGuid());
                cmd.Parameters.AddWithValue("@iid", issueId);
                cmd.Parameters.AddWithValue("@sid", staffId);
                cmd.Parameters.AddWithValue("@text", replyText);

                cmd.ExecuteNonQuery();
            }
        }
    }
}