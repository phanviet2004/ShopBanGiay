using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Configuration;

namespace DoAnCDIO3.page
{
    public partial class ThongTinDonHang : System.Web.UI.Page
    {
        string connectionString = @"Data Source=localhost;Initial Catalog=QLBanGiay;Integrated Security=True";

        public class SanPham
        {
            public string TenSP { get; set; }
            public int SoLuong { get; set; }
            public decimal DonGia { get; set; }
            public decimal ThanhTien => SoLuong * DonGia;
        }

        public class DonHang
        {
            public int MaDH { get; set; }
            public DateTime NgayDat { get; set; }
            public List<SanPham> SanPhamList { get; set; }
            public decimal TongTien
            {
                get
                {
                    decimal tong = 0;
                    foreach (var sp in SanPhamList)
                        tong += sp.ThanhTien;
                    return tong;
                }
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["MaND"] != null)
                {
                    string maND = Session["MaND"].ToString();
                    LoadDonHang(maND);
                }
                else
                {
                    Response.Redirect("~/page/DangNhap.aspx");
                }
            }
        }

        private void LoadDonHang(string maND)
        {
            List<DonHang> dsDonHang = new List<DonHang>();

            string query = @"
                SELECT 
                    dh.MaDH, dh.NgayDat,
                    sp.TenSP, ctdh.SoLuong, ctdh.DonGia
                FROM DonHang dh
                JOIN ChiTietDonHang ctdh ON dh.MaDH = ctdh.MaDH
                JOIN SanPham sp ON sp.MaSP = ctdh.MaSP
                WHERE dh.MaND = @MaND
                ORDER BY dh.NgayDat DESC, dh.MaDH DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@MaND", maND);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                Dictionary<int, DonHang> donHangDict = new Dictionary<int, DonHang>();

                while (reader.Read())
                {
                    int maDonHang = Convert.ToInt32(reader["MaDH"]);
                    DateTime ngayDat = Convert.ToDateTime(reader["NgayDat"]);
                    string tenSP = reader["TenSP"].ToString();
                    int soLuong = Convert.ToInt32(reader["SoLuong"]);
                    decimal donGia = Convert.ToDecimal(reader["DonGia"]);

                    if (!donHangDict.ContainsKey(maDonHang))
                    {
                        donHangDict[maDonHang] = new DonHang
                        {
                            MaDH = maDonHang,
                            NgayDat = ngayDat,
                            SanPhamList = new List<SanPham>()
                        };
                    }

                    donHangDict[maDonHang].SanPhamList.Add(new SanPham
                    {
                        TenSP = tenSP,
                        SoLuong = soLuong,
                        DonGia = donGia
                    });
                }

                dsDonHang.AddRange(donHangDict.Values);
            }

            rptDonHang.DataSource = dsDonHang;
            rptDonHang.DataBind();
        }

        protected void rptDonHang_ItemDataBound(object sender, System.Web.UI.WebControls.RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == System.Web.UI.WebControls.ListItemType.Item ||
                e.Item.ItemType == System.Web.UI.WebControls.ListItemType.AlternatingItem)
            {
                var donHang = (DonHang)e.Item.DataItem;
                var rptSanPham = (System.Web.UI.WebControls.Repeater)e.Item.FindControl("rptSanPham");

                if (rptSanPham != null)
                {
                    rptSanPham.DataSource = donHang.SanPhamList;
                    rptSanPham.DataBind();
                }
            }
        }
    }
}
