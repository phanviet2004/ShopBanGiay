<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Chat.aspx.cs" Inherits="DoAnCDIO3.page.Chat" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Chat</title>
    <link href="../Content/chat.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" />

        <div id="chat-bubble">
            <div id="chat-header">
                💬 Chat 
                <asp:Label ID="lblNotify" runat="server" CssClass="notify-badge" Visible="false">●</asp:Label>
            </div>

            <div id="chat-box" style="display:none;">
                <!-- wrapper để scroll -->
                <div id="Div1" runat="server" class="chat-messages">
                    <asp:Literal ID="litMessages" runat="server" />
                </div>

                <div id="chat-input-area">
                    <asp:TextBox ID="txtMessage" runat="server" CssClass="chat-input" placeholder="Nhập tin nhắn..."></asp:TextBox>
                    <asp:Button ID="btnSend" runat="server" Text="Gửi" CssClass="chat-btn" OnClick="btnSend_Click" />
                </div>
            </div>
        </div>

        <asp:UpdatePanel ID="upChat" runat="server">
            <ContentTemplate>
                <asp:Timer ID="tmrRefresh" runat="server" Interval="5000" OnTick="tmrRefresh_Tick" />
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="tmrRefresh" EventName="Tick" />
            </Triggers>
        </asp:UpdatePanel>

    </form>
    <script src="../Scripts/chat.js"></script>
</body>
</html>
