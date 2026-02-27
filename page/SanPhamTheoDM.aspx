<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SanPhamTheoDM.aspx.cs" Inherits="DoAnCDIO3.page.SanPhamTheoDM" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css">
    <div>
        <h1>Sản Phẩm Theo Danh Mục</h1>
    </div>

    <div class="shop-container">
        <asp:DataList ID="DataList1" runat="server" 
            RepeatColumns="4" 
            RepeatDirection="Horizontal"
            RepeatLayout="Flow" 
            CssClass="shop-grid">
            <ItemTemplate>
                <div class="shop-card">
                    
                    <asp:ImageButton CssClass="shop-card__image" ID="Image2" runat="server"
                        ImageUrl='<%# "~/img/" + Eval("HinhAnh") %>' 
                        CommandArgument='<%# Eval("MaSP") %>' 
                        OnCommand="Image_Command"/>

                    <asp:Label ID="lblTenHang" runat="server"
                        Text='<%# Eval("TenSP") %>' CssClass="shop-card__name" />

                    <asp:Label ID="lblDonGia" runat="server"
                        Text='<%# String.Format("{0:N0} VNĐ", Eval("Gia")) %>' 
                        CssClass="shop-card__price" />

                    <div class="shop-card__qty"> 
                        Số lượng:
                        <button type="button" class="qty-btn" onclick="decreaseQty(this)">-</button>
                        <asp:TextBox ID="txtSoLuong" runat="server" Text="1" CssClass="shop-card__input" />
                        <button type="button" class="qty-btn" onclick="increaseQty(this)">+</button>
                    </div>

                    <asp:LinkButton ID="btnThemVaoGio" runat="server" 
                        CssClass="shop-card__add-button" 
                        CommandArgument='<%# Eval("MaSP") %>' 
                        CommandName="ThemVaoGio" 
                        OnCommand="ThemVaoGio_Command">
                        <i class="fas fa-cart-plus"></i> Thêm vào giỏ
                    </asp:LinkButton>
                </div>
            </ItemTemplate>
        </asp:DataList>
        <script src="../Scripts/DSSanPham.js"></script>
        <link href="../Content/SanPhamTheoDanhMuc.css" rel="stylesheet" />
    </div>
</asp:Content>
