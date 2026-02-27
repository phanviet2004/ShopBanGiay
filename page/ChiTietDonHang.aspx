<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ChiTietDonHang.aspx.cs" Inherits="DoAnCDIO3.page.ChiTietDonHang" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link href="../Content/ChiTietDonHang.css" rel="stylesheet" />

    <div class="order-detail-container">
        <h2 class="order-title">Chi tiết đơn hàng</h2>

       <asp:Label ID="lblTrangThai" runat="server" CssClass="order-status"></asp:Label>

        <asp:GridView ID="gvChiTietDonHang" runat="server" AutoGenerateColumns="False" CssClass="order-table" GridLines="None">
            <Columns>
                <asp:BoundField HeaderText="Tên sản phẩm" DataField="TenSP" />
                <asp:BoundField HeaderText="Số lượng" DataField="SoLuong" />
                <asp:BoundField HeaderText="Đơn giá" DataField="DonGia" DataFormatString="{0:N0} đ" />
                <asp:BoundField HeaderText="Thành tiền" DataField="ThanhTien" DataFormatString="{0:N0} đ" />
            </Columns>
        </asp:GridView>

        <div class="order-total">
            <asp:Label ID="lblTongTien" runat="server" Text="Tổng tiền: 0 đ"></asp:Label>
        </div>

        <div class="order-actions">
            <asp:Button ID="btnQuayLai" runat="server" Text="← Quay lại" CssClass="btn-back" OnClick="btnQuayLai_Click" />
        </div>
    </div>
</asp:Content>
