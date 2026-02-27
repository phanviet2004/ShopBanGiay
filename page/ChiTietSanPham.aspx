<%@ Page Title="Chi tiết sản phẩm" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="ChiTietSanPham.aspx.cs" Inherits="DoAnCDIO3.page.ChiTietSanPham" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h1>Chi tiết sản phẩm</h1>

    <!-- FontAwesome -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" />
    <link href="../Content/danhgia.css" rel="stylesheet" />

    <asp:Label ID="lblThongBao" runat="server" CssClass="text-danger" />

    <!-- Dùng DataList nhưng chỉ chứa 1 sản phẩm -->
    <asp:DataList ID="dlChiTiet" runat="server" RepeatDirection="Vertical" CssClass="product-details-view"
        OnItemDataBound="dlChiTiet_ItemDataBound">
        <ItemTemplate>
            <!-- Chi tiết sản phẩm -->
            <div class="page-wrapper">
                <div class="product-detail-container">
                    <!-- Hình ảnh -->
                    <div class="product-image">
                        <asp:Image ID="imgSanPham" runat="server"
                            ImageUrl='<%# "~/img/" + Eval("HinhAnh") %>'
                            AlternateText='<%# Eval("TenSP") %>' />
                    </div>

                    <!-- Thông tin sản phẩm -->
                    <div class="product-info">
                        <h2><%# Eval("TenSP") %></h2>
                        <p><strong>Mô tả:</strong> <%# Eval("MoTa") %></p>
                        <p><strong>Giá:</strong> <%# String.Format("{0:N0} VNĐ", Eval("Gia")) %></p>

                        <!-- Chọn size -->
                        <div class="product-size">
                            <span><strong>Size:</strong></span>
                            <div class="btn-group size-group" role="group">
                                <asp:Repeater ID="rptSize" runat="server">
                                    <ItemTemplate>
                                        <button type="button" class="btn size-btn" 
                                                onclick="selectSize(this, '<%# Eval("SizeValue") %>')">
                                            <%# Eval("SizeValue") %>
                                        </button>
                                    </ItemTemplate>
                                </asp:Repeater>
                                <asp:HiddenField ID="hdnSize" runat="server" />
                            </div>
                        </div>

                        <p><strong>Màu sắc:</strong> <%# Eval("MauSac") %></p>

                        <!-- Số lượng -->
                        <div class="shop-card__qty">
                            Số lượng:
                            <button type="button" class="qty-btn" onclick="decreaseQty(this)">-</button>
                            <asp:TextBox ID="txtSoLuong" runat="server" Text="1" CssClass="shop-card__input" />
                            <button type="button" class="qty-btn" onclick="increaseQty(this)">+</button>
                        </div>

                        <!-- Thêm vào giỏ -->
                        <asp:LinkButton ID="btnThemVaoGio" runat="server" CssClass="shop-card__add-button"
                            CommandArgument='<%# Eval("MaSP") %>' CommandName="ThemVaoGio" 
                            OnCommand="ThemVaoGio_Command">
                            <i class="fas fa-cart-plus"></i> Thêm vào giỏ
                        </asp:LinkButton>
<div class="rating-summary">
                            <div class="stars">
                                <span class="avg-rating-text">Đánh giá trung bình:</span>
                                <%# GetStarsHtml(Convert.ToDouble(Eval("AvgRating"))) %>
                                <span class="avg-score"><%# string.Format("{0:#.##}", Eval("AvgRating")) %>/5</span>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

                        
                        
                    
                <!-- FORM đánh giá -->
                <div class="rating-container">
                    <h3>Đánh giá của bạn:</h3>
                    <div class="stars-input">
                        <input type="radio" id="star5_<%# Eval("MaSP") %>" name="rating_<%# Eval("MaSP") %>" value="5" />
                        <label for="star5_<%# Eval("MaSP") %>">★</label>

                        <input type="radio" id="star4_<%# Eval("MaSP") %>" name="rating_<%# Eval("MaSP") %>" value="4" />
                        <label for="star4_<%# Eval("MaSP") %>">★</label>

                        <input type="radio" id="star3_<%# Eval("MaSP") %>" name="rating_<%# Eval("MaSP") %>" value="3" />
                        <label for="star3_<%# Eval("MaSP") %>">★</label>

                        <input type="radio" id="star2_<%# Eval("MaSP") %>" name="rating_<%# Eval("MaSP") %>" value="2" />
                        <label for="star2_<%# Eval("MaSP") %>">★</label>

                        <input type="radio" id="star1_<%# Eval("MaSP") %>" name="rating_<%# Eval("MaSP") %>" value="1" />
                        <label for="star1_<%# Eval("MaSP") %>">★</label>
                    </div>

                    <asp:TextBox ID="txtBinhLuan" runat="server" CssClass="comment-box"
                        TextMode="MultiLine" placeholder="Nhập lời đánh giá..." />

                    <asp:LinkButton ID="btnGuiDanhGia" runat="server" CssClass="btn-review"
                        CommandArgument='<%# Eval("MaSP") %>' CommandName="GuiDanhGia" OnCommand="GuiDanhGia_Command">
                        Gửi đánh giá
                    </asp:LinkButton>
                </div>

                <!-- DANH SÁCH đánh giá -->
                <div class="reviews-list">
                    <h3>Đánh giá từ khách hàng</h3>
                    <asp:Repeater ID="rptDanhGia" runat="server">
                        <ItemTemplate>
                            <div class="review-item">
                                <div class="review-avatar"></div>
                                <div class="review-content-wrapper">
                                    <div class="review-header">
                                        <span class="review-user"><%# Eval("HoTen") %></span>
                                        <span class="review-date"><%# Eval("NgayDanhGia", "{0:dd/MM/yyyy}") %></span>
                                    </div>
                                    <div class="review-stars">
                                        <%# GetStarsHtml(Convert.ToDouble(Eval("SoSao"))) %>
                                    </div>
                                    <div class="review-content">
                                        <%# Eval("BinhLuan") %>
                                    </div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </ItemTemplate>
    </asp:DataList>

    <script src="../Scripts/DSSanPham.js"></script>
</asp:Content>
