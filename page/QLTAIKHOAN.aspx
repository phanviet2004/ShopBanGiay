<%@ Page Title="Quản lý tài khoản" Language="C#" MasterPageFile="~/admin.Master"
    AutoEventWireup="true" CodeBehind="QLTAIKHOAN.aspx.cs" Inherits="DoAnCDIO3.page.QLTAIKHOAN" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .disabled-row {
            opacity: 0.5; /* làm mờ tài khoản bị khóa */
        }
    </style>

    <h2>Quản lý tài khoản</h2>

    <!-- Thanh tìm kiếm + filter -->
    <div class="mb-3 d-flex">
        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control me-2" placeholder="Tìm kiếm..." />
        <asp:DropDownList ID="ddlVaiTro" runat="server" CssClass="form-select me-2"></asp:DropDownList>
        <asp:DropDownList ID="ddlTrangThai" runat="server" CssClass="form-select me-2">
            <asp:ListItem Text="Tất cả trạng thái" Value="" />
            <asp:ListItem Text="Hoạt động" Value="1" />
            <asp:ListItem Text="Bị khóa" Value="0" />
        </asp:DropDownList>

        <asp:Button ID="btnLoc" runat="server" Text="Lọc" CssClass="btn btn-outline-primary me-2" OnClick="btnLoc_Click" />
        <asp:Button ID="btnThem" runat="server" Text="Thêm tài khoản" CssClass="btn btn-primary" OnClick="btnThem_Click" />
    </div>

    <!-- Bảng tài khoản -->
    <asp:GridView ID="gvTaiKhoan" runat="server" AutoGenerateColumns="False" 
        CssClass="table table-bordered table-striped"
        AllowPaging="True" PageSize="5"
        OnPageIndexChanging="gvTaiKhoan_PageIndexChanging"
        OnRowCommand="gvTaiKhoan_RowCommand"
        DataKeyNames="MaND"
        OnRowDataBound="gvTaiKhoan_RowDataBound">

        <Columns>

            <asp:TemplateField HeaderText="Chọn">
                <ItemTemplate>
                    <asp:CheckBox ID="chkSelect" runat="server" />
                </ItemTemplate>
            </asp:TemplateField>

            
            <asp:BoundField DataField="HoTen" HeaderText="Họ tên" />
            <asp:BoundField DataField="Email" HeaderText="Email" />
            <asp:BoundField DataField="VaiTro" HeaderText="Vai trò" />

            <asp:TemplateField HeaderText="Trạng thái">
                <ItemTemplate>
                    <%# GetTrangThaiText(Eval("TrangThai")) %>
                </ItemTemplate>
            </asp:TemplateField>

           <asp:TemplateField HeaderText="Hành động">
    <ItemTemplate>
        <!-- Nút Sửa (luôn hiển thị) -->
        <asp:LinkButton ID="btnEdit" runat="server" 
            CommandName="EditRow" 
            CommandArgument='<%# Container.DataItemIndex %>' 
            CssClass="btn btn-warning" ToolTip="Sửa">
            <i class="fa fa-pencil"></i>
        </asp:LinkButton>

        <!-- Nút Xóa: chỉ hiển thị nếu TrangThai = 1 (Hoạt động) -->
        <asp:LinkButton ID="btnDelete" runat="server" 
            CommandName="DeleteRow" 
            CommandArgument='<%# Container.DataItemIndex %>'
            CssClass="btn btn-danger" ToolTip="Khóa"
            Visible='<%# Convert.ToBoolean(Eval("TrangThai")) %>'>
            <i class="fa fa-trash"></i>
        </asp:LinkButton>

        <!-- Nút Khôi phục: chỉ hiển thị nếu TrangThai = 0 (Bị khóa) -->
        <asp:LinkButton ID="btnRestore" runat="server" 
            CommandName="KhoiPhuc" 
            CommandArgument='<%# Eval("MaND") %>' 
            CssClass="btn btn-success" ToolTip="Khôi phục"
            Visible='<%# !(Convert.ToBoolean(Eval("TrangThai"))) %>'>
            <i class="fa fa-undo"></i>
        </asp:LinkButton>
    </ItemTemplate>
</asp:TemplateField>

        </Columns>
    </asp:GridView>

    
    <asp:Panel ID="pnlForm" runat="server" Visible="false" CssClass="card mt-4">
        <div class="card-body">
            <h4 class="card-title"><asp:Label ID="lblFormTitle" runat="server" Text="Thêm/Sửa tài khoản"></asp:Label></h4>
            <asp:HiddenField ID="hfMaND" runat="server" />

            <div class="mb-3">
                <label>Họ tên</label>
                <asp:TextBox ID="txtHoTenForm" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
            <div class="mb-3">
                <label>Email</label>
                <asp:TextBox ID="txtEmailForm" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
            <div class="mb-3">
                <label>Mật khẩu</label>
                <asp:TextBox ID="txtMatKhauForm" runat="server" TextMode="Password" CssClass="form-control"></asp:TextBox>
            </div>
            <div class="mb-3">
                <label>Vai trò</label>
                <asp:DropDownList ID="ddlVaiTroForm" runat="server" CssClass="form-select"></asp:DropDownList>
            </div>
            <div class="mb-3">
                <label>Trạng thái</label>
                <asp:DropDownList ID="ddlTrangThaiForm" runat="server" CssClass="form-select">
                    <asp:ListItem Text="Hoạt động" Value="1"></asp:ListItem>
                    <asp:ListItem Text="Bị khóa" Value="0"></asp:ListItem>
                </asp:DropDownList>
            </div>

            <asp:Button ID="btnLuu" runat="server" Text="Lưu" CssClass="btn btn-success me-2" OnClick="btnLuu_Click" />
            <asp:Button ID="btnHuy" runat="server" Text="Hủy" CssClass="btn btn-secondary" OnClick="btnHuy_Click" />
        </div>
    </asp:Panel>
</asp:Content>