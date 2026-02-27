using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DoAnCDIO3.page
{
    public partial class GioHang : System.Web.UI.Page
    {
        string connectionString = @"Data Source=localhost;Initial Catalog=QLBanGiay;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["MaND"] != null)
                {
                    LoadGioHang();
                }
                else
                {
                    Response.Redirect("~/page/DangNhap.aspx");
                }
            }
        }

        private void LoadGioHang()
        {
            string query = @"
                SELECT cth.MaSP, cth.Size, sp.TenSP, sp.HinhAnh, sp.MauSac, sp.Gia, cth.SoLuong,
                       (sp.Gia * cth.SoLuong) AS ThanhTien
                FROM GioHang gh
                JOIN ChiTietGioHang cth ON gh.MaGioHang = cth.MaGioHang
                JOIN SanPham sp ON sp.MaSP = cth.MaSP
                WHERE gh.MaND = @MaND";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@MaND", Session["MaND"]);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    gvGioHang.DataSource = dt;
                    gvGioHang.DataBind();

                    plcGioHang.Visible = true;
                    plcEmptyCart.Visible = false;
                }
                else
                {
                    gvGioHang.DataSource = null;
                    gvGioHang.DataBind();

                    plcGioHang.Visible = false;
                    plcEmptyCart.Visible = true;

                    // Thông báo giỏ hàng trống
                    string script = @"Swal.fire({
                        icon: 'info',
                        title: 'Giỏ hàng trống',
                        text: 'Bạn chưa có sản phẩm nào, hãy thêm sản phẩm vào giỏ!',
                        confirmButtonText: 'OK'
                    }).then((result) => {
                        if (result.isConfirmed) {
                            window.location.href = 'Default.aspx';
                        }
                    });";
                    ltlScript.Text = $"<script>{script}</script>";
                }
            }
        }

        protected void gvGioHang_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            GridViewRow row = gvGioHang.Rows[e.RowIndex];
            string maSP = gvGioHang.DataKeys[e.RowIndex]["MaSP"].ToString();
            string size = gvGioHang.DataKeys[e.RowIndex]["Size"].ToString();
            TextBox txtSoLuong = (TextBox)row.FindControl("txtSoLuong");
            int soLuongMoi = int.Parse(txtSoLuong.Text);
            string maND = Session["MaND"].ToString();

            int soLuongTon = LaySoLuongTon(maSP);
            if (soLuongMoi > soLuongTon)
            {
                string script = $@"Swal.fire({{
                    icon: 'warning',
                    title: 'Số lượng không hợp lệ',
                    html: 'Sản phẩm chỉ còn <b>{soLuongTon}</b> sản phẩm!',
                    confirmButtonText: 'OK'
                }});";
                ltlScript.Text = $"<script>{script}</script>";
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    UPDATE ChiTietGioHang
                    SET SoLuong = @SoLuong
                    WHERE MaSP = @MaSP AND Size = @Size
                    AND MaGioHang = (SELECT MaGioHang FROM GioHang WHERE MaND = @MaND)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SoLuong", soLuongMoi);
                cmd.Parameters.AddWithValue("@MaSP", maSP);
                cmd.Parameters.AddWithValue("@Size", size);
                cmd.Parameters.AddWithValue("@MaND", maND);
                cmd.ExecuteNonQuery();
            }

            gvGioHang.EditIndex = -1;
            LoadGioHang();
        }

        protected void btnXoaChon_Click(object sender, EventArgs e)
        {
            string maND = Session["MaND"]?.ToString();
            if (string.IsNullOrEmpty(maND)) return;

            bool daXoa = false;

            foreach (GridViewRow row in gvGioHang.Rows)
            {
                CheckBox chk = row.FindControl("chkXoa") as CheckBox;
                if (chk != null && chk.Checked)
                {
                    string maSP = gvGioHang.DataKeys[row.RowIndex]["MaSP"].ToString();
                    string size = gvGioHang.DataKeys[row.RowIndex]["Size"].ToString();

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string sql = @"
                    DELETE FROM ChiTietGioHang
                    WHERE MaSP = @MaSP AND Size = @Size
                    AND MaGioHang = (SELECT MaGioHang FROM GioHang WHERE MaND = @MaND)";
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@MaSP", maSP);
                            cmd.Parameters.AddWithValue("@Size", size);
                            cmd.Parameters.AddWithValue("@MaND", maND);
                            int rows = cmd.ExecuteNonQuery();
                            if (rows > 0) daXoa = true;
                        }
                    }
                }
            }

            if (daXoa)
            {
                LoadGioHang();
            }
            else
            {
                // nếu không có sản phẩm nào được chọn
                string script = @"Swal.fire({
            icon: 'info',
            title: 'Thông báo',
            text: 'Vui lòng chọn sản phẩm cần xóa!',
            confirmButtonText: 'OK'
        });";
                ltlScript.Text = $"<script>{script}</script>";
            }
        }


        protected void btnCapNhatGioHang_Click(object sender, EventArgs e)
        {
            if (Session["MaND"] == null) return;
            string maND = Session["MaND"].ToString();

            foreach (GridViewRow row in gvGioHang.Rows)
            {
                TextBox txtSoLuong = (TextBox)row.FindControl("txtSoLuong");

                if (txtSoLuong != null)
                {
                    string maSP = gvGioHang.DataKeys[row.RowIndex]["MaSP"].ToString();
                    string size = gvGioHang.DataKeys[row.RowIndex]["Size"].ToString();
                    string tenSP = row.Cells[2].Text;
                    int soLuong;

                    if (int.TryParse(txtSoLuong.Text.Trim(), out soLuong) && soLuong > 0)
                    {
                        int soLuongTon = LaySoLuongTon(maSP);
                        if (soLuong > soLuongTon)
                        {
                            string script = $@"Swal.fire({{
                                icon: 'warning',
                                title: 'Số lượng không hợp lệ',
                                html: 'Sản phẩm <b>{tenSP}</b> chỉ còn <b>{soLuongTon}</b> sản phẩm!',
                                confirmButtonText: 'OK'
                            }});";
                            ltlScript.Text = $"<script>{script}</script>";
                            return;
                        }

                        using (SqlConnection conn = new SqlConnection(connectionString))
                        {
                            conn.Open();
                            string query = @"
                                UPDATE ChiTietGioHang
                                SET SoLuong = @SoLuong
                                WHERE MaSP = @MaSP AND Size = @Size
                                AND MaGioHang = (SELECT MaGioHang FROM GioHang WHERE MaND = @MaND)";
                            SqlCommand cmd = new SqlCommand(query, conn);
                            cmd.Parameters.AddWithValue("@SoLuong", soLuong);
                            cmd.Parameters.AddWithValue("@MaSP", maSP);
                            cmd.Parameters.AddWithValue("@Size", size);
                            cmd.Parameters.AddWithValue("@MaND", maND);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }

            LoadGioHang();
        }

        protected void btnMuaChon_Click(object sender, EventArgs e)
        {
            DataTable dtMua = new DataTable();
            dtMua.Columns.Add("MaSP");
            dtMua.Columns.Add("Size");
            dtMua.Columns.Add("TenSP");
            dtMua.Columns.Add("Gia", typeof(decimal));
            dtMua.Columns.Add("SoLuong", typeof(int));

            bool coLoi = false;
            string thongBao = "";

            foreach (GridViewRow row in gvGioHang.Rows)
            {
                CheckBox chk = (CheckBox)row.FindControl("chkXoa");
                if (chk != null && chk.Checked)
                {
                    string maSP = gvGioHang.DataKeys[row.RowIndex]["MaSP"].ToString();
                    string size = gvGioHang.DataKeys[row.RowIndex]["Size"].ToString();
                    string tenSP = row.Cells[2].Text;
                    decimal gia = Convert.ToDecimal(gvGioHang.DataKeys[row.RowIndex].Values["Gia"]);
                    TextBox txtSoLuong = (TextBox)row.FindControl("txtSoLuong");
                    int soLuong = int.Parse(txtSoLuong.Text);

                    int soLuongTon = LaySoLuongTon(maSP);
                    if (soLuong > soLuongTon)
                    {
                        coLoi = true;
                        thongBao += $"<p>Sản phẩm <b>{tenSP}</b> (Size {size}) chỉ còn <b>{soLuongTon}</b> sản phẩm.</p>";
                    }
                    else
                    {
                        dtMua.Rows.Add(maSP, size, tenSP, gia, soLuong);
                    }
                }
            }

            if (coLoi)
            {
                string script = $@"Swal.fire({{
                    icon: 'warning',
                    title: 'Số lượng không hợp lệ',
                    html: '{thongBao}',
                    confirmButtonText: 'OK'
                }});";
                ltlScript.Text = $"<script>{script}</script>";
                return;
            }

            if (dtMua.Rows.Count > 0)
            {
                Session["GioHangMua"] = dtMua;
                Response.Redirect("~/page/DonHang.aspx");
            }
        }

        private int LaySoLuongTon(string maSP)
        {
            int soLuongTon = 0;
            string sql = "SELECT SoLuong FROM SanPham WHERE MaSP = @MaSP";
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@MaSP", maSP);
                con.Open();
                object result = cmd.ExecuteScalar();
                if (result != null)
                    soLuongTon = Convert.ToInt32(result);
            }
            return soLuongTon;
        }
    }
}
