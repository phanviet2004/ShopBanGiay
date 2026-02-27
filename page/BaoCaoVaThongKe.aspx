<%@ Page Title="Báo cáo & Thống kê" Language="C#" MasterPageFile="~/admin.Master"
    AutoEventWireup="true" CodeBehind="BaoCaoVaThongKe.aspx.cs"
    Inherits="DoAnCDIO3.page.BaoCaoVaThongKe" %>

<%@ Register Assembly="System.Web.DataVisualization, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI.DataVisualization.Charting"
    TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card shadow-sm mb-4">
        <div class="card-header bg-success text-white">
            <h5 class="mb-0">📊 Thống kê nhanh</h5>
        </div>
        <div class="row text-center">
            <!-- Tổng số đơn -->
            <div class="col-md-3">
                <div class="card shadow-sm border-0" style="padding: 10px; min-height: 100px; font-size: 13px;">
                    <div class="card-body" style="padding: 8px;">
                        <h6 style="font-size: 13px; margin-bottom: 6px;" class="fw-bold text-primary">🧾 Tổng số đơn</h6>
                        <asp:Label ID="lblTongDon" runat="server"
                            CssClass="fw-bold text-primary"
                            Style="font-size: 18px; font-weight: bold;">
                        </asp:Label>
                    </div>
                </div>
            </div>

            <!-- Tổng doanh thu -->
            <div class="col-md-3">
                <div class="card shadow-sm border-0" style="padding: 10px; min-height: 100px; font-size: 13px;">
                    <div class="card-body" style="padding: 8px;">
                        <h6 style="font-size: 13px; margin-bottom: 6px;" class="fw-bold text-success">💰 Tổng doanh thu</h6>
                        <asp:Label ID="lblTongDoanhThu" runat="server"
                            CssClass="fw-bold text-success"
                            Style="font-size: 18px; font-weight: bold;">
                        </asp:Label>
                        <br />
                        <span style="font-size: 11px; color: #666;">VNĐ</span>
                    </div>
                </div>
            </div>

            <!-- Tổng sản phẩm đã bán -->
            <div class="col-md-3">
                <div class="card shadow-sm border-0" style="padding: 10px; min-height: 100px; font-size: 13px;">
                    <div class="card-body" style="padding: 8px;">
                        <h6 style="font-size: 13px; margin-bottom: 6px;" class="fw-bold text-info">📦 Tổng sản phẩm đã bán</h6>
                        <asp:Label ID="lblTongSoLuong" runat="server"
                            CssClass="fw-bold text-info"
                            Style="font-size: 18px; font-weight: bold;">
                        </asp:Label>
                    </div>
                </div>
            </div>

            <!-- Giá trị trung bình mỗi đơn -->
            <div class="col-md-3">
                <div class="card shadow-sm border-0" style="padding: 10px; min-height: 100px; font-size: 13px;">
                    <div class="card-body" style="padding: 8px;">
                        <h6 style="font-size: 13px; margin-bottom: 6px;" class="fw-bold text-warning">📊 Giá trị trung bình mỗi đơn</h6>
                        <asp:Label ID="lblTrungBinhDon" runat="server"
                            CssClass="fw-bold text-warning"
                            Style="font-size: 18px; font-weight: bold;">
                        </asp:Label>
                        <br />
                        <span style="font-size: 11px; color: #666;">VNĐ</span>
                    </div>
                </div>
            </div>
        </div>


        <!-- Section 2: Biểu đồ + Bộ lọc -->
        <div class="card shadow-sm mb-4">
            <div class="card-header bg-primary text-white">
                <h5 class="mb-0">📈 Biểu đồ & Bộ lọc</h5>
            </div>
            <div class="card-body">
                <div class="row">
                    <!-- Chart Doanh thu -->
                    <div class="col-md-4">
                        <div class="card h-100">
                            <div class="card-header">
                                <h6 class="mb-0">📊 Doanh thu hàng tháng</h6>
                            </div>
                            <div class="card-body">
                                <div class="chart-wrap">
                                    <cc1:Chart ID="chartDoanhThu" runat="server" Width="360px" Height="300px">
                                        <ChartAreas>
                                            <cc1:ChartArea Name="ChartArea1" BackColor="WhiteSmoke">
                                                <AxisX Title="Tháng" Interval="1" LineColor="Gray">
                                                    <MajorGrid LineColor="LightGray" />
                                                </AxisX>
                                                <AxisY LineColor="Gray">
                                                    <LabelStyle Format="{0:N0}" />
                                                    <MajorGrid LineColor="LightGray" />
                                                </AxisY>
                                            </cc1:ChartArea>
                                        </ChartAreas>
                                        <Series>
                                            <cc1:Series Name="DoanhThu" ChartType="Column" Color="SteelBlue"
                                                XValueType="String" YValueType="Double"
                                                BorderWidth="2" IsValueShownAsLabel="true"
                                                Font="Arial, 8pt" LabelForeColor="Black" />

                                        </Series>
                                    </cc1:Chart>


                                </div>
                            </div>
                        </div>
                    </div>

                    <!-- Chart Số đơn -->
                    <div class="col-md-4">
                        <div class="card h-100">
                            <div class="card-header">
                                <h6 class="mb-0">📈 Số đơn hàng theo tháng</h6>
                            </div>
                            <div class="card-body">
                                <div class="chart-wrap">
                                    <cc1:Chart ID="chartSoDonHang" runat="server" Width="360px" Height="300px">
                                        <ChartAreas>
                                            <cc1:ChartArea Name="ChartArea2" BackColor="WhiteSmoke">
                                                <AxisX Title="Tháng" Interval="1" LineColor="Gray">
                                                    <MajorGrid LineColor="LightGray" />
                                                </AxisX>
                                                <AxisY Title="Số đơn" LineColor="Gray">
                                                    <LabelStyle Format="{0:N0}" />
                                                    <MajorGrid LineColor="LightGray" />
                                                </AxisY>
                                            </cc1:ChartArea>
                                        </ChartAreas>
                                        <Series>
                                            <cc1:Series Name="SoDonHang" ChartType="Line" Color="DodgerBlue"
                                                XValueType="String" YValueType="Int32" BorderWidth="3"
                                                MarkerStyle="Circle" MarkerSize="7" IsValueShownAsLabel="true" />
                                        </Series>
                                    </cc1:Chart>
                                </div>
                            </div>
                        </div>
                    </div>

                    <!-- Bộ lọc -->
                    <div class="col-md-4">
                        <div class="card filter-card h-100">
                            <div class="card-header">
                                <h6 class="mb-0">Bộ lọc thống kê</h6>
                            </div>
                            <div class="card-body">
                                <div class="mb-3">
                                    <label for="txtTuNgay" class="form-label">Từ ngày</label>
                                    <asp:TextBox ID="txtTuNgay" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                                </div>
                                <div class="mb-3">
                                    <label for="txtDenNgay" class="form-label">Đến ngày</label>
                                    <asp:TextBox ID="txtDenNgay" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                                </div>
                                <div class="mb-3">
                                    <label for="ddlSanPham" class="form-label">Sản phẩm</label>
                                    <asp:DropDownList ID="ddlSanPham" runat="server" CssClass="form-select" AppendDataBoundItems="true">
                                        <asp:ListItem Text="-- Tất cả --" Value="" />
                                    </asp:DropDownList>
                                </div>
                                <div class="mb-3">
                                    <label for="ddlKhachHang" class="form-label">Khách hàng</label>
                                    <asp:DropDownList ID="ddlKhachHang" runat="server" CssClass="form-select" AppendDataBoundItems="true">
                                        <asp:ListItem Text="-- Tất cả --" Value="" />
                                    </asp:DropDownList>
                                </div>
                                <div class="d-flex justify-content-end">
                                    <asp:Button ID="btnThongKe" runat="server" Text="📌 Thống kê" CssClass="btn btn-success fw-bold me-2" OnClick="btnThongKe_Click" />
                                    <asp:Button ID="btnReset" runat="server" Text="🔄 Làm mới" CssClass="btn btn-secondary fw-bold" OnClick="btnReset_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Section 3: Search + Export -->
        <div class="mb-3">
            <div class="d-flex align-items-center">
                <div class="input-group" style="width: 300px;">
                    <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control"
                        placeholder="Tìm mã đơn / khách hàng..." />
                    <asp:Button ID="btnSearch" runat="server" Text="Tìm"
                        CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                </div>
                <div style="margin-left: 10px;">
                    <asp:Button ID="btnExport" runat="server" Text="Xuất file"
                        CssClass="btn btn-secondary fw-bold" OnClick="btnExport_Click" />
                </div>
            </div>
        </div>


        <!-- Section 4: Bảng dữ liệu -->
        <div class="card shadow-sm">
            <div class="card-header bg-secondary text-white">
                <h5 class="mb-0">📋 Danh sách đơn hàng</h5>
            </div>
            <div class="card-body table-responsive" style="max-height: 400px; overflow-y: auto;">
                <asp:GridView ID="gvBaoCao" runat="server" CssClass="table table-hover table-striped align-middle"
                    AutoGenerateColumns="False" AllowPaging="true" PageSize="10"
                    DataKeyNames="MaDH"
                    OnPageIndexChanging="gvBaoCao_PageIndexChanging">
                    <Columns>
                        <asp:BoundField DataField="MaDH" HeaderText="Mã đơn Hàng" />
                        <asp:BoundField DataField="NgayDat" HeaderText="Ngày đặt" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:BoundField DataField="KhachHang" HeaderText="Khách hàng" />
                        <asp:BoundField DataField="SanPham" HeaderText="Sản phẩm" />
                        <asp:BoundField DataField="SoLuong" HeaderText="Số lượng" />
                        <asp:BoundField DataField="GiaBan" HeaderText="Giá bán" DataFormatString="{0:N0}" />
                        <asp:BoundField DataField="DoanhThu" HeaderText="Doanh thu" DataFormatString="{0:N0}" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>

    </div>
</asp:Content>
