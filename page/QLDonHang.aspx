<%@ Page Title="Quản lý đơn hàng" Language="C#" MasterPageFile="~/admin.Master"
    AutoEventWireup="true" CodeBehind="QLDonHang.aspx.cs"
    Inherits="DoAnCDIO3.page.QLDonHang" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .btn[disabled], 
.btn:disabled {
    opacity: 0.6;
    cursor: not-allowed;
}

    </style>
    <div class="row">
        <!-- Danh sách đơn hàng -->
        <div class="col-md-8">
            <h3>Danh sách đơn hàng</h3>

            <!-- Thanh tìm kiếm -->
            <asp:TextBox ID="txtTimKiem" runat="server" CssClass="form-control"
                Placeholder="Nhập mã đơn, khách hàng, SĐT..." Width="300px" />
            <asp:Button ID="btnTimKiem" runat="server" Text="Tìm kiếm"
                CssClass="btn btn-primary mt-2 mb-2" OnClick="btnTimKiem_Click" />

            <asp:GridView ID="gvDonHang" runat="server" CssClass="table table-bordered"
                AutoGenerateColumns="False" DataKeyNames="MaDH"
                OnSelectedIndexChanged="gvDonHang_SelectedIndexChanged">
                <Columns>
                    <asp:BoundField DataField="MaDH" HeaderText="Mã đơn" />
                    <asp:BoundField DataField="HoTen" HeaderText="Khách hàng" />
                    <asp:BoundField DataField="SoDienThoai" HeaderText="Số điện thoại" />
                    <asp:BoundField DataField="NgayDat" HeaderText="Ngày đặt" DataFormatString="{0:dd/MM/yyyy}" />
                    <asp:BoundField DataField="TongTien" HeaderText="Tổng tiền" DataFormatString="{0:N0} đ" />
                    <asp:BoundField DataField="TrangThai" HeaderText="Trạng thái" />
                    <asp:CommandField ShowSelectButton="True" SelectText="Xem chi tiết" />
                </Columns>
            </asp:GridView>
        </div>

        <!-- Chi tiết đơn hàng -->
        <div class="col-md-4">
            <h3>Chi tiết đơn hàng</h3>
            <asp:Panel ID="pnlChiTiet" runat="server" Visible="false" CssClass="card p-3">
                <p><strong>Mã đơn:</strong>
                    <asp:Label ID="lblMaDH" runat="server" /></p>
                <p><strong>Khách hàng:</strong>
                    <asp:Label ID="lblKhachHang" runat="server" /></p>
                <p><strong>SĐT:</strong>
                    <asp:Label ID="lblSDT" runat="server" /></p>
                <p><strong>Địa chỉ:</strong>
                    <asp:Label ID="lblDiaChi" runat="server" /></p>
                <p><strong>Ngày đặt:</strong>
                    <asp:Label ID="lblNgayDat" runat="server" /></p>
                <p><strong>Tổng tiền:</strong>
                    <asp:Label ID="lblTongTien" runat="server" /></p>
                <p><strong>Trạng thái:</strong>
                    <asp:Label ID="lblTrangThai" runat="server" /></p>

                <h4>Danh sách sản phẩm</h4>
                <asp:GridView ID="gvChiTietSP" runat="server" CssClass="table table-sm table-bordered" AutoGenerateColumns="False">
                    <Columns>
                        <asp:BoundField DataField="TenSP" HeaderText="Sản phẩm" />
                        <asp:BoundField DataField="SoLuong" HeaderText="Số lượng" />
                        <asp:BoundField DataField="DonGia" HeaderText="Đơn giá" DataFormatString="{0:N0} đ" />
                        <asp:BoundField DataField="ThanhTien" HeaderText="Thành tiền" DataFormatString="{0:N0} đ" />
                    </Columns>
                </asp:GridView>

                <!-- Nút xác nhận -->
                <!-- Nút xử lý trạng thái đơn hàng -->
                <asp:Button ID="btnXuLyTrangThai" runat="server" Text="Xác nhận đơn"
                    CssClass="btn btn-success mt-3 me-2"
                    OnClick="btnXuLyTrangThai_Click" />

                <asp:Button ID="btnHuyDon" runat="server" Text="Hủy đơn hàng"
                    CssClass="btn btn-danger mt-3"
                    OnClick="btnHuyDon_Click" />

            </asp:Panel>
        </div>
    </div>
</asp:Content>
