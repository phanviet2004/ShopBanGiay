<%@ Page Title="Giỏ hàng" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="GioHang.aspx.cs" Inherits="DoAnCDIO3.page.GioHang" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <!-- SweetAlert2 -->
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/sweetalert2@11/dist/sweetalert2.min.css" />
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

    <!-- Khi có sản phẩm trong giỏ -->
    <asp:PlaceHolder ID="plcGioHang" runat="server" Visible="false">
        <asp:GridView ID="gvGioHang" runat="server" AutoGenerateColumns="False" CssClass="cart-table" DataKeyNames="MaSP,Gia">
            <Columns>
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:CheckBox ID="chkXoa" runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Hình ảnh">
                    <ItemTemplate>
                        <asp:Image ID="imgSanPham" runat="server" ImageUrl='<%# "~/img/" + Eval("HinhAnh") %>' Width="80px" />
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:BoundField DataField="TenSP" HeaderText="Tên sản phẩm" />
                <asp:BoundField DataField="MauSac" HeaderText="Màu sắc" />
                <asp:BoundField DataField="Size" HeaderText="Size" />

                <asp:TemplateField HeaderText="Số lượng">
                    <ItemTemplate>
                        <asp:TextBox ID="txtSoLuong" runat="server" Text='<%# Eval("SoLuong") %>' Width="40px" CssClass="txt-soluong" />
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:BoundField DataField="Gia" HeaderText="Đơn giá" DataFormatString="{0:N0}" />

                <asp:TemplateField HeaderText="Thành tiền">
                    <ItemTemplate>
                        <%# (Convert.ToDecimal(Eval("Gia")) * Convert.ToInt32(Eval("SoLuong"))).ToString("N0") %>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>

        <div class="cart-actions">
            <asp:Button ID="btnXoaChon" runat="server" Text=" Xóa sản phẩm " CssClass="btn-action btn-delete" OnClick="btnXoaChon_Click" />
            <asp:Button ID="btnCapNhatGioHang" runat="server" Text=" Cập nhật giỏ hàng" CssClass="btn-action btn-update" OnClick="btnCapNhatGioHang_Click" UseSubmitBehavior="false" />
            <asp:Button ID="btnMuaChon" runat="server" Text=" Mua sản phẩm " CssClass="btn-action btn-buy" OnClick="btnMuaChon_Click" />
        </div>
    </asp:PlaceHolder>

    <!-- Khi giỏ hàng trống
    <asp:PlaceHolder ID="plcEmptyCart" runat="server" Visible="false">
        <div class="empty-cart-box">
            <i class="fas fa-shopping-cart"></i>
            <h2>Giỏ hàng của bạn đang trống</h2>
            <p>Hãy thêm sản phẩm vào giỏ hàng để tiếp tục mua sắm.</p>
            <a href="Default.aspx" class="btn-continue">
                <i class="fas fa-arrow-left"></i> Tiếp tục mua sắm
            </a>
        </div>
    </asp:PlaceHolder>
 -->
    <!-- Literal để C# chèn JS thông báo -->
    <asp:Literal ID="ltlScript" runat="server"></asp:Literal>

    <!-- CSS riêng -->
    <link href="../Content/GioHang.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" />
</asp:Content>
