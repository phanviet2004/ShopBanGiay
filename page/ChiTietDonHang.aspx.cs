using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace DoAnCDIO3.page
{
    public partial class ChiTietDonHang : System.Web.UI.Page
    {
        string connectionString = @"Data Source=localhost;Initial Catalog=QLBanGiay;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["MaDH"] != null)
                {
                    int maDH = int.Parse(Request.QueryString["MaDH"]);
                    HienThiChiTietDonHang(maDH);
                    HienThiTongTien(maDH);
                    HienThiTrangThai(maDH);
                }
                
            }
        }

        private void HienThiChiTietDonHang(int maDH)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT sp.TenSP, ctdh.SoLuong, ctdh.DonGia, (ctdh.SoLuong * ctdh.DonGia) AS ThanhTien
                    FROM ChiTietDonHang ctdh
                    JOIN SanPham sp ON ctdh.MaSP = sp.MaSP
                    WHERE ctdh.MaDH = @MaDH";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaDH", maDH);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvChiTietDonHang.DataSource = dt;
                gvChiTietDonHang.DataBind();
            }
        }

        private void HienThiTongTien(int maDH)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT SUM(ctdh.SoLuong * ctdh.DonGia) AS TongTien
            FROM ChiTietDonHang ctdh
            WHERE ctdh.MaDH = @MaDH";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaDH", maDH);

                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result != DBNull.Value && result != null)
                {
                    decimal tongTien = Convert.ToDecimal(result);
                    lblTongTien.Text = "Tổng tiền: " + tongTien.ToString("N0") + " đ";
                }
                else
                {
                    lblTongTien.Text = "Tổng tiền: 0 đ";
                }
            }
        }
        private void HienThiTrangThai(int maDH)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT TrangThai FROM DonHang WHERE MaDH = @MaDH";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaDH", maDH);

                conn.Open();
                object result = cmd.ExecuteScalar();

                if (result != DBNull.Value && result != null)
                {
                    string trangThai = result.ToString();
                    lblTrangThai.Text = "Trạng thái: " + trangThai;

                    // Reset class trước
                    lblTrangThai.CssClass = "order-status";

                    // Đồng bộ màu theo trạng thái như QLDonHang
                    switch (trangThai)
                    {
                        case "Chờ xử lý":
                            lblTrangThai.CssClass += " status-pending";   // xanh lá
                            break;

                        case "Đã xác nhận":
                            lblTrangThai.CssClass += " status-confirmed"; // vàng
                            break;

                        case "Đang vận chuyển":
                            lblTrangThai.CssClass += " status-shipping";  // xanh dương nhạt
                            break;

                        case "Đã giao hàng":
                            lblTrangThai.CssClass += " status-delivered"; // xám
                            break;

                        case "Đã hủy":
                            lblTrangThai.CssClass += " status-cancel";    // xám
                            break;

                        default:
                            lblTrangThai.CssClass += " status-other";     // xám
                            break;
                    }
                }
                else
                {
                    lblTrangThai.Text = "Trạng thái: Chưa xác định";
                    lblTrangThai.CssClass = "order-status status-other";
                }
            }
        }




        protected void btnQuayLai_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/page/ThongTinDonHang.aspx");
        }
    }
}
