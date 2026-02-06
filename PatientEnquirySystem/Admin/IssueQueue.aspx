<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="IssueQueue.aspx.cs" Inherits="PatientEnquirySystem.Admin.IssueQueue" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Patient Issues</title>
</head>
<body>
    <form id="form1" runat="server">
        <h2>Open Patient Issues</h2>

        <asp:GridView ID="gvIssues" runat="server" AutoGenerateColumns="false">
    <Columns>
        <asp:BoundField DataField="patient_id" HeaderText="Patient ID" />
        <asp:BoundField DataField="issue_text" HeaderText="Issue" />
        <asp:BoundField DataField="captured_at" HeaderText="Time" />
        <asp:HyperLinkField
            Text="Reply"
            DataNavigateUrlFields="issue_id"
            DataNavigateUrlFormatString="ReplyIssue.aspx?id={0}" />
    </Columns>
</asp:GridView>
    </form>
</body>
</html>
