using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI;

namespace DoAnCDIO3.UserControl
{
    public partial class ChatWidget : System.Web.UI.UserControl
    {
        string connectionString = @"Data Source=localhost;Initial Catalog=QLBanGiay;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadMessages();
        }

        protected void tmrRefresh_Tick(object sender, EventArgs e)
        {
            LoadMessages();
        }

        private void LoadMessages()
        {
            StringBuilder sb = new StringBuilder();
            string maQuyenHienTai = Session["MaQuyen"] != null ? Session["MaQuyen"].ToString() : "PQ03";
            int maND = Session["MaND"] != null ? Convert.ToInt32(Session["MaND"]) : 0;
            bool coTinMoi = false;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = "SELECT MaTN, NoiDung, NgayGui, MaQuyen, DaDoc " +
                             "FROM LienHe WHERE MaND = @MaND ORDER BY NgayGui ASC";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaND", maND);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string noiDung = reader["NoiDung"].ToString();
                        DateTime ngayGui = Convert.ToDateTime(reader["NgayGui"]);
                        string maQuyen = reader["MaQuyen"].ToString();
                        int daDoc = Convert.ToInt32(reader["DaDoc"]);

                        string role;
                        string cssClass;

                        switch (maQuyen)
                        {
                            case "PQ01":
                                role = "Admin";
                                cssClass = "msg-admin";
                                break;
                            case "PQ02":
                                role = "Nhân viên";
                                cssClass = "msg-staff";
                                break;
                            default: // PQ03
                                role = "Bạn";
                                cssClass = "msg-user";
                                break;
                        }

                        sb.AppendFormat("<div class='{0}'><b>{1}:</b> {2}<br/><span class='time'>{3:HH:mm}</span></div>",
                                        cssClass, role, System.Web.HttpUtility.HtmlEncode(noiDung), ngayGui);

                        if (maQuyen != maQuyenHienTai && daDoc == 0)
                            coTinMoi = true;
                    }
                }
            }

            litMessages.Text = sb.ToString();

            lblNotify.Visible = coTinMoi;

            if (!coTinMoi)
                MarkAsRead(maND, maQuyenHienTai);

            ScriptManager.RegisterStartupScript(this, GetType(), "ScrollBottom",
                "setTimeout(function(){ var box=document.getElementById('chat-messages-wrapper'); if(box){ box.scrollTop = box.scrollHeight; } },100);", true);
        }

        private void MarkAsRead(int maND, string maQuyenHienTai)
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

        protected void btnSend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMessage.Text)) return;

            int maND = Session["MaND"] != null ? Convert.ToInt32(Session["MaND"]) : 0;
            string maQuyenHienTai = Session["MaQuyen"] != null ? Session["MaQuyen"].ToString() : "PQ03";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "INSERT INTO LienHe(MaND, NoiDung, NgayGui, MaQuyen, DaDoc) " +
                             "VALUES (@MaND, @NoiDung, GETDATE(), @MaQuyen, 0)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaND", maND);
                cmd.Parameters.AddWithValue("@NoiDung", txtMessage.Text.Trim());
                cmd.Parameters.AddWithValue("@MaQuyen", maQuyenHienTai);
                cmd.ExecuteNonQuery();
            }

            txtMessage.Text = "";
            LoadMessages();
        }
    }
}
