using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DoAnCDIO3.page
{
    public partial class TimKiem : Page
    {
        private readonly string stcn =
            @"Data Source=LAPTOP-0AQCT8GT\SQLEXPRESS;Initial Catalog=QLBanGiay;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string keyword = Request.QueryString["keyword"];
                if (!string.IsNullOrEmpty(keyword)) LoadKetQua(keyword);
            }
        }

        private void LoadKetQua(string keyword)
        {
            const string sql = @"
    SELECT sp.MaSP, sp.TenSP, sp.MoTa, sp.Gia, sp.Size, sp.MauSac, sp.HinhAnh,
           ISNULL(AVG(CAST(dg.SoSao AS FLOAT)), 0) AS AvgRating
    FROM SanPham sp
    LEFT JOIN DanhGia dg ON sp.MaSP = dg.MaSP
    WHERE LOWER(sp.TenSP) LIKE @keyword
    GROUP BY sp.MaSP, sp.TenSP, sp.MoTa, sp.Gia, sp.Size, sp.MauSac, sp.HinhAnh";


            using (SqlConnection conn = new SqlConnection(stcn))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@keyword", "%" + keyword.ToLower() + "%");
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dlKetQua.DataSource = dt;
                dlKetQua.DataBind();
                lblKetQua.Text = dt.Rows.Count == 0 ? "Không tìm thấy sản phẩm nào." : "";
            }
        }

        // render sao trung bình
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

        // thêm giỏ hàng
        protected void ThemVaoGio_Command(object sender, CommandEventArgs e)
        {
            if (Session["MaND"] == null)
            {
                ClientScript.RegisterStartupScript(GetType(), "alert",
                    "alert('Vui lòng đăng nhập để thêm vào giỏ hàng.');", true);
                return;
            }

            string maSP = e.CommandArgument.ToString();
            int maND = Convert.ToInt32(Session["MaND"]);
            var btn = (LinkButton)sender;
            var item = (DataListItem)btn.NamingContainer;
            var txtSoLuong = (TextBox)item.FindControl("txtSoLuong");
            int soLuong = 1;
            if (txtSoLuong != null) int.TryParse(txtSoLuong.Text, out soLuong);
            if (soLuong <= 0) soLuong = 1;

            using (SqlConnection conn = new SqlConnection(stcn))
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    // lấy hoặc tạo giỏ
                    int maGioHang;
                    string queryGH = "SELECT MaGioHang FROM GioHang WHERE MaND = @MaND";
                    using (SqlCommand cmdGH = new SqlCommand(queryGH, conn, tran))
                    {
                        cmdGH.Parameters.AddWithValue("@MaND", maND);
                        object result = cmdGH.ExecuteScalar();
                        if (result == null)
                        {
                            string insertGH = "INSERT INTO GioHang (MaND, NgayTao) OUTPUT INSERTED.MaGioHang VALUES (@MaND, GETDATE())";
                            using (SqlCommand cmdInsert = new SqlCommand(insertGH, conn, tran))
                            {
                                cmdInsert.Parameters.AddWithValue("@MaND", maND);
                                maGioHang = (int)cmdInsert.ExecuteScalar();
                            }
                        }
                        else maGioHang = Convert.ToInt32(result);
                    }

                    // chi tiết
                    string checkCT = "SELECT SoLuong FROM ChiTietGioHang WHERE MaGioHang=@MaGioHang AND MaSP=@MaSP";
                    using (SqlCommand cmdCheck = new SqlCommand(checkCT, conn, tran))
                    {
                        cmdCheck.Parameters.AddWithValue("@MaGioHang", maGioHang);
                        cmdCheck.Parameters.AddWithValue("@MaSP", maSP);
                        object existingQty = cmdCheck.ExecuteScalar();
                        if (existingQty != null)
                        {
                            string update = "UPDATE ChiTietGioHang SET SoLuong=@SoLuong WHERE MaGioHang=@MaGioHang AND MaSP=@MaSP";
                            using (SqlCommand cmdUp = new SqlCommand(update, conn, tran))
                            {
                                cmdUp.Parameters.AddWithValue("@SoLuong", Convert.ToInt32(existingQty) + soLuong);
                                cmdUp.Parameters.AddWithValue("@MaGioHang", maGioHang);
                                cmdUp.Parameters.AddWithValue("@MaSP", maSP);
                                cmdUp.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            string insert = "INSERT INTO ChiTietGioHang (MaGioHang, MaSP, SoLuong) VALUES (@MaGioHang,@MaSP,@SoLuong)";
                            using (SqlCommand cmdIn = new SqlCommand(insert, conn, tran))
                            {
                                cmdIn.Parameters.AddWithValue("@MaGioHang", maGioHang);
                                cmdIn.Parameters.AddWithValue("@MaSP", maSP);
                                cmdIn.Parameters.AddWithValue("@SoLuong", soLuong);
                                cmdIn.ExecuteNonQuery();
                            }
                        }
                    }

                    tran.Commit();
                    ClientScript.RegisterStartupScript(GetType(), "alert", "alert('Đã thêm vào giỏ hàng.');", true);
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    ClientScript.RegisterStartupScript(GetType(), "alert",
                        $"alert('Lỗi: {ex.Message.Replace("'", "\\'")}');", true);
                }
            }
        }

        // gửi đánh giá
        protected void GuiDanhGia_Command(object sender, CommandEventArgs e)
        {
            if (Session["MaND"] == null)
            {
                ClientScript.RegisterStartupScript(GetType(), "alert", "alert('Bạn cần đăng nhập để đánh giá.');", true);
                return;
            }

            int maND = Convert.ToInt32(Session["MaND"]);
            int maSP = Convert.ToInt32(e.CommandArgument);
            var btn = (Control)sender;
            DataListItem item = (DataListItem)btn.NamingContainer;

            // lấy giá trị radio
            string selectedValue = Request.Form["rating_" + maSP];
            if (string.IsNullOrEmpty(selectedValue))
            {
                ClientScript.RegisterStartupScript(GetType(), "alert", "alert('Vui lòng chọn số sao.');", true);
                return;
            }

            int soSao = Convert.ToInt32(selectedValue);
            var txtBinhLuan = (TextBox)item.FindControl("txtBinhLuan");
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

            string keyword = Request.QueryString["keyword"];
            if (!string.IsNullOrEmpty(keyword)) LoadKetQua(keyword);

            ClientScript.RegisterStartupScript(GetType(), "alert", "alert('Cảm ơn bạn đã đánh giá!');", true);
        }

        // bind danh sách đánh giá cho từng sản phẩm
        protected void dlKetQua_ItemDataBound(object sender, DataListItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                int maSP = Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "MaSP"));
                Repeater rptDanhGia = (Repeater)e.Item.FindControl("rptDanhGia");

                using (SqlConnection conn = new SqlConnection(stcn))
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT dg.SoSao, dg.BinhLuan, dg.NgayDanhGia, nd.HoTen
                    FROM DanhGia dg
                    INNER JOIN NguoiDung nd ON dg.MaND = nd.MaND
                    WHERE dg.MaSP = @MaSP
                    ORDER BY dg.NgayDanhGia DESC", conn))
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
}
