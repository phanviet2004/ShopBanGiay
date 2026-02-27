<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ChiTietDonHang.aspx.cs" Inherits="DoAnCDIO3.page.ChiTietDonHang" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link href="../Content/ChiTietDonHang.css" rel="stylesheet" />
    <asp:Label ID="lblThongBao" runat="server" CssClass="text-danger" />

    <h2>Chi tiết đơn hàng</h2>

    <asp:GridView ID="gvChiTietDonHang" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered" GridLines="None">
        <Columns>
            <asp:BoundField HeaderText="Tên sản phẩm" DataField="TenSP" />
            <asp:BoundField HeaderText="Số lượng" DataField="SoLuong" />
            <asp:BoundField HeaderText="Đơn giá" DataField="DonGia" DataFormatString="{0:N0}" />
            <asp:BoundField HeaderText="Thành tiền" DataField="ThanhTien" DataFormatString="{0:N0}" />
        </Columns>
    </asp:GridView>

    <div class="order-total" style="margin-top: 15px; font-weight: bold; font-size: 16px;">
        <asp:Label ID="lblTongTien" runat="server" Text="Tổng tiền đơn hàng: 0 đ" />
    </div>

    <div style="margin-top: 20px;">
        <asp:Button ID="btnQuayLai" runat="server" Text="Quay lại" CssClass="btn btn-secondary" OnClick="btnQuayLai_Click" />
    </div>
</asp:Content>
