using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace DoAnCDIO3.page
{
    public partial class Edit : Page
    {
        string connectionString = @"Data Source=localhost;Initial Catalog=QLBanGiay;Integrated Security=True";
        int maSP;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!int.TryParse(Request.QueryString["id"], out maSP))
            {
                Response.Redirect("~/page/QLSANPHAM.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadDanhMuc();
                LoadSanPham();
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

        private void LoadSanPham()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM SanPham WHERE MaSP=@MaSP";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaSP", maSP);

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    ddlDanhMuc.SelectedValue = dr["MaDM"].ToString();
                    txtTenSP.Text = dr["TenSP"].ToString();
                    txtMoTa.Text = dr["MoTa"].ToString();
                    txtGia.Text = dr["Gia"].ToString();
                    txtSoLuong.Text = dr["SoLuong"].ToString();
                    txtSize.Text = dr["Size"].ToString();
                    txtMauSac.Text = dr["MauSac"].ToString();
                    hdnHinhAnh.Value = dr["HinhAnh"].ToString();
                }
                dr.Close();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string fileName = hdnHinhAnh.Value;

                if (fuHinhAnh.HasFile)
                {
                    fileName = System.IO.Path.GetFileName(fuHinhAnh.FileName);
                    string savePath = Server.MapPath("~/img/") + fileName;
                    fuHinhAnh.SaveAs(savePath);
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string sql = @"UPDATE SanPham 
                                   SET MaDM=@MaDM, TenSP=@TenSP, MoTa=@MoTa, Gia=@Gia, 
                                       SoLuong=@SoLuong, Size=@Size, MauSac=@MauSac, 
                                       HinhAnh=@HinhAnh
                                   WHERE MaSP=@MaSP";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MaDM", ddlDanhMuc.SelectedValue);
                    cmd.Parameters.AddWithValue("@TenSP", txtTenSP.Text.Trim());
                    cmd.Parameters.AddWithValue("@MoTa", txtMoTa.Text.Trim());
                    cmd.Parameters.AddWithValue("@Gia", decimal.Parse(txtGia.Text.Trim()));
                    cmd.Parameters.AddWithValue("@SoLuong", int.Parse(txtSoLuong.Text.Trim()));
                    cmd.Parameters.AddWithValue("@Size", txtSize.Text.Trim());
                    cmd.Parameters.AddWithValue("@MauSac", txtMauSac.Text.Trim());
                    cmd.Parameters.AddWithValue("@HinhAnh", fileName);
                    cmd.Parameters.AddWithValue("@MaSP", maSP);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                ClientScript.RegisterStartupScript(this.GetType(),
                    "alert",
                    "alert('Cập nhật sản phẩm thành công!'); window.location='QLSANPHAM.aspx';",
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

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/page/QLSANPHAM.aspx");
        }
    }
}
