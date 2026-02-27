using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace DoAnCDIO3.page
{
    public partial class Add : Page
    {
        string connectionString = @"Data Source=localhost;Initial Catalog=QLBanGiay;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDanhMuc();
            }
        }

        private void LoadDanhMuc()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT MaDM, TenDM FROM DanhMuc";
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                ddlDanhMuc.DataSource = dr;
                ddlDanhMuc.DataTextField = "TenDM";
                ddlDanhMuc.DataValueField = "MaDM";
                ddlDanhMuc.DataBind();
                dr.Close();
            }
        }

        protected void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                string fileName = "";
                if (fuHinhAnh.HasFile)
                {
                    fileName = System.IO.Path.GetFileName(fuHinhAnh.FileName);
                    string savePath = Server.MapPath("~/img/") + fileName;
                    fuHinhAnh.SaveAs(savePath);
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string sql = @"INSERT INTO SanPham 
                                   (MaDM, TenSP, MoTa, Gia, SoLuong, Size, MauSac, HinhAnh) 
                                   VALUES (@MaDM, @TenSP, @MoTa, @Gia, @SoLuong, @Size, @MauSac, @HinhAnh)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MaDM", ddlDanhMuc.SelectedValue);
                    cmd.Parameters.AddWithValue("@TenSP", txtTenSP.Text.Trim());
                    cmd.Parameters.AddWithValue("@MoTa", txtMoTa.Text.Trim());
                    cmd.Parameters.AddWithValue("@Gia", decimal.Parse(txtGia.Text.Trim()));
                    cmd.Parameters.AddWithValue("@SoLuong", int.Parse(txtSoLuong.Text.Trim()));
                    cmd.Parameters.AddWithValue("@Size", txtSize.Text.Trim());
                    cmd.Parameters.AddWithValue("@MauSac", txtMauSac.Text.Trim());
                    cmd.Parameters.AddWithValue("@HinhAnh", fileName);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                ClientScript.RegisterStartupScript(this.GetType(),
                    "alert",
                    "alert('Thêm sản phẩm thành công!'); window.location='QLSANPHAM.aspx';",
                    true);
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(),
                    "alert",
                    $"alert('Lỗi: {ex.Message}');",
                    true);
            }
        }

        protected void btnHuy_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/page/QLSANPHAM.aspx");
        }
    }
}
