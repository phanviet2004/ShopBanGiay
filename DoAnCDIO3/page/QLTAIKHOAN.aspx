<%@ Page Title="" Language="C#" MasterPageFile="~/admin.Master" AutoEventWireup="true" CodeBehind="QLTAIKHOAN.aspx.cs" Inherits="DoAnCDIO3.page.QLTAIKHOAN" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Quản lý tài khoản</h2>
    <asp:Label ID="lblThongBao" runat="server" ForeColor="Red" />

    <div class="row mb-3">
        <div class="col-md-3">
            <label>Tên đăng nhập:</label>
            <asp:TextBox ID="txtTenDN" runat="server" CssClass="form-control" />
        </div>
        <div class="col-md-3">
            <label>Họ tên:</label>
            <asp:TextBox ID="txtHoTen" runat="server" CssClass="form-control" />
        </div>
        <div class="col-md-3">
            <label>Số điện thoại:</label>
            <asp:TextBox ID="txtSDT" runat="server" CssClass="form-control" />
        </div>
        <div class="col-md-3">
            <label>Quyền:</label>
            <asp:DropDownList ID="ddlQuyen" runat="server" CssClass="form-control">
                <asp:ListItem Text="Người dùng" Value="User" />
                <asp:ListItem Text="Quản trị" Value="Admin" />
            </asp:DropDownList>
        </div>
    </div>

    <div class="mb-3">
        <asp:Button ID="btnThem" runat="server" Text="Thêm" CssClass="btn btn-primary" />
        <asp:Button ID="btnCapNhat" runat="server" Text="Cập nhật" CssClass="btn btn-success" Visible="false" />
        <asp:Button ID="btnHuy" runat="server" Text="Hủy" CssClass="btn btn-secondary" Visible="false" />
    </div>

    <asp:GridView ID="gvTaiKhoan" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered">
        <Columns>
            <asp:BoundField DataField="MaND" HeaderText="ID" />
            <asp:BoundField DataField="TenDangNhap" HeaderText="Tên đăng nhập" />
            <asp:BoundField DataField="HoTen" HeaderText="Họ tên" />
            <asp:BoundField DataField="SoDienThoai" HeaderText="SĐT" />
            <asp:BoundField DataField="Quyen" HeaderText="Quyền" />
            <asp:TemplateField HeaderText="Hành động">
                <ItemTemplate>
                    <asp:Button runat="server" Text="Sửa" CommandName="Sua" CommandArgument='<%# Eval("MaND") %>' CssClass="btn btn-warning btn-sm" />
                    <asp:Button runat="server" Text="Xóa" CommandName="Xoa" CommandArgument='<%# Eval("MaND") %>' CssClass="btn btn-danger btn-sm" OnClientClick="return confirm('Bạn có chắc chắn muốn xóa?');" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
