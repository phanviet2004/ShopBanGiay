using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DoAnCDIO3
{
    public partial class admin : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["TenDangNhap"] != null)
                {
                    lblTenNguoiDung.Text = Session["TenDangNhap"].ToString();
                }
                else
                {
                    lblTenNguoiDung.Text = "Admin";
                }
            }
        }

        protected void btnDangXuat_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/page/DangNhap.aspx");
        }

    }
}