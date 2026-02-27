<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ThongTinDonHang.aspx.cs" Inherits="DoAnCDIO3.page.ThongTinDonHang" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link href="../Content/ThongTinDonHang.css" rel="stylesheet" />
    <asp:Repeater ID="rptDonHang" runat="server">
        <ItemTemplate>
            <div class="order-box">
                <div class="order-title">Đơn hàng #<%# Eval("MaDH") %>- Ngày đặt: <%# Eval("NgayDat", "{0:dd/MM/yyyy}") %></div>

                <asp:Repeater ID="rptSanPham" runat="server" DataSource='<%# Eval("SanPhamList") %>'>
                    <HeaderTemplate>
                        <table class="order-table">
                            <tr>
                                <th>Tên sản phẩm</th>
                                <th>Số lượng</th>
                                <th>Đơn giá</th>
                                <th>Thành tiền</th>
                            </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td><%# Eval("TenSP") %></td>
                            <td><%# Eval("SoLuong") %></td>
                            <td><%# Eval("DonGia", "{0:N0}") %> đ</td>
                            <td><%# Eval("ThanhTien", "{0:N0}") %> đ</td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </FooterTemplate>
                </asp:Repeater>

                <div class="order-total">
                    Tổng tiền: <span><%# Eval("TongTien", "{0:N0}") %> đ</span>
                    <asp:HyperLink
                        NavigateUrl='<%# "ChiTietDonHang.aspx?MaDH=" + Eval("MaDH") %>'
                        Text="Xem chi tiết"
                        CssClass="detail-link" runat="server" />
                </div>

            </div>
        </ItemTemplate>
    </asp:Repeater>

</asp:Content>
