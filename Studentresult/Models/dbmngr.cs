using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Studentresult.Models
{
    public class dbmngr
    {
        SqlConnection con = new SqlConnection("data source=DESKTOP-QEBBQ7N\\SQLEXPRESS;initial catalog=sturesult;integrated security=true");
        public DataTable ex2(string sql)
        {
            con.Open();
            SqlDataAdapter da = new SqlDataAdapter(sql,con);
            DataTable dt= new DataTable();
            da.Fill(dt);
            con.Close();
            return dt;

        }
        public int ex(string sql)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand(sql,con);
          int res=Convert.ToInt32(  cmd.ExecuteScalar());
            con.Close();
            return res;

           

            

        }
        public bool execute(string sql) {
            con.Open();
           SqlCommand cmd = new SqlCommand(sql,con);
           int res= cmd.ExecuteNonQuery();
            if (res >0)
            {
                return true;
            }
            else {
                return false;
            }
        }
    }
}