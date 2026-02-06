using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PatientEnquirySystem;




namespace PatientEnquirySystem.Admin
{
    public partial class IssueQueue : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                gvIssues.DataSource = IssueRepository.GetOpenIssues();
                gvIssues.DataBind();
            }
        }
    }
}