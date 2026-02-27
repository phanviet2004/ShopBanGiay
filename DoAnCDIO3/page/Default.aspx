<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="DoAnCDIO3._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">


    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css">



    <div>
        <div class="slide-show">
            <div class="list-images">
                <img src="../img/poster6.jpg" />
                <img src="../img/poster7.jpg" />
                <img src="../img/poster8.jpg" />
                <img src="../img/poster9.jpg" />
            </div>
            <div class="index-images">
                <div class="index-item index-item-3"></div>
            </div>
            

        </div>
        <link href="../Content/Default.css" rel="stylesheet" />
        <script src="../Scripts/slideShow.js"></script>
    </div>



    <div class="product-carousel" id="carouselContainer">
        <div class="carousel-btn carousel-btn-left" onclick="slideLeft()">&#10094;</div>
        <div class="carousel-btn carousel-btn-right" onclick="slideRight()">&#10095;</div>

        <div class="carousel-window">
            <div class="carousel-track" id="productSlider">
                <asp:DataList ID="DataList1" runat="server" RepeatColumns="0" RepeatDirection="Horizontal">
                    <ItemTemplate>
                        <div class="carousel-item">
                            <div class="img">
                                <asp:ImageButton ID="ImageButton" runat="server" ImageUrl='<%# "../img/" + Eval("hinh") %>' CommandArgument='<%# Eval("MaDM") %>' OnCommand="Command1" />
                            </div>
                            <div>
                                <asp:LinkButton ID="LinkButton" runat="server" CommandArgument='<%# Eval("MaDM") %>' Text='<%# Eval("TenDM") %>' OnCommand="Command1"></asp:LinkButton>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:DataList>
            </div>
        </div>
        <script src="../Scripts/DMSlideShow.js"></script>
        <link href="../Content/DanhMucNoiBat.css" rel="stylesheet" />
    </div>


    <div class="shop-container">
        <asp:DataList ID="DataList2" runat="server" RepeatColumns="4" Width="100%" CssClass="shop-grid">
            <ItemTemplate>
                <div class="shop-card">

                    <asp:ImageButton CssClass="shop-card__image" ID="Image2" runat="server"
                        ImageUrl='<%# "~/img/" + Eval("HinhAnh") %>' CommandArgument='<%# Eval("MaSP") %>' OnCommand="Image_Command" />

                    <asp:Label ID="lblTenHang" runat="server"
                        Text='<%# Eval("TenSP") %>' CssClass="shop-card__name" />

                    <asp:Label ID="lblDonGia" runat="server"
                        Text='<%# String.Format("{0:N0} VNĐ", Eval("Gia")) %>' CssClass="shop-card__price" />

                    <div class="shop-card__qty"> Số lượng:
                        <button type="button" class="qty-btn" onclick="decreaseQty(this)">-</button>
                        <asp:TextBox ID="txtSoLuong" runat="server" Text="1" CssClass="shop-card__input" />
                        <button type="button" class="qty-btn" onclick="increaseQty(this)">+</button>
                    </div>
                    <asp:LinkButton ID="btnThemVaoGio" runat="server" CssClass="shop-card__add-button" CommandArgument='<%# Eval("MaSP") %>' CommandName="ThemVaoGio" OnCommand="ThemVaoGio_Command">
                          <i class="fas fa-cart-plus"></i> Thêm vào giỏ
                    </asp:LinkButton>

                </div>
            </ItemTemplate>
        </asp:DataList>
        <script src="../Scripts/DSSanPham.js"></script>
    </div>

</asp:Content>
