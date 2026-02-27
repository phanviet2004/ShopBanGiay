using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DoAnCDIO3.page
{
    public partial class QLNhanVien : System.Web.UI.Page
    {
        string connectionString = @"Data Source=localhost;Initial Catalog=QLBanGiay;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadData();
            }
        }

        protected void gvNhanVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow row = gvNhanVien.SelectedRow;

            txtMaNV.Text = gvNhanVien.SelectedDataKey.Value.ToString(); // MaND
            txtTenNV.Text = row.Cells[2].Text;
            txtSDT.Text = row.Cells[3].Text;
            txtEmail.Text = row.Cells[4].Text;
            txtDiaChi.Text = row.Cells[5].Text;
        }

        // ✅ Load danh sách nhân viên
        private void LoadData(string keyword = "")
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT MaND, HoTen, Email, SoDienThoai, DiaChi FROM NguoiDung WHERE MaQuyen = 'NV'";

                if (!string.IsNullOrEmpty(keyword))
                {
                    query += " AND (HoTen LIKE @keyword OR SoDienThoai LIKE @keyword OR Email LIKE @keyword)";
                }

                SqlDataAdapter da = new SqlDataAdapter(query, conn);

                if (!string.IsNullOrEmpty(keyword))
                {
                    da.SelectCommand.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
                }

                DataTable dt = new DataTable();
                da.Fill(dt);

                gvNhanVien.DataSource = dt;
                gvNhanVien.DataBind();
            }
        }

        // ✅ Nút Cập nhật
        protected void btnCapNhat_Click(object sender, EventArgs e)
        {
            string query = @"UPDATE NguoiDung 
                     SET HoTen = @HoTen, 
                         Email = @Email, 
                         SoDienThoai = @SoDienThoai, 
                         DiaChi = @DiaChi, 
                         MatKhau = @MatKhau
                     WHERE MaND = @MaND";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // Gán giá trị từ textbox
                    cmd.Parameters.AddWithValue("@HoTen", txtTenNV.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@SoDienThoai", txtSDT.Text.Trim());
                    cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text.Trim());

                    // Nếu có textbox mật khẩu thì lấy, không thì gán mặc định
                    if (!string.IsNullOrEmpty(txtMatKhau.Text.Trim()))
                        cmd.Parameters.AddWithValue("@MatKhau", txtMatKhau.Text.Trim());
                    else
                        cmd.Parameters.AddWithValue("@MatKhau", "123456");

                    // MaND lấy từ textbox ẩn hoặc GridView
                    cmd.Parameters.AddWithValue("@MaND", txtMaNV.Text.Trim());

                    try
                    {
                        conn.Open();
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            Response.Write("<script>alert('Cập nhật thành công!');</script>");
                            LoadData();
                        }
                        else
                        {
                            Response.Write("<script>alert('Không tìm thấy nhân viên để cập nhật!');</script>");
                        }
                    }
                    catch (Exception ex)
                    {
                        Response.Write("<script>alert('Lỗi: " + ex.Message + "');</script>");
                    }
                }
            }
        }


        // ✅ Nút Hủy
        protected void btnHuy_Click(object sender, EventArgs e)
        {
            txtMaNV.Text = "";
            txtTenNV.Text = "";
            txtSDT.Text = "";
            txtEmail.Text = "";
            txtDiaChi.Text = "";
        }

        // ✅ Nút Thêm mới
        protected void btnNew_Click(object sender, EventArgs e)
        {
            txtMaNV.Text = "";
            txtTenNV.Text = "";
            txtSDT.Text = "";
            txtEmail.Text = "";
            txtDiaChi.Text = "";
        }

        // ✅ Nút Lưu
        protected void btnLuu_Click(object sender, EventArgs e)
        {
            string query = @"INSERT INTO NguoiDung (MaQuyen, HoTen, Email, MatKhau, SoDienThoai, DiaChi) 
                 VALUES (@MaQuyen, @HoTen, @Email, @MatKhau, @SoDienThoai, @DiaChi)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // Gán giá trị tham số
                    cmd.Parameters.AddWithValue("@MaQuyen", "NV");
                    cmd.Parameters.AddWithValue("@HoTen", txtTenNV.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@SoDienThoai", txtSDT.Text.Trim());
                    cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text.Trim());

                    // Nếu có nhập mật khẩu thì lấy, không thì default = 123456
                    if (!string.IsNullOrEmpty(txtMatKhau.Text.Trim()))
                        cmd.Parameters.AddWithValue("@MatKhau", txtMatKhau.Text.Trim());
                    else
                        cmd.Parameters.AddWithValue("@MatKhau", "123456");

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();

                        Response.Write("<script>alert('Đã lưu thông tin nhân viên!');</script>");
                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        Response.Write("<script>alert('Lỗi: " + ex.Message + "');</script>");
                    }
                }
            }
        }


        // ✅ Nút Xóa
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (gvNhanVien.SelectedDataKey != null)
            {
                string maNV = gvNhanVien.SelectedDataKey.Value.ToString();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM NguoiDung WHERE MaND = @MaND AND MaQuyen = 'NV'";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaND", maNV);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                Response.Write("<script>alert('Đã xóa nhân viên!');</script>");
                LoadData();
            }
            else
            {
                Response.Write("<script>alert('Vui lòng chọn nhân viên trước khi xóa!');</script>");
            }
        }

        // ✅ Nút Tìm kiếm
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            LoadData(keyword);
        }
        protected void btnTinhLuong_Click(object sender, EventArgs e)
        {
            try
            {
                decimal luongCoBan = string.IsNullOrEmpty(txtLuongCoBan.Text) ? 0 : decimal.Parse(txtLuongCoBan.Text);
                int ngayCong = string.IsNullOrEmpty(txtNgayCong.Text) ? 0 : int.Parse(txtNgayCong.Text);
                decimal phuCap = string.IsNullOrEmpty(txtPhuCap.Text) ? 0 : decimal.Parse(txtPhuCap.Text);
                decimal thuong = string.IsNullOrEmpty(txtThuong.Text) ? 0 : decimal.Parse(txtThuong.Text);
                decimal khauTru = string.IsNullOrEmpty(txtKhauTru.Text) ? 0 : decimal.Parse(txtKhauTru.Text);

                // Giả sử 26 ngày công chuẩn
                decimal tongLuong = (luongCoBan * ngayCong / 26) + phuCap + thuong - khauTru;

                lblTongLuong.Text = "👉 Tổng lương: " + tongLuong.ToString("N0") + " VNĐ";
            }
            catch (Exception ex)
            {
                lblTongLuong.Text = "Lỗi: " + ex.Message;
            }
        }
        // ✅ Nút Xuất file (chưa làm)
        protected void btnExport_Click(object sender, EventArgs e)
        {
            Response.Write("<script>alert('Chức năng xuất file đang phát triển!');</script>");
        }
    }
}
