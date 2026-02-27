using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DoAnCDIO3.page
{
    public partial class QLTAIKHOAN : System.Web.UI.Page
    {
        string connectionString = @"Data Source=localhost;Initial Catalog=QLBanGiay;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadVaiTroFilter();
                LoadVaiTroForm();
                LoadData();
            }
        }

        private void LoadVaiTroFilter()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT MaQuyen, TenQuyen FROM PhanQuyen";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlVaiTro.DataSource = dt;
                ddlVaiTro.DataTextField = "TenQuyen";
                ddlVaiTro.DataValueField = "TenQuyen";
                ddlVaiTro.DataBind();

                ddlVaiTro.Items.Insert(0, new ListItem("Tất cả vai trò", ""));
            }
        }

        private void LoadVaiTroForm()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT MaQuyen, TenQuyen FROM PhanQuyen";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlVaiTroForm.DataSource = dt;
                ddlVaiTroForm.DataTextField = "TenQuyen";
                ddlVaiTroForm.DataValueField = "MaQuyen";
                ddlVaiTroForm.DataBind();
            }
        }

        private void LoadData(string search = "", string vaiTro = "", string trangThai = "")
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"
                    SELECT ND.MaND, ND.HoTen, ND.Email, PQ.TenQuyen AS VaiTro, ND.TrangThai
                    FROM NguoiDung ND
                    INNER JOIN PhanQuyen PQ ON ND.MaQuyen = PQ.MaQuyen
                    WHERE 1=1";

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                if (!string.IsNullOrEmpty(search))
                {
                    sql += " AND (ND.HoTen LIKE @Search OR ND.Email LIKE @Search)";
                    cmd.Parameters.Add("@Search", SqlDbType.NVarChar).Value = "%" + search + "%";
                }

                if (!string.IsNullOrEmpty(vaiTro))
                {
                    sql += " AND PQ.TenQuyen = @VaiTro";
                    cmd.Parameters.Add("@VaiTro", SqlDbType.NVarChar).Value = vaiTro;
                }

                if (!string.IsNullOrEmpty(trangThai))
                {
                    sql += " AND ND.TrangThai = @TrangThai";
                    cmd.Parameters.Add("@TrangThai", SqlDbType.NVarChar).Value = trangThai;
                }

                cmd.CommandText = sql;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvTaiKhoan.DataSource = dt;
                gvTaiKhoan.DataBind();
            }
        }

        protected void btnLoc_Click(object sender, EventArgs e)
        {
            LoadData(txtSearch.Text.Trim(), ddlVaiTro.SelectedValue, ddlTrangThai.SelectedValue);
        }

        protected void gvTaiKhoan_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvTaiKhoan.PageIndex = e.NewPageIndex;
            LoadData(txtSearch.Text.Trim(), ddlVaiTro.SelectedValue, ddlTrangThai.SelectedValue);
        }

        protected void gvTaiKhoan_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            if (e.CommandName == "EditRow")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                int maND = Convert.ToInt32(gvTaiKhoan.DataKeys[index].Value);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string sql = "SELECT * FROM NguoiDung WHERE MaND=@MaND";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MaND", maND);
                    conn.Open();
                    SqlDataReader rd = cmd.ExecuteReader();
                    if (rd.Read())
                    {
                        pnlForm.Visible = true;
                        lblFormTitle.Text = "Sửa tài khoản";
                        hfMaND.Value = rd["MaND"].ToString();
                        txtHoTenForm.Text = rd["HoTen"].ToString();
                        txtEmailForm.Text = rd["Email"].ToString();
                        ddlVaiTroForm.SelectedValue = rd["MaQuyen"].ToString();
                        ddlTrangThaiForm.SelectedValue = Convert.ToBoolean(rd["TrangThai"]) ? "1" : "0";
                    }
                }
            }
            else if (e.CommandName == "DeleteRow")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                int maND = Convert.ToInt32(gvTaiKhoan.DataKeys[index].Value);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string sql = "UPDATE NguoiDung SET TrangThai=0 WHERE MaND=@MaND";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MaND", maND);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                LoadData(txtSearch.Text.Trim(), ddlVaiTro.SelectedValue, ddlTrangThai.SelectedValue);
            }
            else if (e.CommandName == "KhoiPhuc")
            {
                int maND = Convert.ToInt32(e.CommandArgument);
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string sql = "UPDATE NguoiDung SET TrangThai=1 WHERE MaND=@MaND";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MaND", maND);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                LoadData(txtSearch.Text.Trim(), ddlVaiTro.SelectedValue, ddlTrangThai.SelectedValue);
            }
            else if (e.CommandName == "KhoiPhuc")
            {
                int maND = Convert.ToInt32(e.CommandArgument);
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string sql = "UPDATE NguoiDung SET TrangThai=1 WHERE MaND=@MaND";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MaND", maND);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                LoadData(txtSearch.Text.Trim(), ddlVaiTro.SelectedValue, ddlTrangThai.SelectedValue);
            }

        }

        protected void gvTaiKhoan_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                bool trangThai = Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "TrangThai"));
                if (!trangThai)
                {
                    e.Row.CssClass = "disabled-row";
                }
            }
        }

        protected void btnLuu_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql;
                SqlCommand cmd;

                if (string.IsNullOrEmpty(hfMaND.Value))
                {
                    sql = "INSERT INTO NguoiDung (HoTen, Email, MatKhau, MaQuyen, TrangThai) " +
                          "VALUES (@HoTen, @Email, @MatKhau, @MaQuyen, @TrangThai)";
                    cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MatKhau", txtMatKhauForm.Text.Trim());
                }
                else
                {
                    if (string.IsNullOrEmpty(txtMatKhauForm.Text.Trim()))
                    {
                        sql = "UPDATE NguoiDung SET HoTen=@HoTen, Email=@Email, MaQuyen=@MaQuyen, TrangThai=@TrangThai WHERE MaND=@MaND";
                        cmd = new SqlCommand(sql, conn);
                    }
                    else
                    {
                        sql = "UPDATE NguoiDung SET HoTen=@HoTen, Email=@Email, MatKhau=@MatKhau, MaQuyen=@MaQuyen, TrangThai=@TrangThai WHERE MaND=@MaND";
                        cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@MatKhau", txtMatKhauForm.Text.Trim());
                    }
                    cmd.Parameters.AddWithValue("@MaND", hfMaND.Value);
                }

                cmd.Parameters.AddWithValue("@HoTen", txtHoTenForm.Text.Trim());
                cmd.Parameters.AddWithValue("@Email", txtEmailForm.Text.Trim());
                cmd.Parameters.AddWithValue("@MaQuyen", ddlVaiTroForm.SelectedValue);
                cmd.Parameters.AddWithValue("@TrangThai", ddlTrangThaiForm.SelectedValue);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            pnlForm.Visible = false;
            LoadData(txtSearch.Text.Trim(), ddlVaiTro.SelectedValue, ddlTrangThai.SelectedValue);
        }

        protected void btnThem_Click(object sender, EventArgs e)
        {
            pnlForm.Visible = true;
            lblFormTitle.Text = "Thêm tài khoản";
            hfMaND.Value = "";
            txtHoTenForm.Text = "";
            txtEmailForm.Text = "";
            txtMatKhauForm.Text = "";
            ddlVaiTroForm.SelectedIndex = 0;
            ddlTrangThaiForm.SelectedValue = "1";
        }


        protected void btnHuy_Click(object sender, EventArgs e)
        {
            pnlForm.Visible = false;
        }

        protected string GetTrangThaiText(object value)
        {
            if (value == DBNull.Value) return "Không rõ";
            return (Convert.ToBoolean(value)) ? "Hoạt động" : "Bị khóa";
        }

    }
}