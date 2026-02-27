using System;
using System.Data.SqlClient;
using System.Web.UI.HtmlControls;
using System.Configuration;
using System.Web.UI;
using System.Web;

namespace DoAnCDIO3
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        string connectionString = @"Data Source=localhost;Initial Catalog=QLBanGiay;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDanhMuc();

                // Kiểm tra nếu đã đăng nhập thì hiển thị tên người dùng
                if (Session["MaND"] != null)
                {
                    HienThiTenNguoiDung();
                }
            }
        }

        private void LoadDanhMuc()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT MaDM, TenDM FROM DanhMuc";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string maDM = reader["MaDM"].ToString();
                    string tenDM = reader["TenDM"].ToString();

                    HtmlGenericControl li = new HtmlGenericControl("li");
                    HtmlAnchor a = new HtmlAnchor
                    {
                        HRef = "~/page/SanPhamTheoDM.aspx?MaDM=" + maDM,
                        InnerText = tenDM
                    };
                    li.Controls.Add(a);
                    danhmucList.Controls.Add(li);
                }
                reader.Close();
            }
        }

        private void HienThiTenNguoiDung()
        {
            int maND = Convert.ToInt32(Session["MaND"]);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT HoTen FROM NguoiDung WHERE MaND = @MaND";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaND", maND);
                conn.Open();

                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    string hoTen = result.ToString();

                    // Gán tooltip và nội dung hiển thị
                    lblTenNguoiDung.ToolTip = hoTen;
                    lblTenNguoiDung.Text = $"<a href='ThongTinDonHang.aspx' title='{hoTen}'><span class='glyphicon glyphicon-user'></span></a>";
                }
            }
        }

        protected void btnDangXuat_Click(object sender, EventArgs e)
        {
            Session.Clear(); // Xóa toàn bộ session
            Session.Abandon(); // Hủy session
            Response.Redirect("~/page/DangNhap.aspx"); // Quay lại trang đăng nhập
        }

        // 🔎 Hàm xử lý tìm kiếm sản phẩm
        protected void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();

            if (!string.IsNullOrEmpty(keyword))
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string sql = "SELECT COUNT(*) FROM SanPham WHERE TenSP LIKE @keyword";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();

                    if (count > 0)
                    {
                        // Nếu tìm thấy -> chuyển sang trang tìm kiếm với keyword
                        Response.Redirect("~/page/TimKiem.aspx?keyword=" + Server.UrlEncode(keyword));
                    }
                    else
                    {
                        // Nếu không thấy -> vẫn chuyển sang trang tìm kiếm nhưng kèm cờ báo lỗi
                        Response.Redirect("~/page/TimKiem.aspx?keyword=" + Server.UrlEncode(keyword) + "&notfound=true");
                    }
                }
            }
        }
    }
}
