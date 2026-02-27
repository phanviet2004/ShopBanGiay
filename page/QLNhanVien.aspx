<%@ Page Title="Quản lý nhân viên" Language="C#" MasterPageFile="~/admin.Master"
    AutoEventWireup="true" CodeBehind="QLNhanVien.aspx.cs"
    Inherits="DoAnCDIO3.page.QLNhanVien" 
    ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link href="~/Content/style-nhanvien.css" rel="stylesheet" type="text/css" />

    <div class="container-fluid mt-4">
        <div class="card shadow-lg border-0 rounded-3">
            <div class="card-header bg-success text-white">
                <h4 class="mb-0">👨‍💼 Quản Lý Nhân Viên</h4>
            </div>

            <div class="card-body">
                <!-- Form nhập thông tin -->
                <div class="mb-4 p-3 border rounded bg-light">
                    <h5 class="fw-bold mb-3">Thông tin nhân viên</h5>
                    <div class="row g-3">
                        <div class="col-md-6">
                            <label for="txtMaNV" class="form-label">Mã nhân viên</label>
                            <asp:TextBox ID="txtMaNV" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                        </div>
                        <div class="col-md-6">
                            <label for="txtTenNV" class="form-label">Tên nhân viên</label>
                            <asp:TextBox ID="txtTenNV" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-md-6">
                            <label for="txtChucVu" class="form-label">Chức vụ</label>
                            <asp:TextBox ID="txtChucVu" runat="server" CssClass="form-control"></asp:TextBox>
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
                        <div class="col-md-6">
                            <asp:Label ID="lblMatKhau" runat="server" Text="Mật khẩu"></asp:Label>
<asp:TextBox ID="txtMatKhau" runat="server" TextMode="Password"></asp:TextBox>
<br />
                        </div>
                    </div>
                    <div class="mt-3 d-flex gap-2">
                        <asp:Button ID="btnLuu" runat="server" Text="Lưu" CssClass="btn btn-success" OnClick="btnLuu_Click" />
                        <asp:Button ID="btnCapNhat" runat="server" Text="Cập nhật" CssClass="btn btn-info" OnClick="btnCapNhat_Click" />
                        <asp:Button ID="btnHuy" runat="server" Text="Hủy" CssClass="btn btn-warning" OnClick="btnHuy_Click" />
                    </div>
                </div>
                <div class="mb-4 p-3 border rounded bg-light">
    <h5 class="fw-bold mb-3">Tính lương nhân viên</h5>
    <div class="row g-3">
        <div class="col-md-4">
            <label for="txtLuongCoBan" class="form-label">Lương cơ bản</label>
            <asp:TextBox ID="txtLuongCoBan" runat="server" CssClass="form-control"></asp:TextBox>
        </div>
        <div class="col-md-4">
            <label for="txtNgayCong" class="form-label">Số ngày công</label>
            <asp:TextBox ID="txtNgayCong" runat="server" CssClass="form-control"></asp:TextBox>
        </div>
        <div class="col-md-4">
            <label for="txtPhuCap" class="form-label">Phụ cấp</label>
            <asp:TextBox ID="txtPhuCap" runat="server" CssClass="form-control"></asp:TextBox>
        </div>
        <div class="col-md-4">
            <label for="txtThuong" class="form-label">Thưởng</label>
            <asp:TextBox ID="txtThuong" runat="server" CssClass="form-control"></asp:TextBox>
        </div>
        <div class="col-md-4">
            <label for="txtKhauTru" class="form-label">Khấu trừ</label>
            <asp:TextBox ID="txtKhauTru" runat="server" CssClass="form-control"></asp:TextBox>
        </div>
        <div class="col-md-12 mt-3">
            <asp:Button ID="btnTinhLuong" runat="server" Text="💰 Tính lương" CssClass="btn btn-success" OnClick="btnTinhLuong_Click" />
        </div>
        <div class="col-md-12 mt-3">
            <asp:Label ID="lblTongLuong" runat="server" CssClass="fw-bold text-primary fs-5"></asp:Label>
        </div>
    </div>
</div>
                <!-- Thanh công cụ -->
                <div class="d-flex justify-content-between align-items-center mb-3">
                    <div class="d-flex gap-2">
                        <asp:Button ID="btnNew" runat="server" Text="➕ Thêm mới" CssClass="btn btn-primary fw-bold" OnClick="btnNew_Click" />
                        <asp:Button ID="btnDelete" runat="server" Text="🗑️ Xóa" CssClass="btn btn-danger fw-bold" OnClick="btnDelete_Click" />
                        <asp:Button ID="btnExport" runat="server" Text="⬇️ Xuất file" CssClass="btn btn-secondary fw-bold" OnClick="btnExport_Click" />
                    </div>

                    <!-- Tìm kiếm -->
                    <div class="input-group" style="width: 300px;">
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="🔍 Tìm kiếm nhân viên..." />
                        <asp:Button ID="btnSearch" runat="server" Text="Tìm" CssClass="btn btn-outline-success" OnClick="btnSearch_Click" />
                    </div>
                </div>

                <!-- Bảng danh sách nhân viên -->
                <div class="table-responsive" style="max-height: 500px; overflow-y: auto; overflow-x: auto;">
                 <asp:GridView ID="gvNhanVien" runat="server"
    CssClass="table table-hover table-striped align-middle"
    AutoGenerateColumns="False" AllowPaging="true" PageSize="10"
    DataKeyNames="MaND"
    OnSelectedIndexChanged="gvNhanVien_SelectedIndexChanged"
    HeaderStyle-CssClass="sticky-header">
    <Columns>
        <asp:CommandField ShowSelectButton="True" SelectText="✏️ Chọn" />
        <asp:BoundField DataField="MaND" HeaderText="Mã NV" />
        <asp:BoundField DataField="HoTen" HeaderText="Tên nhân viên" />
        <asp:BoundField DataField="SoDienThoai" HeaderText="Điện thoại" />
        <asp:BoundField DataField="Email" HeaderText="Email" />
        <asp:BoundField DataField="DiaChi" HeaderText="Địa chỉ" />
    </Columns>
</asp:GridView>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
