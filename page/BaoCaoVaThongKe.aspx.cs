using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.DataVisualization.Charting;
using System.Configuration;

namespace DoAnCDIO3.page
{
    public partial class BaoCaoVaThongKe : System.Web.UI.Page
    {
        string connectionString = @"Data Source=localhost;Initial Catalog=QLBanGiay;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadSanPham();       // load sản phẩm
                LoadKhachHang();     // load khách hàng
                LoadData();          // load dữ liệu bảng
                LoadChart();         // load biểu đồ doanh thu
                LoadChartSoDonHang();// load biểu đồ số đơn
            }
        }

        // load dữ liệu vào GridView
        private void LoadData(string keyword = "", string sanPham = "", string khachHang = "", DateTime? tu = null, DateTime? den = null)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT d.MaDH, d.NgayDat, n.HoTen AS KhachHang, 
                   sp.TenSP AS SanPham, ct.SoLuong, ct.DonGia AS GiaBan,
                   (ct.SoLuong * ct.DonGia) AS DoanhThu
            FROM DonHang d
            JOIN NguoiDung n ON d.MaND = n.MaND
            JOIN ChiTietDonHang ct ON d.MaDH = ct.MaDH
            JOIN SanPham sp ON ct.MaSP = sp.MaSP
            WHERE 1=1";

                // 🔍 Tìm theo mã đơn, tên KH, tên SP, ngày đặt
                if (!string.IsNullOrEmpty(keyword))
                    query += @" AND (
                            CAST(d.MaDH AS NVARCHAR) LIKE @kw 
                            OR n.HoTen LIKE @kw 
                            OR sp.TenSP LIKE @kw
                            OR CONVERT(NVARCHAR, d.NgayDat, 23) LIKE @kw
                        )";

                if (!string.IsNullOrEmpty(sanPham))
                    query += " AND sp.TenSP = @sp";

                if (!string.IsNullOrEmpty(khachHang))
                    query += " AND n.HoTen = @kh";

                if (tu.HasValue)
                    query += " AND d.NgayDat >= @tu";

                if (den.HasValue)
                    query += " AND d.NgayDat <= @den";

                SqlCommand cmd = new SqlCommand(query, conn);

                if (!string.IsNullOrEmpty(keyword))
                    cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                if (!string.IsNullOrEmpty(sanPham))
                    cmd.Parameters.AddWithValue("@sp", sanPham);
                if (!string.IsNullOrEmpty(khachHang))
                    cmd.Parameters.AddWithValue("@kh", khachHang);
                if (tu.HasValue)
                    cmd.Parameters.AddWithValue("@tu", tu.Value);
                if (den.HasValue)
                    cmd.Parameters.AddWithValue("@den", den.Value);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvBaoCao.DataSource = dt;
                gvBaoCao.DataBind();

                // 📊 Thống kê
                int tongDon = dt.Rows.Count;
                int tongSL = 0;
                decimal tongDT = 0;

                foreach (DataRow row in dt.Rows)
                {
                    tongSL += Convert.ToInt32(row["SoLuong"]);
                    tongDT += Convert.ToDecimal(row["DoanhThu"]);
                }

                lblTongDon.Text = tongDon.ToString();
                lblTongSoLuong.Text = tongSL.ToString();
                lblTongDoanhThu.Text = tongDT.ToString("N0") + " VND";
                lblTrungBinhDon.Text = (tongDon > 0 ? (tongDT / tongDon).ToString("N0") : "0") + " VND";
            }
        }


        // load combobox sản phẩm
        private void LoadSanPham()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT MaSP, TenSP FROM SanPham";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlSanPham.DataSource = dt;
                ddlSanPham.DataTextField = "TenSP";
                ddlSanPham.DataValueField = "TenSP";
                ddlSanPham.DataBind();
                ddlSanPham.Items.Insert(0, new ListItem("-- Tất cả --", ""));
            }
        }

        // load combobox khách hàng
        private void LoadKhachHang()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT MaND, HoTen FROM NguoiDung";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlKhachHang.DataSource = dt;
                ddlKhachHang.DataTextField = "HoTen";
                ddlKhachHang.DataValueField = "HoTen";
                ddlKhachHang.DataBind();
                ddlKhachHang.Items.Insert(0, new ListItem("-- Tất cả --", ""));
            }
        }

        // phân trang GridView
        protected void gvBaoCao_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvBaoCao.PageIndex = e.NewPageIndex;
            DateTime? tu = null, den = null;
            DateTime tmp;
            if (DateTime.TryParse(txtTuNgay.Text, out tmp)) tu = tmp;
            if (DateTime.TryParse(txtDenNgay.Text, out tmp)) den = tmp;

            LoadData(txtSearch.Text.Trim(), ddlSanPham.SelectedValue, ddlKhachHang.SelectedValue, tu, den);
        }

        // nút tìm kiếm
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            DateTime? tu = null, den = null;
            DateTime tmp;
            if (DateTime.TryParse(txtTuNgay.Text, out tmp)) tu = tmp;
            if (DateTime.TryParse(txtDenNgay.Text, out tmp)) den = tmp;

            LoadData(txtSearch.Text.Trim(), ddlSanPham.SelectedValue, ddlKhachHang.SelectedValue, tu, den);
            LoadChart();
            LoadChartSoDonHang();
        }

        // nút thống kê
        protected void btnThongKe_Click(object sender, EventArgs e)
        {
            DateTime? tu = null, den = null;
            DateTime tmp;
            if (DateTime.TryParse(txtTuNgay.Text, out tmp)) tu = tmp;
            if (DateTime.TryParse(txtDenNgay.Text, out tmp)) den = tmp;

            LoadData("", ddlSanPham.SelectedValue, ddlKhachHang.SelectedValue, tu, den);
            LoadChart(tu, den);
            LoadChartSoDonHang(tu, den);
        }

        // nút làm mới
        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            txtTuNgay.Text = "";
            txtDenNgay.Text = "";
            ddlSanPham.SelectedIndex = 0;
            ddlKhachHang.SelectedIndex = 0;
            LoadData();
            LoadChart();
            LoadChartSoDonHang();
        }

        // nút xuất file
        protected void btnExport_Click(object sender, EventArgs e)
        {
            Response.Write("<script>alert('Chức năng xuất file đang phát triển!');</script>");
            LoadChart();
            LoadChartSoDonHang();
        }

        // load biểu đồ doanh thu
        private void LoadChart(DateTime? tu = null, DateTime? den = null)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT MONTH(d.NgayDat) AS Thang, SUM(ct.SoLuong * ct.DonGia) AS DoanhThu
            FROM DonHang d
            JOIN ChiTietDonHang ct ON d.MaDH = ct.MaDH
            WHERE 1=1";

                if (tu.HasValue) query += " AND d.NgayDat >= @tu";
                if (den.HasValue) query += " AND d.NgayDat <= @den";

                query += " GROUP BY MONTH(d.NgayDat) ORDER BY Thang";

                SqlCommand cmd = new SqlCommand(query, conn);
                if (tu.HasValue) cmd.Parameters.AddWithValue("@tu", tu.Value);
                if (den.HasValue) cmd.Parameters.AddWithValue("@den", den.Value);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                Series s = chartDoanhThu.Series.FindByName("DoanhThu");
                if (s == null)
                {
                    s = new Series("DoanhThu");
                    s.ChartType = SeriesChartType.Column;
                    s.XValueType = ChartValueType.String;
                    s.YValueType = ChartValueType.Double;
                    s.BorderWidth = 2;
                    s.IsValueShownAsLabel = true;
                    chartDoanhThu.Series.Add(s);
                }

                s.Points.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    string label = "Tháng " + row["Thang"].ToString();
                    double val = Convert.ToDouble(row["DoanhThu"]);
                    s.Points.AddXY(label, val);
                }

                chartDoanhThu.ChartAreas["ChartArea1"].AxisY.LabelStyle.Format = "N0";
            }
        }

        // load biểu đồ số đơn hàng
        private void LoadChartSoDonHang(DateTime? tu = null, DateTime? den = null)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT MONTH(NgayDat) AS Thang, COUNT(MaDH) AS SoDon
            FROM DonHang
            WHERE 1=1";

                if (tu.HasValue) query += " AND NgayDat >= @tu";
                if (den.HasValue) query += " AND NgayDat <= @den";

                query += " GROUP BY MONTH(NgayDat) ORDER BY Thang";

                SqlCommand cmd = new SqlCommand(query, conn);
                if (tu.HasValue) cmd.Parameters.AddWithValue("@tu", tu.Value);
                if (den.HasValue) cmd.Parameters.AddWithValue("@den", den.Value);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                Series s = chartSoDonHang.Series.FindByName("SoDonHang");
                if (s == null)
                {
                    s = new Series("SoDonHang");
                    s.ChartType = SeriesChartType.Line;
                    s.XValueType = ChartValueType.String;
                    s.YValueType = ChartValueType.Int32;
                    s.BorderWidth = 3;
                    s.IsValueShownAsLabel = true;
                    chartSoDonHang.Series.Add(s);
                }

                s.Points.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    string label = "Tháng " + row["Thang"].ToString();
                    int soDon = Convert.ToInt32(row["SoDon"]);
                    s.Points.AddXY(label, soDon);
                }

                chartSoDonHang.ChartAreas["ChartArea2"].AxisY.LabelStyle.Format = "N0";
            }
        }
    }
}
