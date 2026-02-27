<%@ Page Title="Chỉnh sửa sản phẩm" Language="C#" MasterPageFile="~/admin.Master" AutoEventWireup="true"
    CodeBehind="Edit.aspx.cs" Inherits="DoAnCDIO3.page.Edit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2 class="text-center mb-4">Chỉnh sửa sản phẩm</h2>

    <script type="text/javascript">
        function confirmHuy() {
            return confirm("Bạn có chắc chắn muốn hủy không?");
        }

        function validateForm() {
            var ddl = document.getElementById('<%= ddlDanhMuc.ClientID %>');
            var tenSP = document.getElementById('<%= txtTenSP.ClientID %>').value.trim();
            var gia = document.getElementById('<%= txtGia.ClientID %>').value.trim();
            var soLuong = document.getElementById('<%= txtSoLuong.ClientID %>').value.trim();

            if (ddl.value == "0") {
                alert("Vui lòng chọn danh mục!");
                ddl.focus();
                return false;
            }
            if (tenSP == "") {
                alert("Tên sản phẩm không được để trống!");
                return false;
            }
            if (gia == "" || isNaN(gia) || Number(gia) <= 0) {
                alert("Giá phải là số dương!");
                return false;
            }
            if (soLuong == "" || isNaN(soLuong) || Number(soLuong) < 0) {
                alert("Số lượng phải là số nguyên không âm!");
                return false;
            }
            return true;
        }
    </script>

    <div class="row mb-3">
        <div class="col-md-6">
            <label class="form-label">Danh mục</label>
            <asp:DropDownList ID="ddlDanhMuc" runat="server" CssClass="form-select">
                <asp:ListItem Text="-- Chọn danh mục --" Value="0"></asp:ListItem>
            </asp:DropDownList>
        </div>
        <div class="col-md-6">
            <label class="form-label">Tên sản phẩm</label>
            <asp:TextBox ID="txtTenSP" runat="server" CssClass="form-control"></asp:TextBox>
        </div>
    </div>

    <div class="row mb-3">
        <div class="col-md-6">
            <label class="form-label">Giá</label>
            <asp:TextBox ID="txtGia" runat="server" CssClass="form-control"></asp:TextBox>
        </div>
        <div class="col-md-6">
            <label class="form-label">Số lượng</label>
            <asp:TextBox ID="txtSoLuong" runat="server" CssClass="form-control"></asp:TextBox>
        </div>
    </div>

    <div class="row mb-3">
        <div class="col-md-6">
            <label class="form-label">Size</label>
            <asp:TextBox ID="txtSize" runat="server" CssClass="form-control"></asp:TextBox>
        </div>
        <div class="col-md-6">
            <label class="form-label">Màu sắc</label>
            <asp:TextBox ID="txtMauSac" runat="server" CssClass="form-control"></asp:TextBox>
        </div>
    </div>

    <div class="mb-3">
        <label class="form-label">Mô tả</label>
        <asp:TextBox ID="txtMoTa" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control"></asp:TextBox>
    </div>

    <div class="mb-3">
        <label class="form-label">Hình ảnh</label>
        <asp:FileUpload ID="fuHinhAnh" runat="server" CssClass="form-control" />
        <asp:HiddenField ID="hdnHinhAnh" runat="server" />
        <small class="text-muted">Nếu không chọn ảnh mới thì sẽ giữ ảnh cũ.</small>
    </div>

    <div class="text-center mt-4">
        <asp:Button ID="btnSave" runat="server" Text="Cập nhật" CssClass="btn btn-success me-2" 
                    OnClientClick="return validateForm();" OnClick="btnSave_Click" />
        <asp:Button ID="btnCancel" runat="server" Text="Hủy" CssClass="btn btn-secondary" 
                    OnClientClick="return confirmHuy();" OnClick="btnCancel_Click" />
    </div>

</asp:Content>
