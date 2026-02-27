<%@ Page Title="Quản lý Danh mục" Language="C#" MasterPageFile="~/admin.Master" AutoEventWireup="true" CodeBehind="QLDANHMUC.aspx.cs" Inherits="DoAnCDIO3.page.QLDANHMUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Quản lý Danh mục</h2>

    <asp:Label ID="lblThongBao" runat="server" ForeColor="Red" />

    <asp:Panel runat="server" CssClass="mb-3">
        <div class="form-group">
            <label>Mã danh mục:</label>
            <asp:TextBox ID="txtMaDM" runat="server" CssClass="form-control" />
        </div>
        <div class="form-group mt-2">
            <label>Tên danh mục:</label>
            <asp:TextBox ID="txtTenDM" runat="server" CssClass="form-control" />
        </div>
        <div class="form-group mt-2">
            <label>Hình ảnh:</label>
            <asp:FileUpload ID="fuHinhAnh" runat="server" CssClass="form-control" />
        </div>
        <div class="mt-3">
            <asp:Button ID="btnThem" runat="server" Text="Thêm" CssClass="btn btn-primary"  />
            <asp:Button ID="btnCapNhat" runat="server" Text="Cập nhật" CssClass="btn btn-success" Visible="false" />
            <asp:Button ID="btnHuy" runat="server" Text="Hủy" CssClass="btn btn-secondary" Visible="false"  />
        </div>
    </asp:Panel>

    <asp:GridView ID="gvDanhMuc" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered" >
        <Columns>
            <asp:BoundField DataField="MaDM" HeaderText="Mã danh mục" />
            <asp:BoundField DataField="TenDM" HeaderText="Tên danh mục" />
            <asp:ImageField DataImageUrlField="HinhAnh" HeaderText="Hình ảnh" ControlStyle-Height="60px" ControlStyle-Width="60px" />
            <asp:TemplateField HeaderText="Hành động">
                <ItemTemplate>
                    <asp:Button runat="server" Text="Sửa" CommandName="Sua" CommandArgument='<%# Eval("MaDM") %>' CssClass="btn btn-warning btn-sm" />
                    <asp:Button runat="server" Text="Xóa" CommandName="Xoa" CommandArgument='<%# Eval("MaDM") %>' CssClass="btn btn-danger btn-sm" OnClientClick="return confirm('Bạn có chắc muốn xóa?');" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
