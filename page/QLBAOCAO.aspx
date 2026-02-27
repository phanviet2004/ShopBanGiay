<%@ Page Title="" Language="C#" MasterPageFile="~/admin.Master" AutoEventWireup="true" CodeBehind="QLBAOCAO.aspx.cs" Inherits="DoAnCDIO3.page.QLBAOCAO" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Báo cáo doanh thu</h2>

    <asp:Panel runat="server" CssClass="mb-3">
        <div class="row">
            <div class="col-md-3">
                <label>Từ ngày:</label>
                <asp:TextBox ID="txtTuNgay" runat="server" CssClass="form-control" TextMode="Date" />
            </div>
            <div class="col-md-3">
                <label>Đến ngày:</label>
                <asp:TextBox ID="txtDenNgay" runat="server" CssClass="form-control" TextMode="Date" />
            </div>
            <div class="col-md-3 d-flex align-items-end">
                <asp:Button ID="btnThongKe" runat="server" Text="Thống kê" CssClass="btn btn-primary" />
            </div>
        </div>
    </asp:Panel>

    <asp:Label ID="lblTongDoanhThu" runat="server" CssClass="fw-bold text-success mb-3 d-block" />

    <asp:GridView ID="gvBaoCao" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered">
        <Columns>
            <asp:BoundField DataField="NgayDat" HeaderText="Ngày đặt hàng" DataFormatString="{0:dd/MM/yyyy}" />
            <asp:BoundField DataField="SoLuong" HeaderText="Tổng sản phẩm" />
            <asp:BoundField DataField="TongTien" HeaderText="Tổng tiền" DataFormatString="{0:N0} đ" />
        </Columns>
    </asp:GridView>
</asp:Content>
