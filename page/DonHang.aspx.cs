using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace DoAnCDIO3.page
{
    public partial class DonHang : System.Web.UI.Page
    {
        string connectionString = @"Data Source=localhost;Initial Catalog=QLBanGiay;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["MaND"] == null)
                {
                    Response.Redirect("~/page/DangNhap.aspx");
                    return;
                }

                LoadThongTinNguoiDung();
                LoadDuLieuMua();
            }
        }

        private void LoadThongTinNguoiDung()
        {
            string maND = Session["MaND"].ToString();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT HoTen, SoDienThoai, DiaChi FROM NguoiDung WHERE MaND = @MaND";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaND", maND);
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    txtHoTen.Text = dr["HoTen"].ToString();
                    txtSoDienThoai.Text = dr["SoDienThoai"].ToString();
                    txtDiaChi.Text = dr["DiaChi"].ToString();
                }
            }
        }

        private void LoadDuLieuMua()
        {
            DataTable dt = Session["GioHangMua"] as DataTable;
            if (dt != null && dt.Rows.Count > 0)
            {
                gvXacNhan.DataSource = dt;
                gvXacNhan.DataBind();

                decimal tongTien = 0;
                foreach (DataRow row in dt.Rows)
                {
                    decimal gia = Convert.ToDecimal(row["Gia"]);
                    int soLuong = Convert.ToInt32(row["SoLuong"]);
                    tongTien += gia * soLuong;
                }
                lblTongTien.Text = "Tổng tiền: " + tongTien.ToString("N0") + " VNĐ";
                ViewState["TongTien"] = tongTien;
            }
            else
            {
                ShowToast("Giỏ hàng đang trống, vui lòng thêm sản phẩm!", "warning", "GioHang.aspx");
            }
        }

        protected void btnHuy_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/page/GioHang.aspx");
        }

        protected void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            DataTable dt = Session["GioHangMua"] as DataTable;
            if (dt == null || dt.Rows.Count == 0)
            {
                ShowToast("Giỏ hàng đang trống!", "warning", "GioHang.aspx");
                return;
            }

            string maND = Session["MaND"].ToString();
            string phuongThuc = ddlThanhToan.SelectedValue;
            decimal tongTien = Convert.ToDecimal(ViewState["TongTien"]);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    // 1️⃣ Cập nhật thông tin người dùng
                    string updateND = @"UPDATE NguoiDung 
                                SET HoTen=@HoTen, SoDienThoai=@SDT, DiaChi=@DiaChi 
                                WHERE MaND=@MaND";
                    using (SqlCommand cmdUpdate = new SqlCommand(updateND, conn, tran))
                    {
                        cmdUpdate.Parameters.AddWithValue("@HoTen", txtHoTen.Text.Trim());
                        cmdUpdate.Parameters.AddWithValue("@SDT", txtSoDienThoai.Text.Trim());
                        cmdUpdate.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text.Trim());
                        cmdUpdate.Parameters.AddWithValue("@MaND", maND);
                        cmdUpdate.ExecuteNonQuery();
                    }

                    // 2️⃣ Thêm đơn hàng
                    string insertDonHang = @"INSERT INTO DonHang 
                                     (MaND, NgayDat, TrangThai, TongTien, PhuongThucThanhToan) 
                                     OUTPUT INSERTED.MaDH
                                     VALUES (@MaND, GETDATE(), N'Chờ xử lý', @TongTien, @PTTT)";
                    int maDonHang;
                    using (SqlCommand cmdDonHang = new SqlCommand(insertDonHang, conn, tran))
                    {
                        cmdDonHang.Parameters.AddWithValue("@MaND", maND);
                        cmdDonHang.Parameters.AddWithValue("@TongTien", tongTien);
                        cmdDonHang.Parameters.AddWithValue("@PTTT", phuongThuc);
                        maDonHang = (int)cmdDonHang.ExecuteScalar();
                    }

                    // 3️⃣ Thêm chi tiết đơn hàng
                    foreach (DataRow row in dt.Rows)
                    {
                        string maSP = row["MaSP"].ToString();
                        int soLuong = Convert.ToInt32(row["SoLuong"]);
                        decimal donGia = Convert.ToDecimal(row["Gia"]);
                        string size = row["Size"].ToString(); // Lấy size từ giỏ hàng

                        string insertCTDH = @"INSERT INTO ChiTietDonHang (MaDH, MaSP, SoLuong, DonGia, Size)
                          VALUES (@MaDH, @MaSP, @SL, @DG, @Size)";
                        using (SqlCommand cmdCTDH = new SqlCommand(insertCTDH, conn, tran))
                        {
                            cmdCTDH.Parameters.AddWithValue("@MaDH", maDonHang);
                            cmdCTDH.Parameters.AddWithValue("@MaSP", maSP);
                            cmdCTDH.Parameters.AddWithValue("@SL", soLuong);
                            cmdCTDH.Parameters.AddWithValue("@DG", donGia);
                            cmdCTDH.Parameters.AddWithValue("@Size", size);
                            cmdCTDH.ExecuteNonQuery();
                        }
                    }


                    // 4️⃣ Xóa sản phẩm đã mua khỏi giỏ hàng
                    foreach (DataRow row in dt.Rows)
                    {
                        string maSP = row["MaSP"].ToString();

                        string deleteCTGH = @"DELETE FROM ChiTietGioHang 
                                              WHERE MaSP = @MaSP 
                                              AND MaGioHang IN (SELECT MaGioHang FROM GioHang WHERE MaND = @MaND)";
                        using (SqlCommand cmdDelCT = new SqlCommand(deleteCTGH, conn, tran))
                        {
                            cmdDelCT.Parameters.AddWithValue("@MaSP", maSP);
                            cmdDelCT.Parameters.AddWithValue("@MaND", maND);
                            cmdDelCT.ExecuteNonQuery();
                        }
                    }

                    // Nếu giỏ hàng rỗng thì xóa luôn bản ghi giỏ hàng
                    string checkGH = "SELECT COUNT(*) FROM ChiTietGioHang WHERE MaGioHang IN (SELECT MaGioHang FROM GioHang WHERE MaND = @MaND)";
                    using (SqlCommand cmdCheck = new SqlCommand(checkGH, conn, tran))
                    {
                        cmdCheck.Parameters.AddWithValue("@MaND", maND);
                        int count = (int)cmdCheck.ExecuteScalar();

                        if (count == 0)
                        {
                            string deleteGioHang = "DELETE FROM GioHang WHERE MaND = @MaND";
                            using (SqlCommand cmdDelGH = new SqlCommand(deleteGioHang, conn, tran))
                            {
                                cmdDelGH.Parameters.AddWithValue("@MaND", maND);
                                cmdDelGH.ExecuteNonQuery();
                            }
                        }
                    }

                    // 5️⃣ Commit transaction
                    tran.Commit();
                    Session["GioHangMua"] = null;
                    ShowToast("Mua hàng thành công! Cảm ơn bạn.", "success", "Default.aspx");
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    ShowToast("Lỗi hệ thống: " + ex.Message, "error");
                }
            }
        }

        // Hàm ShowToast dùng SweetAlert2
        // Hàm ShowAlert dùng SweetAlert2 (popup)
        private void ShowToast(string message, string type, string redirectUrl = "")
        {
            message = message.Replace("'", "\\'").Replace(Environment.NewLine, " ");

            string script = $@"
        Swal.fire({{
          icon: '{type}',
          title: '{message}',
          text: '',
          confirmButtonText: 'OK',
          confirmButtonColor: '#6c5ce7'
        }}).then((result) => {{
            if (result.isConfirmed) {{
                {(string.IsNullOrEmpty(redirectUrl) ? "" : $"window.location='{redirectUrl}';")}
            }}
        }});";

            ScriptManager.RegisterStartupScript(this, GetType(), Guid.NewGuid().ToString(), script, true);
        }

    }
}
