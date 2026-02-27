<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DangNhap.aspx.cs" Inherits="DoAnCDIO3.page.DangNhap" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="login-wrapper">
        <h2>Đăng nhập</h2>
        <asp:Panel runat="server" CssClass="login-form" DefaultButton="btnLogin">
           
            <asp:TextBox ID="txtEmail" runat="server" CssClass="input-field" Placeholder="Email" TextMode="Email" />

            
            <asp:TextBox ID="txtPassword" runat="server" CssClass="input-field" Placeholder="Mật khẩu" TextMode="Password" />

            
            <div class="forgot-pass">
                <asp:LinkButton ID="lnkForgot" runat="server" CssClass="link-text" OnClick="lnkForgot_Click">   Quên mật khẩu?  </asp:LinkButton>
            </div>

            
            <asp:Button ID="btnLogin" runat="server" CssClass="btn-primary" Text="Đăng nhập" OnCommand="Auth_Command" CommandName="SignIn" />

            
            <p class="signup-prompt">
                Chưa có tài khoản? 
                <asp:LinkButton ID="lnkRegister" runat="server" CssClass="link-text" OnClick="lnkRegister_Click">  Đăng ký ngay  </asp:LinkButton>
            </p>
        </asp:Panel>
        <link href="../Content/DangNhap.css" rel="stylesheet" />
        
    </div>
</asp:Content>



