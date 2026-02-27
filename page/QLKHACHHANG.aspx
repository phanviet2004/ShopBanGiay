<%@ Page Title="Quản lý khách hàng" Language="C#" MasterPageFile="~/admin.Master"
    AutoEventWireup="true" CodeBehind="QLKHACHHANG.aspx.cs"
    Inherits="DoAnCDIO3.page.QLKHACHHANG" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link href="~/Content/style-khachhang.css" rel="stylesheet" type="text/css" />
    <div class="container-fluid mt-4">
        <div class="card shadow-lg border-0 rounded-3">
            <div class="card-header bg-primary text-white">
                <h4 class="mb-0">📋 Quản Lý Khách Hàng</h4>
            </div>

            <div class="card-body">
                <!-- Form nhập thông tin -->
                <div class="mb-4 p-3 border rounded bg-light">
                    <h5 class="fw-bold mb-3">Thông tin khách hàng</h5>
                    <div class="row g-3">
                        <div class="col-md-6">
                            <label for="txtMaKH" class="form-label">Mã khách hàng</label>
                            <asp:TextBox ID="txtMaKH" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                        </div>
                        <div class="col-md-6">
                            <label for="txtTenKH" class="form-label">Tên khách hàng</label>
                            <asp:TextBox ID="txtTenKH" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>

                        <div class="col-md-6">
                            <label for="txtSDT" class="form-label">Số điện thoại</label>
                            <asp:TextBox ID="txtSDT" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-md-6">
                            <label for="txtEmail" class="form-label">Email</label>
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-md-6">
                            <label for="txtDiaChi" class="form-label">Địa chỉ</label>
                            <asp:TextBox ID="txtDiaChi" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>

                    </div>
                    <div class="mt-3 d-flex gap-2">
                        <asp:Button ID="btnLuu" runat="server" Text="➕ Thêm mới" CssClass="btn btn-success" OnClick="btnLuu_Click" />
                        <asp:Button ID="btnCapNhat" runat="server" Text="Cập nhật" CssClass="btn btn-info" OnClick="btnCapNhat_Click" />
                        <asp:Button ID="btnHuy" runat="server" Text="Hủy" CssClass="btn btn-warning" OnClick="btnHuy_Click" />
                    </div>
                </div>

                <!-- Thanh công cụ -->
                <div class="d-flex justify-content-between align-items-center mb-3">
                    <div class="d-flex gap-2">
                        <asp:Button ID="btnDelete" runat="server" Text="🗑️ Xóa" CssClass="btn btn-danger fw-bold" OnClick="btnDelete_Click" />
                        <asp:Button ID="btnExport" runat="server" Text="⬇️ Xuất file" CssClass="btn btn-secondary fw-bold" OnClick="btnExport_Click" />
                    </div>

                    <!-- Tìm kiếm -->
                    <div class="input-group" style="width: 300px;">
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="🔍 Tìm kiếm khách hàng..." />
                        <asp:Button ID="btnSearch" runat="server" Text="Tìm" CssClass="btn btn-outline-primary" OnClick="btnSearch_Click" />
                    </div>
                </div>

                <!-- Bảng danh sách khách hàng với header cố định -->
                <asp:GridView ID="gvKhachHang" runat="server"
    CssClass="table table-hover table-striped align-middle"
    AutoGenerateColumns="False" AllowPaging="true" PageSize="10"
    DataKeyNames="MaND,HoTen,DiaChi,SoDienThoai,Email"
    OnSelectedIndexChanged="gvKhachHang_SelectedIndexChanged"
    OnPageIndexChanging="gvKhachHang_PageIndexChanging"
    HeaderStyle-CssClass="sticky-header">
    <Columns>
        <asp:CommandField ShowSelectButton="True" SelectText="✏️ Chọn" />
        <asp:BoundField DataField="MaND" HeaderText="Mã KH" />
        <asp:BoundField DataField="HoTen" HeaderText="Tên khách hàng" />
        <asp:BoundField DataField="DiaChi" HeaderText="Địa chỉ" />
        <asp:BoundField DataField="SoDienThoai" HeaderText="Điện thoại" />
        <asp:BoundField DataField="Email" HeaderText="Email" />
    </Columns>
</asp:GridView>


            </div>
        </div>
    </div>
</asp:Content>
