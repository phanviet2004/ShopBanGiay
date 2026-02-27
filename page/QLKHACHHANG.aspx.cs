using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace DoAnCDIO3.page
{
    public partial class QLKHACHHANG : System.Web.UI.Page
    {
        string connectionString = @"Data Source=localhost;Initial Catalog=QLBanGiay;Integrated Security=True";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadData();
            }
        }

        protected void gvKhachHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            var key = gvKhachHang.SelectedDataKey;
            if (key == null) return;

            txtMaKH.Text = key["MaND"]?.ToString();
            txtTenKH.Text = key["HoTen"]?.ToString();
            txtDiaChi.Text = key["DiaChi"]?.ToString();
            txtSDT.Text = key["SoDienThoai"]?.ToString();
            txtEmail.Text = key["Email"]?.ToString();
        }



        // ✅ Hàm load dữ liệu khách hàng
        private void LoadData(string keyword = "")
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT MaND, HoTen, SoDienThoai, Email, DiaChi 
                         FROM NguoiDung WHERE MaQuyen = 'PQ03'";

                // Luôn chuẩn bị SqlCommand để dễ thêm tham số
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    query += @" WHERE CAST(MaND AS NVARCHAR) LIKE @keyword
                        OR HoTen LIKE @keyword
                        OR SoDienThoai LIKE @keyword
                        OR Email LIKE @keyword
                        OR DiaChi LIKE @keyword";

                    cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                }

                cmd.CommandText = query;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvKhachHang.DataSource = dt;
                gvKhachHang.DataBind();
            }
        }


        protected void btnCapNhat_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "";

                // Nếu txtMaKH có giá trị thì là Update, ngược lại là Insert
                if (!string.IsNullOrEmpty(txtMaKH.Text))
                {
                    query = @"UPDATE NguoiDung 
                      SET HoTen = @HoTen, 
                          Email = @Email, 
                          SoDienThoai = @SoDienThoai, 
                          DiaChi = @DiaChi
                      WHERE MaND = @MaND";
                }
                else
                {
                    query = @"INSERT INTO NguoiDung(HoTen, Email, MatKhau, SoDienThoai, DiaChi) 
                      VALUES(@HoTen, @Email, @MatKhau, @SoDienThoai, @DiaChi)";
                }

                SqlCommand cmd = new SqlCommand(query, conn);

                // Thêm tham số chung
                cmd.Parameters.AddWithValue("@HoTen", txtTenKH.Text);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@SoDienThoai", txtSDT.Text);
                cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);

                // Nếu là Update thì cần MaND
                if (!string.IsNullOrEmpty(txtMaKH.Text))
                {
                    cmd.Parameters.AddWithValue("@MaND", txtMaKH.Text);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@MatKhau", "123456"); // mặc định cho khách mới
                }

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            Response.Write("<script>alert('Đã cập nhật thông tin khách hàng!');</script>");
            LoadData();
        }


        // gọi lại hàm load
        protected void gvKhachHang_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvKhachHang.PageIndex = e.NewPageIndex;
            LoadData(txtSearch.Text.Trim());
        }

        // ✅ Nút Hủy
        protected void btnHuy_Click(object sender, EventArgs e)
        {
            txtMaKH.Text = "";
            txtTenKH.Text = "";
            txtSDT.Text = "";
            txtEmail.Text = "";
            txtDiaChi.Text = "";

        }


        // ✅ Nút Thêm mới
        protected void btnLuu_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "";

                if (!string.IsNullOrEmpty(txtMaKH.Text))
                {
                    // Nếu có mã KH => UPDATE
                    query = @"UPDATE NguoiDung 
                      SET HoTen = @HoTen, 
                          Email = @Email, 
                          SoDienThoai = @SoDienThoai, 
                          DiaChi = @DiaChi
                      WHERE MaND = @MaND";
                }
                else
                {
                    // Nếu chưa có mã KH => INSERT (SQL tự tăng MaND)
                    query = @"INSERT INTO NguoiDung(HoTen, Email, MatKhau, SoDienThoai, DiaChi) 
                      VALUES(@HoTen, @Email, @MatKhau, @SoDienThoai, @DiaChi)";
                }

                SqlCommand cmd = new SqlCommand(query, conn);

                // Thêm tham số
                cmd.Parameters.AddWithValue("@HoTen", txtTenKH.Text);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@SoDienThoai", txtSDT.Text);
                cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);

                if (!string.IsNullOrEmpty(txtMaKH.Text))
                {
                    cmd.Parameters.AddWithValue("@MaND", txtMaKH.Text);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@MatKhau", "123456"); // mật khẩu mặc định
                }

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            Response.Write("<script>alert('Đã lưu thông tin khách hàng!');</script>");
            LoadData();
        }

        // ✅ Nút Xóa (dùng GridView chọn 1 dòng)
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (gvKhachHang.SelectedDataKey != null)
            {
                string maKH = gvKhachHang.SelectedDataKey.Value.ToString();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM NguoiDung WHERE MaND = @MaND";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaND", maKH);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                Response.Write("<script>alert('Đã xóa khách hàng!');</script>");
                LoadData();
            }
            else
            {
                Response.Write("<script>alert('Vui lòng chọn khách hàng trước khi xóa!');</script>");
            }
        }

        // ✅ Nút Tìm kiếm
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            LoadData(keyword);
        }

        // ✅ Nút Xuất file (chưa làm, bạn tự bổ sung)
        protected void btnExport_Click(object sender, EventArgs e)
        {
            Response.Write("<script>alert('Chức năng xuất file đang được phát triển!');</script>");
        }
    }
}
