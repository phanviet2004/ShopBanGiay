using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.Configuration;
using System.Web.UI;

namespace DoAnCDIO3
{
    public partial class admin : System.Web.UI.MasterPage
    {
        string connectionString = @"Data Source=localhost;Initial Catalog=QLBanGiay;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Load tên người dùng
                if (Session["TenDangNhap"] != null)
                {
                    lblTenNguoiDung.Text = Session["TenDangNhap"].ToString();
                }
                else
                {
                    lblTenNguoiDung.Text = "Admin";
                }

                // Load thông báo
                LoadThongBao();
            }
        }

        private void LoadThongBao()
        {
            var dsThongBao = new StringBuilder();
            int soThongBao = 0;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // 1. Đơn hàng mới (TrangThai = "Chưa xử lý")
                string sqlDonHang = "SELECT MaDH FROM DonHang WHERE TrangThai = N'Chờ xử lý'";
                SqlCommand cmdDH = new SqlCommand(sqlDonHang, conn);
                SqlDataReader readerDH = cmdDH.ExecuteReader();
                while (readerDH.Read())
                {
                    int maDH = Convert.ToInt32(readerDH["MaDH"]);
                    soThongBao++;
                    dsThongBao.Append($@"<a href='QLDonHang.aspx?MaDH={maDH}'>
                        <i class='fas fa-shopping-cart text-primary me-2'></i>
                        Đơn hàng #{maDH} mới</a>");
                }
                readerDH.Close();

                // 2. Sản phẩm tồn kho < 5
                string sqlSanPham = "SELECT MaSP, TenSP, SoLuong FROM SanPham WHERE SoLuong < 5";
                SqlCommand cmdSP = new SqlCommand(sqlSanPham, conn);
                SqlDataReader readerSP = cmdSP.ExecuteReader();
                while (readerSP.Read())
                {
                    int maSP = Convert.ToInt32(readerSP["MaSP"]);
                    string tenSP = readerSP["TenSP"].ToString();
                    int soLuong = Convert.ToInt32(readerSP["SoLuong"]);

                    soThongBao++;
                    dsThongBao.Append($@"<a href='QLSANPHAM.aspx?MaSP={maSP}'>
                        <i class='fas fa-box text-danger me-2'></i>
                        {tenSP} sắp hết hàng ({soLuong} sp)</a>");
                }
                readerSP.Close();

                conn.Close();
            }

            // Gán kết quả ra giao diện
            if (soThongBao > 0)
            {
                badgeThongBao.InnerText = soThongBao.ToString();
                badgeThongBao.Visible = true;
                dropdownThongBao.InnerHtml = dsThongBao.ToString();
            }
            else
            {
                badgeThongBao.Visible = false;
                dropdownThongBao.InnerHtml = "<a href='#'>Không có thông báo nào</a>";
            }
        }

        protected void btnDangXuat_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/page/DangNhap.aspx");
        }
    }
}
