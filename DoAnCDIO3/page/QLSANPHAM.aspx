<%@ Page Title="" Language="C#" MasterPageFile="~/admin.Master" AutoEventWireup="true" CodeBehind="QLSANPHAM.aspx.cs" Inherits="DoAnCDIO3.page.QLSANPHAM" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Quản Lý Sản Phẩm</h2>

    <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="text-danger" />

    <table class="table table-bordered">
        <tr>
            <td>Tên sản phẩm</td>
            <td><asp:TextBox ID="txtTenSP" runat="server" CssClass="form-control" /></td>
        </tr>
        <tr>
            <td>Danh mục</td>
            <td>
                <asp:DropDownList ID="ddlDanhMuc" runat="server" CssClass="form-control" />
            </td>
        </tr>
        <tr>
            <td>Mô tả</td>
            <td><asp:TextBox ID="txtMoTa" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" /></td>
        </tr>
        <tr>
            <td>Giá</td>
            <td><asp:TextBox ID="txtGia" runat="server" CssClass="form-control" /></td>
        </tr>
        <tr>
            <td>Số lượng</td>
            <td><asp:TextBox ID="txtSoLuong" runat="server" CssClass="form-control" /></td>
        </tr>
        <tr>
            <td>Size</td>
            <td><asp:TextBox ID="txtSize" runat="server" CssClass="form-control" /></td>
        </tr>
        <tr>
            <td>Màu sắc</td>
            <td><asp:TextBox ID="txtMauSac" runat="server" CssClass="form-control" /></td>
        </tr>
        <tr>
            <td>Hình ảnh</td>
            <td><asp:FileUpload ID="fuHinhAnh" runat="server" /></td>
        </tr>
        <tr>
            <td colspan="2" class="text-center">
                <asp:Button ID="btnThem" runat="server" Text="Thêm" CssClass="btn btn-success" />
                <asp:Button ID="btnSua" runat="server" Text="Sửa" CssClass="btn btn-warning"  />
                <asp:Button ID="btnXoa" runat="server" Text="Xóa" CssClass="btn btn-danger"  />
                <asp:HiddenField ID="hdMaSP" runat="server" />
            </td>
        </tr>
    </table>

    <asp:GridView ID="gvSanPham" runat="server" AutoGenerateColumns="False" CssClass="table table-striped">
        <Columns>
            <asp:CommandField ShowSelectButton="True" SelectText="Chọn" />
            <asp:BoundField DataField="MaSP" HeaderText="Mã SP" />
            <asp:BoundField DataField="TenSP" HeaderText="Tên SP" />
            <asp:BoundField DataField="TenDM" HeaderText="Danh mục" />
            <asp:BoundField DataField="MoTa" HeaderText="Mô tả" />
            <asp:BoundField DataField="Gia" HeaderText="Giá" DataFormatString="{0:N0}" />
            <asp:BoundField DataField="SoLuong" HeaderText="Số lượng" />
            <asp:BoundField DataField="Size" HeaderText="Size" />
            <asp:BoundField DataField="MauSac" HeaderText="Màu sắc" />
            <asp:ImageField DataImageUrlField="HinhAnh" HeaderText="Hình ảnh" ControlStyle-Width="80px" />
        </Columns>
    </asp:GridView>
</asp:Content>
