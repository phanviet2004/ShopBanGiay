using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.OleDb;

namespace DoAnCDIO3
{
    public class connect
    {
        OleDbConnection con;

        public void moketnoi()
        {
            string sqlcon = @"Data Source=LAPTOP-0AQCT8GT\SQLEXPRESS;Initial Catalog=QLBanGiay;Integrated Security=True";
            con = new OleDbConnection(sqlcon);
            con.Open();
        }
        public void dongketnoi()
        {
            if (con != null && con.State == ConnectionState.Open) con.Close();

        }
        public DataTable docdulieu(string sql)
        {
            DataTable dt = new DataTable();
            try
            {
                moketnoi();
                OleDbDataAdapter da = new OleDbDataAdapter(sql, con);
                da.Fill(dt);
            }
            catch
            {
                dt = null;
            }
            finally
            {
                dongketnoi();
            }

            return dt;
        }
        public int suadulieu(string sql)
        {
            int ketqua = 0;
            try
            {
                moketnoi();
                OleDbCommand cm = new OleDbCommand(sql, con);
                ketqua = cm.ExecuteNonQuery();
            }
            catch
            {
                ketqua = 0;
            }
            finally
            {
                dongketnoi();
            }

            return ketqua;
        }
    }
}
