using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PatientEnquirySystem;


namespace PatientEnquirySystem.Admin
{
    public partial class ReplyIssue : System.Web.UI.Page
    {
        private Guid IssueId;
        protected void Page_Load(object sender, EventArgs e)
        {
            IssueId = Guid.Parse(Request.QueryString["id"]);

            if (!IsPostBack)
            {
                var row = IssueRepository.GetIssueById(IssueId);
                if (row == null)
                {
                    lblIssue.Text = "Issue not found.";
                    btnSend.Enabled = false;
                    return;
                }

                lblIssue.Text = row["issue_text"].ToString();
            }
        }


        protected void btnSend_Click(object sender, EventArgs e)
        {
            IssueService.ReplyToIssue(
                IssueId,
                "doctor_01",
                txtReply.Text
            );

            Response.Redirect("IssueQueue.aspx");
        }
    }
}