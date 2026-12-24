using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace Studentresult.Models
{
    public class admin:dbmngr
    {
        public int adminid { get; set; }
        public string Username { get; set; }
        public string   Password { get; set; }

        public admin adminshow()
        {
            string sql = "select * from admin where username='"+Username+"'And password='"+Password+"'";
            DataTable dt = ex2(sql);
            admin admin=new admin();
          
            if (dt.Rows.Count>0)
            {
                admin.adminid =Convert.ToInt32( dt.Rows[0][0].ToString());
                admin.Username = dt.Rows[0][1].ToString();
                return admin;
            }
            else
            {
                return null;
            }
            

        }
        public int totalstudent()
        {
            string sql = "select * from student";
            DataTable dt = ex2(sql);
            int res = dt.Rows.Count;
            return res;
        }
        public int totalcourse()
        {
            string sql = "select * from course";
            DataTable dt = ex2(sql);
            int res = dt.Rows.Count;
            return res;
        }
        public string addcourse()
        {
            string sql = "insert into course()";
        }


    }
}