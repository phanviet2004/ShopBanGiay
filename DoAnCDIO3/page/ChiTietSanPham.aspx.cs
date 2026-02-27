using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DoAnCDIO3.page
{
    public partial class ChiTietSanPham : Page
    {
        // Thay chuỗi kết nối nếu khác môi trường của bạn
        private readonly string stcn = @"Data Source=LAPTOP-0AQCT8GT\SQLEXPRESS;Initial Catalog=QLBanGiay;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string maSP = Request.QueryString["masp"];
                if (!string.IsNullOrEmpty(maSP))
                {
                    LoadChiTietSanPham(maSP);
                }
                else
                {
                    lblThongBao.Text = "Không tìm thấy sản phẩm.";
                }
            }
        }

        // Load sản phẩm (và trung bình sao) rồi bind DataList
        private void LoadChiTietSanPham(string maSP)
        {
            string query = @"
                SELECT sp.MaSP, sp.TenSP, sp.MoTa, sp.Gia, sp.Size, sp.MauSac, sp.HinhAnh,
                       ISNULL(AVG(CAST(dg.SoSao AS FLOAT)), 0) AS AvgRating
                FROM SanPham sp
                LEFT JOIN DanhGia dg ON sp.MaSP = dg.MaSP
                WHERE sp.MaSP = @MaSP
                GROUP BY sp.MaSP, sp.TenSP, sp.MoTa, sp.Gia, sp.Size, sp.MauSac, sp.HinhAnh";

            using (SqlConnection conn = new SqlConnection(stcn))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@MaSP", maSP);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count == 0)
                {
                    lblThongBao.Text = "Sản phẩm không tồn tại.";
                    dlChiTiet.DataSource = null;
                    dlChiTiet.DataBind();
                    return;
                }

                dlChiTiet.DataSource = dt;
                dlChiTiet.DataBind();
                // Repeater đánh giá sẽ được load trong dlChiTiet_ItemDataBound
            }
        }

        // Handler ItemDataBound: load repeater đánh giá cho từng item
        protected void dlChiTiet_ItemDataBound(object sender, DataListItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                DataRowView drv = (DataRowView)e.Item.DataItem;
                string maSP = drv["MaSP"].ToString();

                Repeater rptDanhGia = e.Item.FindControl("rptDanhGia") as Repeater;
                if (rptDanhGia != null)
                {
                    LoadDanhGia(maSP, rptDanhGia);
                }
            }
        }

        // Tạo HTML cho sao (full, half, empty)
        protected string GetStarsHtml(double avg)
        {
            int fullStars = (int)Math.Floor(avg);
            bool half = avg - fullStars >= 0.25 && avg - fullStars < 0.75;
            int emptyStars = 5 - fullStars - (half ? 1 : 0);

            var sb = new StringBuilder();
            for (int i = 0; i < fullStars; i++) sb.Append("<i class='fa fa-star'></i>");
            if (half) sb.Append("<i class='fa fa-star-half-alt'></i>");
            for (int i = 0; i < emptyStars; i++) sb.Append("<i class='fa-regular fa-star'></i>");
            return sb.ToString();
        }

        // Thêm vào giỏ hàng (từ DataList)
        protected void ThemVaoGio_Command(object sender, CommandEventArgs e)
        {
            if (Session["MaND"] == null)
            {
                ClientScript.RegisterStartupScript(GetType(), "alert", "alert('Vui lòng đăng nhập để thêm vào giỏ hàng.');", true);
                return;
            }

            string maSP = e.CommandArgument.ToString();
            int maND = Convert.ToInt32(Session["MaND"]);

            DataListItem item = (DataListItem)((LinkButton)sender).NamingContainer;
            TextBox txtSoLuong = item.FindControl("txtSoLuong") as TextBox;

            int soLuong = 1;
            if (txtSoLuong != null) int.TryParse(txtSoLuong.Text, out soLuong);
            if (soLuong <= 0) soLuong = 1;

            using (SqlConnection conn = new SqlConnection(stcn))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    // Lấy hoặc tạo MaGioHang
                    string queryGH = "SELECT MaGioHang FROM GioHang WHERE MaND = @MaND";
                    using (SqlCommand cmdGH = new SqlCommand(queryGH, conn, transaction))
                    {
                        cmdGH.Parameters.AddWithValue("@MaND", maND);
                        object result = cmdGH.ExecuteScalar();
                        int MaGioHang;
                        if (result == null)
                        {
                            string insertGH = "INSERT INTO GioHang (MaND, NgayTao) OUTPUT INSERTED.MaGioHang VALUES (@MaND, GETDATE())";
                            using (SqlCommand cmdInsertGH = new SqlCommand(insertGH, conn, transaction))
                            {
                                cmdInsertGH.Parameters.AddWithValue("@MaND", maND);
                                MaGioHang = (int)cmdInsertGH.ExecuteScalar();
                            }
                        }
                        else MaGioHang = Convert.ToInt32(result);

                        // thêm/update ChiTietGioHang
                        string checkCT = "SELECT SoLuong FROM ChiTietGioHang WHERE MaGioHang = @MaGioHang AND MaSP = @MaSP";
                        using (SqlCommand cmdCheck = new SqlCommand(checkCT, conn, transaction))
                        {
                            cmdCheck.Parameters.AddWithValue("@MaGioHang", MaGioHang);
                            cmdCheck.Parameters.AddWithValue("@MaSP", maSP);
                            object existingQty = cmdCheck.ExecuteScalar();
                            if (existingQty != null)
                            {
                                int currentQty = Convert.ToInt32(existingQty);
                                string updateCT = "UPDATE ChiTietGioHang SET SoLuong = @SoLuong WHERE MaGioHang = @MaGioHang AND MaSP = @MaSP";
                                using (SqlCommand cmdUpdate = new SqlCommand(updateCT, conn, transaction))
                                {
                                    cmdUpdate.Parameters.AddWithValue("@SoLuong", currentQty + soLuong);
                                    cmdUpdate.Parameters.AddWithValue("@MaGioHang", MaGioHang);
                                    cmdUpdate.Parameters.AddWithValue("@MaSP", maSP);
                                    cmdUpdate.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                string insertCT = "INSERT INTO ChiTietGioHang (MaGioHang, MaSP, SoLuong) VALUES (@MaGioHang, @MaSP, @SoLuong)";
                                using (SqlCommand cmdInsert = new SqlCommand(insertCT, conn, transaction))
                                {
                                    cmdInsert.Parameters.AddWithValue("@MaGioHang", MaGioHang);
                                    cmdInsert.Parameters.AddWithValue("@MaSP", maSP);
                                    cmdInsert.Parameters.AddWithValue("@SoLuong", soLuong);
                                    cmdInsert.ExecuteNonQuery();
                                }
                            }
                        }
                    }

                    transaction.Commit();
                    ClientScript.RegisterStartupScript(GetType(), "alert", "alert('Đã thêm vào giỏ hàng thành công.');", true);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    string error = ex.Message.Replace("'", "\\'").Replace("\"", "\\\"");
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('Lỗi khi thêm vào giỏ hàng: {error}');", true);
                }
            }
        }

        // Gửi đánh giá
        protected void GuiDanhGia_Command(object sender, CommandEventArgs e)
        {
            if (Session["MaND"] == null)
            {
                ClientScript.RegisterStartupScript(GetType(), "alert", "alert('Bạn cần đăng nhập để đánh giá.');", true);
                return;
            }

            int maND = Convert.ToInt32(Session["MaND"]);
            int maSP = Convert.ToInt32(e.CommandArgument);

            DataListItem item = (DataListItem)((LinkButton)sender).NamingContainer;

            // Lấy giá trị radio từ Request.Form (name = rating_<MaSP>)
            string selectedValue = Request.Form["rating_" + maSP];
            if (string.IsNullOrEmpty(selectedValue))
            {
                ClientScript.RegisterStartupScript(GetType(), "alert", "alert('Vui lòng chọn số sao.');", true);
                return;
            }

            int soSao = Convert.ToInt32(selectedValue);
            TextBox txtBinhLuan = item.FindControl("txtBinhLuan") as TextBox;
            string binhLuan = txtBinhLuan?.Text ?? "";

            using (SqlConnection conn = new SqlConnection(stcn))
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO DanhGia (MaND, MaSP, SoSao, BinhLuan, NgayDanhGia) VALUES (@MaND,@MaSP,@SoSao,@BinhLuan,GETDATE())",
                conn))
            {
                cmd.Parameters.AddWithValue("@MaND", maND);
                cmd.Parameters.AddWithValue("@MaSP", maSP);
                cmd.Parameters.AddWithValue("@SoSao", soSao);
                cmd.Parameters.AddWithValue("@BinhLuan", binhLuan);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            // Clear form field
            if (txtBinhLuan != null) txtBinhLuan.Text = "";

            // Reload toàn bộ chi tiết (để cập nhật AvgRating) — sẽ gọi ItemDataBound để reload danh sách đánh giá
            LoadChiTietSanPham(maSP.ToString());

            ClientScript.RegisterStartupScript(GetType(), "alert", "alert('Cảm ơn bạn đã đánh giá!');", true);
        }

        // Load danh sách đánh giá cho 1 sản phẩm vào repeater (rptDanhGia)
        private void LoadDanhGia(string maSP, Repeater rptDanhGia)
        {
            string sql = @"
                SELECT dg.SoSao, dg.BinhLuan, dg.NgayDanhGia, nd.HoTen
                FROM DanhGia dg
                INNER JOIN NguoiDung nd ON dg.MaND = nd.MaND
                WHERE dg.MaSP = @MaSP
                ORDER BY dg.NgayDanhGia DESC";

            using (SqlConnection conn = new SqlConnection(stcn))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaSP", maSP);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                rptDanhGia.DataSource = dt;
                rptDanhGia.DataBind();
            }
        }
    }
}
