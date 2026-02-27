<%@ Page Title="Đơn hàng" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="DonHang.aspx.cs" Inherits="DoAnCDIO3.page.DonHang" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Thư viện SweetAlert2 -->
    <link href="https://cdn.jsdelivr.net/npm/sweetalert2@11/dist/sweetalert2.min.css" rel="stylesheet" />
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

    <!-- Đây là chỗ để code-behind inject script -->
    <asp:Literal ID="ltlScript" runat="server"></asp:Literal>

    <link href="../Content/DonHang.css" rel="stylesheet" />

    <div class="order-container">
        <h2 class="order-title">🛍️ Xác nhận đơn hàng</h2>



        <!-- Danh sách sản phẩm -->
        <div class="order-section">
            <h3 class="section-title">🛒 Danh sách sản phẩm</h3>
            <asp:GridView ID="gvXacNhan" runat="server" AutoGenerateColumns="False"
                CssClass="cart-table" DataKeyNames="Gia">
                <Columns>
                    <asp:BoundField DataField="TenSP" HeaderText="Tên sản phẩm" />
                    <asp:BoundField DataField="Gia" HeaderText="Đơn giá" DataFormatString="{0:N0} VNĐ" />
                    <asp:BoundField DataField="SoLuong" HeaderText="Số lượng" />
                    <asp:TemplateField HeaderText="Thành tiền">
                        <ItemTemplate>
                            <%# (Convert.ToDecimal(Eval("Gia")) * Convert.ToInt32(Eval("SoLuong"))).ToString("N0") + " VNĐ" %>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>

        <!-- Thông tin người mua -->
        <div class="order-section buyer-info-box">
            <h3 class="section-title">👤 Thông tin người mua</h3>

            <!-- Họ tên -->
            <div class="form-group">
                <asp:Label ID="lblHoTen" runat="server" AssociatedControlID="txtHoTen">
                    Họ tên <span class="required">*</span>
                </asp:Label>
                <asp:TextBox ID="txtHoTen" runat="server" CssClass="form-control" placeholder="Nhập họ tên..." />
                <asp:RequiredFieldValidator ID="rfvHoTen" runat="server"
                    ControlToValidate="txtHoTen" ErrorMessage="⚠️ Vui lòng nhập họ tên"
                    CssClass="error-message" Display="Dynamic" ValidationGroup="OrderGroup" />
            </div>

            <!-- Số điện thoại -->
            <div class="form-group">
                <asp:Label ID="lblSoDienThoai" runat="server" AssociatedControlID="txtSoDienThoai">
                    Số điện thoại <span class="required">*</span>
                </asp:Label>
                <asp:TextBox ID="txtSoDienThoai" runat="server" CssClass="form-control" placeholder="Nhập số điện thoại..." />
                <asp:RequiredFieldValidator ID="rfvSoDienThoai" runat="server"
                    ControlToValidate="txtSoDienThoai" ErrorMessage="⚠️ Vui lòng nhập số điện thoại"
                    CssClass="error-message" Display="Dynamic" ValidationGroup="OrderGroup" />
                <asp:RegularExpressionValidator ID="revSoDienThoai" runat="server"
                    ControlToValidate="txtSoDienThoai" ValidationExpression="^\d{10}$"
                    ErrorMessage="⚠️ Số điện thoại phải gồm 10 chữ số"
                    CssClass="error-message" Display="Dynamic" ValidationGroup="OrderGroup" />
            </div>

            <!-- Địa chỉ -->
            <div class="form-group">
                <asp:Label ID="lblDiaChi" runat="server" AssociatedControlID="txtDiaChi">
                    Địa chỉ nhận hàng <span class="required">*</span>
                </asp:Label>
                <asp:TextBox ID="txtDiaChi" runat="server" CssClass="form-control"
                    TextMode="MultiLine" Rows="3" placeholder="Nhập địa chỉ nhận hàng..." />
                <asp:RequiredFieldValidator ID="rfvDiaChi" runat="server"
                    ControlToValidate="txtDiaChi" ErrorMessage="⚠️ Vui lòng nhập địa chỉ"
                    CssClass="error-message" Display="Dynamic" ValidationGroup="OrderGroup" />
            </div>

            <!-- Phương thức thanh toán -->
            <div class="form-group">
                <asp:Label ID="lblThanhToan" runat="server" AssociatedControlID="ddlThanhToan">
                    Phương thức thanh toán:
                </asp:Label>
                <asp:DropDownList ID="ddlThanhToan" runat="server" CssClass="form-control">
                    <asp:ListItem Text="💵 Tiền mặt khi nhận hàng (COD)" Value="COD" />
                    <asp:ListItem Text="🏦 Chuyển khoản ngân hàng" Value="Bank" />
                </asp:DropDownList>
            </div>
        </div>

        <!-- Tổng tiền + nút -->
        <div class="cart-actions">
            <asp:Label ID="lblTongTien" runat="server" CssClass="total-price" />
            <div class="btn-group">
                <asp:Button ID="btnHuy" runat="server" CssClass="btn-action btn-delete"
                    Text="❌ Hủy" OnClick="btnHuy_Click" CausesValidation="false" />
                <asp:Button ID="btnXacNhan" runat="server" CssClass="btn-action btn-buy"
    Text="✅ Xác nhận mua hàng" OnClick="btnXacNhan_Click"
    ValidationGroup="OrderGroup" CausesValidation="true" />

            </div>
        </div>
    </div>

</asp:Content>
