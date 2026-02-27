using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DoAnCDIO3.page
{
    public partial class DangNhap : System.Web.UI.Page
    {
        string connectionString = @"Data Source=localhost;Initial Catalog=QLBanGiay;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e) { }

        protected void Auth_Command(object sender, CommandEventArgs e)
        {
            if (e.CommandName == "SignIn")
            {
                string email = txtEmail.Text.Trim();
                string password = txtPassword.Text.Trim();

                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Vui lòng nhập đầy đủ email và mật khẩu!');", true);
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT MaND, HoTen, MaQuyen FROM NguoiDung WHERE Email = @Email AND MatKhau = @MatKhau";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@MatKhau", password);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        reader.Read();
                        Session["MaND"] = Convert.ToInt32(reader["MaND"]);
                        Session["HoTen"] = reader["HoTen"].ToString();
                        string maQuyen = reader["MaQuyen"].ToString().Trim();
                        Session["MaQuyen"] = maQuyen;

                        if (maQuyen == "PQ01")
                        {
                            Response.Redirect("~/page/QLSANPHAM.aspx");
                        }
                        else if (maQuyen == "PQ03")
                        {
                            Response.Redirect("~/page/Default.aspx");
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Tài khoản không có quyền truy cập!');", true);
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Email hoặc mật khẩu không đúng!');", true);
                    }
                }
            }
        }

        protected void lnkForgot_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/page/QuenMatKhau.aspx");
        }

        protected void lnkRegister_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/page/DangKi.aspx");
        }
    }
}
