<%@ Page Title="Đăng ký tài khoản" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DangKi.aspx.cs" Inherits="DoAnCDIO3.Content.DangKi" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="login-wrapper">
        <h2>Đăng ký tài khoản</h2>

        <!-- Form nhập thông tin -->
        <asp:Panel ID="pnlRegister" runat="server" CssClass="login-form" DefaultButton="btnRegister">
            <asp:TextBox ID="txtHoTen" runat="server" CssClass="input-field" Placeholder="Họ và tên" />
            <asp:TextBox ID="txtEmail" runat="server" CssClass="input-field" Placeholder="Email" TextMode="Email" />
            <asp:TextBox ID="txtPassword" runat="server" CssClass="input-field" Placeholder="Mật khẩu" TextMode="Password" />
            <asp:Button ID="btnRegister" runat="server" CssClass="btn-primary" Text="Đăng ký"
                OnClick="btnRegister_Click" />
            
            <p class="signup-prompt">
                Đã có tài khoản? 
                <asp:LinkButton ID="lnkLogin" runat="server" CssClass="link-text" OnClick="lnkLogin_Click">Đăng nhập ngay</asp:LinkButton>
            </p>
        </asp:Panel>

        <!-- Form nhập mã OTP -->
        <asp:Panel ID="pnlOTP" runat="server" CssClass="login-form" Visible="false" DefaultButton="btnConfirmOTP">
            <p>Một mã xác thực đã được gửi về <strong><asp:Label ID="lblEmail" runat="server" /></strong></p>
            <asp:TextBox ID="txtOTP" runat="server" CssClass="input-field" Placeholder="Nhập mã 6 số" MaxLength="6" />
            <asp:Button ID="btnConfirmOTP" runat="server" CssClass="btn-primary" Text="Xác nhận" OnClick="btnConfirmOTP_Click" />
            <p class="signup-prompt">
                Không nhận được mã? 
                <asp:LinkButton ID="lnkResend" runat="server" CssClass="link-text" OnClick="lnkResend_Click">Gửi lại</asp:LinkButton>
            </p>
        </asp:Panel>

        <link href="../Content/DangKi.css" rel="stylesheet" />
    </div>
</asp:Content>
