using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DoAnCDIO3.page
{
    public partial class QLSANPHAM : Page
    {
        string connectionString = @"Data Source=localhost;Initial Catalog=QLBanGiay;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDanhMuc();
                LoadSapXepHienThi();

                ddlHienThi.SelectedValue = "5";
                gvSanPham.AllowPaging = true;
                gvSanPham.PageSize = 5;

                LoadData();
            }
        }

        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT MaSP, MaDM, TenSP, Gia, MoTa, SoLuong, Size, MauSac, HinhAnh, NgayNhap
                                 FROM SanPham WHERE 1=1";

                if (!string.IsNullOrEmpty(txtSearch.Text))
                    query += " AND TenSP LIKE @TuKhoa";

                if (!string.IsNullOrEmpty(ddlChuDe.SelectedValue))
                    query += " AND MaDM=@MaDM";

                string sort = ddlSapXep.SelectedValue;
                query += !string.IsNullOrEmpty(sort) ? " ORDER BY " + sort : " ORDER BY MaSP";

                SqlCommand cmd = new SqlCommand(query, conn);
                if (!string.IsNullOrEmpty(txtSearch.Text))
                    cmd.Parameters.AddWithValue("@TuKhoa", "%" + txtSearch.Text + "%");
                if (!string.IsNullOrEmpty(ddlChuDe.SelectedValue))
                    cmd.Parameters.AddWithValue("@MaDM", ddlChuDe.SelectedValue);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvSanPham.DataSource = dt;
                gvSanPham.DataBind();
            }
        }

        private void LoadDanhMuc()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT MaDM, TenDM FROM DanhMuc";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlChuDe.DataSource = dt;
                ddlChuDe.DataTextField = "TenDM";
                ddlChuDe.DataValueField = "MaDM";
                ddlChuDe.DataBind();
                ddlChuDe.Items.Insert(0, new ListItem("--Tất cả--", ""));
            }
        }

        private void LoadSapXepHienThi()
        {
            if (ddlSapXep.Items.Count == 0)
            {
                ddlSapXep.Items.Add(new ListItem("Mặc định", ""));
                ddlSapXep.Items.Add(new ListItem("Giá tăng dần", "Gia ASC"));
                ddlSapXep.Items.Add(new ListItem("Giá giảm dần", "Gia DESC"));
                ddlSapXep.Items.Add(new ListItem("Ngày nhập mới nhất", "NgayNhap DESC"));
                ddlSapXep.Items.Add(new ListItem("Số lượng nhiều nhất", "SoLuong DESC"));
            }
        }

        protected void gvSanPham_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string id = e.CommandArgument.ToString();
            switch (e.CommandName)
            {
                case "EditSP":
                    Response.Redirect("~/page/Edit.aspx?id=" + id);
                    break;
                case "DuplicateSP":
                    SaoChepSanPham(id);
                    LoadData();
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Sao chép sản phẩm thành công!');", true);
                    break;
                case "DeleteSP":
                    XoaSanPham(id);
                    LoadData();
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Xóa sản phẩm thành công!');", true);
                    break;
            }
        }

        private void XoaSanPham(string maSp)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM SanPham WHERE MaSP=@MaSP";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaSP", maSp);
                cmd.ExecuteNonQuery();
            }
        }

        private void SaoChepSanPham(string maSp)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO SanPham(MaDM, TenSP, Gia, MoTa, SoLuong, Size, MauSac, HinhAnh, NgayNhap)
                                 SELECT MaDM, TenSP + ' - Copy', Gia, MoTa, SoLuong, Size, MauSac, HinhAnh, GETDATE()
                                 FROM SanPham WHERE MaSP=@MaSP";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaSP", maSp);
                cmd.ExecuteNonQuery();
            }
        }

        protected void btnCapNhat_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        protected void btnThemMoi_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/page/Add.aspx");
        }

        protected void ddlHienThi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlHienThi.SelectedValue == "All")
                gvSanPham.AllowPaging = false;
            else
            {
                gvSanPham.AllowPaging = true;
                gvSanPham.PageSize = int.Parse(ddlHienThi.SelectedValue);
            }
            gvSanPham.PageIndex = 0;
            LoadData();
        }

        protected void ddlChuDe_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvSanPham.PageIndex = 0;
            LoadData();
        }

        protected void ddlSapXep_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvSanPham.PageIndex = 0;
            LoadData();
        }

        protected void gvSanPham_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvSanPham.PageIndex = e.NewPageIndex;
            LoadData();
        }

        protected void gvSanPham_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                int pageSize = gvSanPham.AllowPaging ? gvSanPham.PageSize : gvSanPham.Rows.Count;
                int stt = gvSanPham.PageIndex * pageSize + e.Row.RowIndex + 1;
                e.Row.Cells[0].Text = stt.ToString();
            }
        }

        protected void btnLuu_Click(object sender, EventArgs e)
        {
            LoadData();
            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Lưu thay đổi thành công!');", true);
        }

        protected void btnHuy_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            ddlChuDe.SelectedIndex = 0;
            ddlSapXep.SelectedIndex = 0;
            ddlHienThi.SelectedValue = "5";

            gvSanPham.PageIndex = 0;
            gvSanPham.AllowPaging = true;
            gvSanPham.PageSize = 5;

            LoadData();
            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Đã hủy thao tác và reset dữ liệu!');", true);
        }

        protected void btnQuayLai_Click(object sender, EventArgs e)
        {
            // đúng với tên file thực tế
            Response.Redirect("~/page/QLSANPHAM.aspx");
        }
    }
}
