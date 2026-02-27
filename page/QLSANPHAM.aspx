<%@ Page Title="" Language="C#" MasterPageFile="~/admin.Master" AutoEventWireup="true"
    CodeBehind="QLSANPHAM.aspx.cs" Inherits="DoAnCDIO3.page.QLSANPHAM" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2 class="mb-4">Quản Lý Sản Phẩm</h2>

    <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="text-danger" />

    <!-- Thanh tìm kiếm + bộ lọc -->
    <div class="d-flex justify-content-between flex-wrap align-items-center mb-3 gap-2">
        <!-- Tìm kiếm -->
        <div class="input-group" style="width: 320px;">
            <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control search-bar"
                placeholder="🔍 Nhập từ khóa..." />
            <asp:Button ID="btnSearch" runat="server" Text="Tìm"
                CssClass="btn btn-outline-primary" OnClick="btnCapNhat_Click" />
        </div>

        <!-- Bộ lọc -->
        <div class="d-flex gap-2">
            <asp:DropDownList ID="ddlChuDe" CssClass="form-select" runat="server"
                AutoPostBack="true" OnSelectedIndexChanged="ddlChuDe_SelectedIndexChanged" />

            <asp:DropDownList ID="ddlSapXep" CssClass="form-select" runat="server"
                AutoPostBack="true" OnSelectedIndexChanged="ddlSapXep_SelectedIndexChanged" />

            <asp:DropDownList ID="ddlHienThi" CssClass="form-select" runat="server"
                AutoPostBack="true" OnSelectedIndexChanged="ddlHienThi_SelectedIndexChanged">
                <asp:ListItem Text="5 sản phẩm/trang" Value="5"></asp:ListItem>
                <asp:ListItem Text="Hiện tất cả" Value="All"></asp:ListItem>
            </asp:DropDownList>
        </div>

        <!-- Nút thao tác -->
        <div class="d-flex gap-2">
            <asp:Button ID="btnCapNhat" Text="🔄 Cập nhật" CssClass="btn btn-primary fw-bold"
                runat="server" OnClick="btnCapNhat_Click"
                OnClientClick="return confirm('Bạn có chắc chắn muốn cập nhật danh sách?');"/>
            <asp:Button ID="btnThemMoi" Text="➕ Thêm mới" CssClass="btn btn-success fw-bold"
                runat="server" OnClick="btnThemMoi_Click"
                OnClientClick="return confirm('Bạn có muốn thêm sản phẩm mới không?');"/>
        </div>
    </div>

    <!-- Bảng sản phẩm -->
    <asp:GridView ID="gvSanPham" runat="server"
        CssClass="table table-hover table-striped align-middle text-center"
        AutoGenerateColumns="False"
        AllowPaging="true" PageSize="5"
        OnRowCommand="gvSanPham_RowCommand"
        OnPageIndexChanging="gvSanPham_PageIndexChanging"
        OnRowDataBound="gvSanPham_RowDataBound"
        HeaderStyle-CssClass="sticky-header">
        <Columns>
            <asp:BoundField HeaderText="STT" />
            <asp:BoundField DataField="MaSP" HeaderText="Mã SP" />
            <asp:BoundField DataField="MaDM" HeaderText="Mã DM" />
            <asp:BoundField DataField="TenSP" HeaderText="Tên sản phẩm" />
            <asp:BoundField DataField="Gia" HeaderText="Giá" DataFormatString="{0:N0} VND" />
            <asp:BoundField DataField="MoTa" HeaderText="Mô tả" />
            <asp:BoundField DataField="SoLuong" HeaderText="Số lượng" />
            <asp:BoundField DataField="Size" HeaderText="Size" />
            <asp:BoundField DataField="MauSac" HeaderText="Màu sắc" />
            <asp:ImageField DataImageUrlField="HinhAnh"
                DataImageUrlFormatString="~/img/{0}" HeaderText="Hình ảnh">
                <ControlStyle Width="70" Height="70" />
            </asp:ImageField>
            <asp:BoundField DataField="NgayNhap" HeaderText="Ngày nhập"
                DataFormatString="{0:dd/MM/yyyy}" />

            <asp:TemplateField HeaderText="Tác vụ">
                <ItemTemplate>
                    <asp:LinkButton ID="btnEdit" runat="server" CommandName="EditSP"
                        CommandArgument='<%# Eval("MaSP") %>'
                        CssClass="btn btn-sm btn-outline-info me-1"
                        OnClientClick="return confirm('Bạn có chắc chắn muốn chỉnh sửa sản phẩm này?');">
                        <i class="fas fa-pen"></i>
                    </asp:LinkButton>
                    <asp:LinkButton ID="btnDuplicate" runat="server" CommandName="DuplicateSP"
                        CommandArgument='<%# Eval("MaSP") %>'
                        CssClass="btn btn-sm btn-outline-primary me-1"
                        OnClientClick="return confirm('Bạn có muốn sao chép sản phẩm này không?');">
                        <i class="fas fa-copy"></i>
                    </asp:LinkButton>
                    <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeleteSP"
                        CommandArgument='<%# Eval("MaSP") %>'
                        CssClass="btn btn-sm btn-outline-danger"
                        OnClientClick="return confirm('Bạn có chắc muốn xóa sản phẩm này?');">
                        <i class="fas fa-trash"></i>
                    </asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

    <!-- Nút thao tác dưới -->
    <div class="text-center mt-4">
        <asp:Button ID="btnLuu" runat="server" Text="💾 Lưu"
            CssClass="btn btn-success px-4 mx-2"
            OnClick="btnLuu_Click"
            OnClientClick="return confirm('Bạn có muốn lưu thay đổi không?');"/>
        <asp:Button ID="btnHuy" runat="server" Text="❌ Hủy"
            CssClass="btn btn-warning px-4 mx-2"
            OnClick="btnHuy_Click"
            OnClientClick="return confirm('Bạn có chắc chắn muốn hủy thao tác này?');"/>
        <asp:Button ID="btnQuayLai" runat="server" Text="↩️ Quay lại"
            CssClass="btn btn-secondary px-4 mx-2"
            OnClick="btnQuayLai_Click"
            />
    </div>

</asp:Content>
