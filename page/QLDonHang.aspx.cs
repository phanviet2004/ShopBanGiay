using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace DoAnCDIO3.page
{
    public partial class QLDonHang : System.Web.UI.Page
    {
        string connectionString = @"Data Source=localhost;Initial Catalog=QLBanGiay;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDonHang();
            }
        }

        void LoadDonHang(string keyword = "")
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT dh.MaDH, nd.HoTen, nd.SoDienThoai, dh.NgayDat, dh.TongTien, dh.TrangThai
                                 FROM DonHang dh
                                 JOIN NguoiDung nd ON dh.MaND = nd.MaND";

                if (!string.IsNullOrEmpty(keyword))
                {
                    query += " WHERE dh.MaDH LIKE @kw OR nd.HoTen LIKE @kw OR nd.SoDienThoai LIKE @kw";
                }

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                if (!string.IsNullOrEmpty(keyword))
                    da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);
                gvDonHang.DataSource = dt;
                gvDonHang.DataBind();
            }
        }

        protected void gvDonHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            string maDH = gvDonHang.SelectedDataKey.Value.ToString();
            LoadChiTietDonHang(maDH);
        }

        void LoadChiTietDonHang(string maDH)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Thông tin đơn hàng
                string queryDon = @"SELECT dh.MaDH, nd.HoTen, nd.SoDienThoai, nd.DiaChi, dh.NgayDat, dh.TongTien, dh.TrangThai
                                    FROM DonHang dh
                                    JOIN NguoiDung nd ON dh.MaND = nd.MaND
                                    WHERE dh.MaDH = @MaDH";
                SqlCommand cmdDon = new SqlCommand(queryDon, conn);
                cmdDon.Parameters.AddWithValue("@MaDH", maDH);
                SqlDataReader reader = cmdDon.ExecuteReader();
                if (reader.Read())
                {
                    lblMaDH.Text = reader["MaDH"].ToString();
                    lblKhachHang.Text = reader["HoTen"].ToString();
                    lblSDT.Text = reader["SoDienThoai"].ToString();
                    lblDiaChi.Text = reader["DiaChi"].ToString();
                    lblNgayDat.Text = Convert.ToDateTime(reader["NgayDat"]).ToString("dd/MM/yyyy");
                    lblTongTien.Text = string.Format("{0:N0} đ", reader["TongTien"]);
                    lblTrangThai.Text = reader["TrangThai"].ToString();

                    string trangThai = lblTrangThai.Text;
                    btnHuyDon.Enabled = true;

                    switch (trangThai)
                    {
                        case "Chờ xử lý":
                            btnXuLyTrangThai.Text = "Xác nhận đơn";
                            btnXuLyTrangThai.CssClass = "btn btn-success mt-3 me-2"; // xanh lá
                            btnXuLyTrangThai.Visible = true;

                            btnHuyDon.Text = "Hủy đơn hàng";
                            btnHuyDon.CssClass = "btn btn-danger mt-3"; // đỏ
                            btnHuyDon.Enabled = true;
                            break;

                        case "Đã xác nhận":
                            btnXuLyTrangThai.Text = "Đang vận chuyển";
                            btnXuLyTrangThai.CssClass = "btn btn-warning mt-3 me-2"; // vàng
                            btnXuLyTrangThai.Visible = true;

                            btnHuyDon.CssClass = "btn btn-secondary mt-3"; // xám
                            btnHuyDon.Enabled = false; // không cho hủy nữa
                            break;

                        case "Đang vận chuyển":
                            btnXuLyTrangThai.Text = "Đã giao hàng";
                            btnXuLyTrangThai.CssClass = "btn btn-info mt-3 me-2"; // xanh dương nhạt
                            btnXuLyTrangThai.Visible = true;

                            btnHuyDon.CssClass = "btn btn-secondary mt-3";
                            btnHuyDon.Enabled = false;
                            break;

                        case "Đã giao hàng":
                            btnXuLyTrangThai.Visible = false; // ẩn luôn nút xử lý
                            btnHuyDon.CssClass = "btn btn-secondary mt-3";
                            btnHuyDon.Enabled = false;
                            break;

                        case "Đã hủy":
                            btnXuLyTrangThai.Visible = false;
                            btnHuyDon.CssClass = "btn btn-secondary mt-3";
                            btnHuyDon.Enabled = false;
                            break;
                    }

                }

                reader.Close();

                // Chi tiết sản phẩm
                string queryCT = @"SELECT sp.TenSP, ct.SoLuong, ct.DonGia, (ct.SoLuong * ct.DonGia) AS ThanhTien
                                   FROM ChiTietDonHang ct
                                   JOIN SanPham sp ON ct.MaSP = sp.MaSP
                                   WHERE ct.MaDH = @MaDH";
                SqlDataAdapter da = new SqlDataAdapter(queryCT, conn);
                da.SelectCommand.Parameters.AddWithValue("@MaDH", maDH);
                DataTable dtCT = new DataTable();
                da.Fill(dtCT);
                gvChiTietSP.DataSource = dtCT;
                gvChiTietSP.DataBind();

                pnlChiTiet.Visible = true;
            }
        }

        // Nút tìm kiếm
        protected void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadDonHang(txtTimKiem.Text.Trim());
        }

        // Nút xác nhận đơn
        protected void btnXuLyTrangThai_Click(object sender, EventArgs e)
        {
            string maDH = lblMaDH.Text;
            if (string.IsNullOrEmpty(maDH)) return;

            string trangThaiHienTai = lblTrangThai.Text;
            string trangThaiMoi = "";

            switch (trangThaiHienTai)
            {
                case "Chờ xử lý":
                    trangThaiMoi = "Đã xác nhận";
                    break;
                case "Đã xác nhận":
                    trangThaiMoi = "Đang vận chuyển";
                    break;
                case "Đang vận chuyển":
                    trangThaiMoi = "Đã giao hàng";
                    break;
            }

            if (!string.IsNullOrEmpty(trangThaiMoi))
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE DonHang SET TrangThai = @TrangThai WHERE MaDH = @MaDH";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@TrangThai", trangThaiMoi);
                    cmd.Parameters.AddWithValue("@MaDH", maDH);
                    cmd.ExecuteNonQuery();
                }
            }

            LoadDonHang();
            LoadChiTietDonHang(maDH);
        }
        protected void btnHuyDon_Click(object sender, EventArgs e)
        {
            string maDH = lblMaDH.Text;
            if (string.IsNullOrEmpty(maDH)) return;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE DonHang SET TrangThai = N'Đã hủy' WHERE MaDH = @MaDH";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaDH", maDH);
                cmd.ExecuteNonQuery();
            }

            LoadDonHang();
            LoadChiTietDonHang(maDH);
        }

    }
}
