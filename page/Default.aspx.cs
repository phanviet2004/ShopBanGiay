using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DoAnCDIO3
{
    public partial class _Default : System.Web.UI.Page
    {
        string connectionString = @"Data Source=localhost;Initial Catalog=QLBanGiay;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDanhMuc();
                LoadSanPham(null); 
            }
        }

        private void LoadDanhMuc()
        {
            string query = "SELECT * FROM DANHMUC";
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                DataList1.DataSource = dt;
                DataList1.DataBind();
            }
        }

        private void LoadSanPham(string maDM)
        {
            string query;
            SqlParameter param = null;
            if (!string.IsNullOrEmpty(maDM))
            {
                query = "SELECT * FROM SanPham WHERE MaDM = @MaDM";
                param = new SqlParameter("@MaDM", maDM);
            }
            else
            {
                query = "SELECT * FROM SanPham";
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (param != null)
                    cmd.Parameters.Add(param);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    DataList2.DataSource = dt;
                    DataList2.DataBind();
                }
            }
        }

        protected void ThemVaoGio_Command(object sender, CommandEventArgs e)
        {
            if (Session["MaND"] == null)
            {
                
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Vui lòng đăng nhập để thêm vào giỏ hàng.');", true);
                return;
            }

            string maSP = e.CommandArgument.ToString();
            int maND = Convert.ToInt32(Session["MaND"]);

            LinkButton btn = (LinkButton)sender;
            DataListItem item = (DataListItem)btn.NamingContainer;
            TextBox txtSoLuong = (TextBox)item.FindControl("txtSoLuong");

            int soLuong = 1;
            if (txtSoLuong != null)
                int.TryParse(txtSoLuong.Text, out soLuong);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
 
                    string queryGH = "SELECT MaGioHang FROM GioHang WHERE MaND = @MaND";
                    SqlCommand cmdGH = new SqlCommand(queryGH, conn, transaction);
                    cmdGH.Parameters.AddWithValue("@MaND", maND);
                    object result = cmdGH.ExecuteScalar();

                    int MaGioHang;
                    if (result == null) 
                    {
                        string insertGH = "INSERT INTO GioHang (MaND, NgayTao) OUTPUT INSERTED.MaGioHang VALUES (@MaND, GETDATE())";
                        SqlCommand cmdInsertGH = new SqlCommand(insertGH, conn, transaction);
                        cmdInsertGH.Parameters.AddWithValue("@MaND", maND);
                        MaGioHang = (int)cmdInsertGH.ExecuteScalar();
                    }
                    else
                    {
                        MaGioHang = Convert.ToInt32(result);
                    }

                    
                    string checkCT = "SELECT SoLuong FROM ChiTietGioHang WHERE MaGioHang = @MaGioHang AND MaSP = @MaSP";
                    SqlCommand cmdCheck = new SqlCommand(checkCT, conn, transaction);
                    cmdCheck.Parameters.AddWithValue("@MaGioHang", MaGioHang);
                    cmdCheck.Parameters.AddWithValue("@MaSP", maSP);
                    object existingQty = cmdCheck.ExecuteScalar();

                    if (existingQty != null)
                    {
                        int currentQty = Convert.ToInt32(existingQty);
                        string updateCT = "UPDATE ChiTietGioHang SET SoLuong = @SoLuong WHERE MaGioHang = @MaGioHang AND MaSP = @MaSP";
                        SqlCommand cmdUpdate = new SqlCommand(updateCT, conn, transaction);
                        cmdUpdate.Parameters.AddWithValue("@SoLuong", currentQty + soLuong);
                        cmdUpdate.Parameters.AddWithValue("@MaGioHang", MaGioHang);
                        cmdUpdate.Parameters.AddWithValue("@MaSP", maSP);
                        cmdUpdate.ExecuteNonQuery();
                    }
                    else
                    {
                        string insertCT = "INSERT INTO ChiTietGioHang (MaGioHang, MaSP, SoLuong) VALUES (@MaGioHang, @MaSP, @SoLuong)";
                        SqlCommand cmdInsert = new SqlCommand(insertCT, conn, transaction);
                        cmdInsert.Parameters.AddWithValue("@MaGioHang", MaGioHang);
                        cmdInsert.Parameters.AddWithValue("@MaSP", maSP);
                        cmdInsert.Parameters.AddWithValue("@SoLuong", soLuong);
                        cmdInsert.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Đã thêm vào giỏ hàng thành công.');", true);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    string error = ex.Message.Replace("'", "\\'").Replace("\"", "\\\"");
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('Lỗi khi thêm vào giỏ hàng: {error}');", true);

                }
            }
        }


        protected void Image_Command(object sender, CommandEventArgs e)
        {
            string maSP = e.CommandArgument.ToString();
            Response.Redirect("~/page/ChiTietSanPham.aspx?masp=" + maSP);
        }
        protected void Command1(object sender, CommandEventArgs e)
        {
            string maDM = e.CommandArgument.ToString();
            Response.Redirect("~/page/SanPhamTheoDM.aspx?madm=" + maDM);
        }

    }
}
