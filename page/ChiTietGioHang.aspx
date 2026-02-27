<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ChiTietGioHang.aspx.cs" Inherits="DoAnCDIO3.page.ChiTietGioHang" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <asp:GridView ID="gvGioHang" runat="server" AutoGenerateColumns="False" CssClass="cart-table" >
    <Columns>
        <asp:TemplateField>
            <ItemTemplate>
                <asp:CheckBox ID="chkXoa" runat="server" />
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Hình ảnh">
            <ItemTemplate>
                <img src='<%# Eval("HinhAnh", "~/img/{0}") %>' class="cart-img" />
            </ItemTemplate>
        </asp:TemplateField>

        <asp:BoundField DataField="TenSP" HeaderText="Tên sản phẩm" />
        <asp:BoundField DataField="MauSac" HeaderText="Màu sắc" />

        <asp:TemplateField HeaderText="Số lượng">
            <ItemTemplate>
                <asp:TextBox ID="txtSoLuong" runat="server" CssClass="qty-box" Text='<%# Eval("SoLuong") %>' />
            </ItemTemplate>
        </asp:TemplateField>

        <asp:BoundField DataField="DonGia" HeaderText="Đơn giá" DataFormatString="{0:N0}" />
        
        <asp:TemplateField HeaderText="Thành tiền">
            <ItemTemplate>
                <%# Convert.ToInt32(Eval("SoLuong")) * Convert.ToDouble(Eval("DonGia")) %>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField>
            <ItemTemplate>
                <asp:LinkButton ID="btnCapNhat" runat="server" CommandName="CapNhat" CommandArgument='<%# Eval("MaSP") %>' Text="Cập nhật" CssClass="btn-update" />
                <asp:LinkButton ID="btnXoa" runat="server" CommandName="Xoa" CommandArgument='<%# Eval("MaSP") %>' Text="Xóa" CssClass="btn-delete" />
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
</asp:GridView>

</asp:Content>
