<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ReplyIssue.aspx.cs" Inherits="PatientEnquirySystem.Admin.ReplyIssue" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <h2>Reply to Issue</h2>

<p><asp:Label ID="lblIssue" runat="server" /></p>

<asp:TextBox ID="txtReply" runat="server"
             TextMode="MultiLine" Rows="5" Width="400px" />

<br /><br />

<asp:Button ID="btnSend" runat="server"
            Text="Send Reply"
            OnClick="btnSend_Click" />
    </form>
</body>
</html>
