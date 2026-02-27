using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using System.Web.UI;

namespace DoAnCDIO3.Content
{
    public partial class DangKi : Page
    {
        // Kết nối SQL
        string connectionString = @"Data Source=localhost;Initial Catalog=QLBanGiay;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        // Bấm nút Đăng ký
        protected void btnRegister_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string hoten = txtHoTen.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(hoten) || string.IsNullOrEmpty(password))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Vui lòng nhập đầy đủ thông tin.');", true);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string checkQuery = "SELECT COUNT(*) FROM NguoiDung WHERE Email = @Email";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@Email", email);
                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Email đã tồn tại. Vui lòng dùng email khác.');", true);
                    return;
                }
            }

            // Sinh OTP
            Random rnd = new Random();
            string otp = rnd.Next(100000, 999999).ToString();

            // Lưu vào Session
            Session["OTP"] = otp;
            Session["Email"] = email;
            Session["HoTen"] = hoten;
            Session["Password"] = password;

            try
            {
                SendOtpMail(email, otp);

                // Chuyển panel OTP
                pnlRegister.Visible = false;
                pnlOTP.Visible = true;
                lblEmail.Text = email;
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('Lỗi gửi email: {ex.Message}');", true);
            }
        }

        // Xác nhận OTP
        protected void btnConfirmOTP_Click(object sender, EventArgs e)
        {
            string otpNhap = txtOTP.Text.Trim();
            string otpSession = Session["OTP"]?.ToString();

            if (otpNhap == otpSession)
            {
                // Lưu thông tin vào DB
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string insertQuery = "INSERT INTO NguoiDung (HoTen, Email, MatKhau, MaQuyen) VALUES (@HoTen, @Email, @MatKhau, @MaQuyen)";
                    SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                    insertCmd.Parameters.AddWithValue("@HoTen", Session["HoTen"].ToString());
                    insertCmd.Parameters.AddWithValue("@Email", Session["Email"].ToString());
                    insertCmd.Parameters.AddWithValue("@MatKhau", Session["Password"].ToString());
                    insertCmd.Parameters.AddWithValue("@MaQuyen", "PQ03"); // mặc định cho khách hàng

                    int result = insertCmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Đăng ký thành công! Vui lòng đăng nhập.'); window.location='DangNhap.aspx';", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Đăng ký thất bại. Vui lòng thử lại.');", true);
                    }
                }

                // Reset session
                Session.Clear();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Mã OTP không đúng.');", true);
            }
        }

        // Gửi lại OTP
        protected void lnkResend_Click(object sender, EventArgs e)
        {
            if (Session["Email"] == null) return;

            string email = Session["Email"].ToString();
            string otp = new Random().Next(100000, 999999).ToString();
            Session["OTP"] = otp;

            try
            {
                SendOtpMail(email, otp);
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Mã OTP đã được gửi lại.');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('Lỗi gửi email: {ex.Message}');", true);
            }
        }

        // Quay lại đăng nhập
        protected void lnkLogin_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/page/DangNhap.aspx");
        }

        // Hàm gửi OTP qua Gmail
        private void SendOtpMail(string toEmail, string otp)
        {
            string fromEmail = "nguyencongthanh19@dtu.edu.vn"; // Gmail của bạn
            string appPassword = "yjan zfqh jkgg uxdp"; // App Password của Gmail

            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(fromEmail, "MiuLo Shop");
            mail.To.Add(toEmail);
            mail.Subject = "Xác minh đăng ký tài khoản";
            mail.Body = $"Xin chào,\n\nMã xác thực OTP của bạn là: {otp}\n\nTrân trọng,\nMiuLo Shop";
            mail.IsBodyHtml = false;

            using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
            {
                smtp.Credentials = new NetworkCredential(fromEmail, appPassword);
                smtp.EnableSsl = true;
                smtp.Send(mail);
            }
        }
    }
}
