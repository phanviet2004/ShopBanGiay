using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI;

namespace DoAnCDIO3.page
{
    public partial class Chat : System.Web.UI.Page
    {
        string connectionString = @"Data Source=localhost;Initial Catalog=QLBanGiay;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadMessages();
        }

        protected void btnSend_Click(object sender, EventArgs e)
        {
            if (Session["MaND"] == null || string.IsNullOrWhiteSpace(txtMessage.Text))
                return;

            int maND = Convert.ToInt32(Session["MaND"]);
            string message = txtMessage.Text.Trim();
            int maQuyen = Session["MaQuyen"] != null ? Convert.ToInt32(Session["MaQuyen"]) : 2;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "INSERT INTO LienHe(MaND, NoiDung, NgayGui, MaQuyen, DaDoc) VALUES(@MaND, @NoiDung, @NgayGui, @MaQuyen, 0)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaND", maND);
                cmd.Parameters.AddWithValue("@NoiDung", message);
                cmd.Parameters.AddWithValue("@NgayGui", DateTime.Now);
                cmd.Parameters.AddWithValue("@MaQuyen", maQuyen);
                cmd.ExecuteNonQuery();
            }

            txtMessage.Text = "";
            LoadMessages();
        }

        protected void tmrRefresh_Tick(object sender, EventArgs e)
        {
            LoadMessages();
        }

        private void LoadMessages()
        {
            StringBuilder sb = new StringBuilder();
            int maQuyenHienTai = Session["MaQuyen"] != null ? Convert.ToInt32(Session["MaQuyen"]) : 2;
            int maND = Session["MaND"] != null ? Convert.ToInt32(Session["MaND"]) : 0;
            bool coTinMoi = false;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = "SELECT MaTN, NoiDung, NgayGui, MaQuyen, DaDoc " +
                             "FROM LienHe " +
                             "WHERE MaND = @MaND " +
                             "ORDER BY NgayGui ASC";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaND", maND);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string noiDung = reader["NoiDung"].ToString();
                    DateTime ngayGui = Convert.ToDateTime(reader["NgayGui"]);
                    int maQuyen = Convert.ToInt32(reader["MaQuyen"]);
                    int daDoc = Convert.ToInt32(reader["DaDoc"]);

                    string role = maQuyen == 1 ? "Admin" : "Bạn";
                    string cssClass = maQuyen == 1 ? "msg-admin" : "msg-user";

                    sb.Append($"<div class='{cssClass}'><b>{role}:</b> {noiDung}<br/><span class='time'>{ngayGui:HH:mm}</span></div>");

                    // Nếu có tin nhắn từ đối phương chưa đọc thì báo hiệu
                    if (maQuyen != maQuyenHienTai && daDoc == 0)
                        coTinMoi = true;
                }
            }

            litMessages.Text = sb.ToString();

            // Sau khi load xong thì auto scroll xuống cuối
            ScriptManager.RegisterStartupScript(this, GetType(), "ScrollBottom",
                "setTimeout(function(){ var box=document.getElementById('chat-messages-wrapper'); if(box){ box.scrollTop = box.scrollHeight; } },100);", true);


            // Hiện thông báo chấm đỏ
            lblNotify.Visible = coTinMoi;

            // Nếu đang mở thì đánh dấu đã đọc
            if (coTinMoi == false)
                MarkAsRead(maND, maQuyenHienTai);
        }

        private void MarkAsRead(int maND, int maQuyenHienTai)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "UPDATE LienHe SET DaDoc = 1 WHERE MaND = @MaND AND MaQuyen <> @MaQuyen AND DaDoc = 0";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaND", maND);
                cmd.Parameters.AddWithValue("@MaQuyen", maQuyenHienTai);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
