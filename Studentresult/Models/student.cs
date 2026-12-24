using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Web;

namespace Studentresult.Models
{
    public class student:dbmngr
    {
        public int SId { get; set; }
        public string Rnumber{ get; set; }
        public string Name { get; set; }
        public string Hindi { get; set; }
        public string English { get; set; }
        public string Math{ get; set; }
        public string Science { get; set; }
        public string Computer{ get; set; }
         
        
        public List<student> allstudent()
        {
            string sql = "select * from student";
            DataTable dt = ex2(sql);
            List<student> lst = new List<student>();
            foreach (DataRow dr in dt.Rows)
            {
                student s = new student();
                s.SId = Convert.ToInt32(dr[0].ToString());
                s.Rnumber = dr[1].ToString();
                s.Name = dr[2].ToString();
                s.Hindi = dr[3].ToString();
                s.English =dr[4].ToString();
                s.Math = dr[5].ToString();
                s.Science = dr[6].ToString();
                s.Computer = dr[7].ToString();
                lst.Add(s);


            }
            return lst;
        }

        public student show2(int id)
        {
            string sql = "select * from student where Sid='" + id + "'";
            DataTable dt = ex2(sql);

            student s = new student();
            if (dt.Rows.Count > 0)
            {
                s.SId = Convert.ToInt32(dt.Rows[0][0].ToString());
                s.Rnumber = dt.Rows[0][1].ToString();
                s.Name = dt.Rows[0][2].ToString();
                s.Hindi = dt.Rows[0][3].ToString();
                s.English = dt.Rows[0][4].ToString();
                s.Math = dt.Rows[0][5].ToString();
                s.Science = dt.Rows[0][6].ToString();
                s.Computer = dt.Rows[0][7].ToString();
                return s;
            }
            else
            {
                return null;
            }



        }

        public student show()
        {
            string sql = "select * from student where rnumber='"+Rnumber+"'";
            DataTable dt=ex2(sql);
            student s = new student();
            if (dt.Rows.Count>0)
            {
                s.SId = Convert.ToInt32( dt.Rows[0][0].ToString());
                s.Rnumber=dt.Rows[0][1].ToString();
                s.Name=dt.Rows[0][2].ToString();
                s.Hindi=dt.Rows[0][3].ToString();
                s.English=dt.Rows[0][4].ToString();
                s.Math=dt.Rows[0][5].ToString();
                s.Science = dt.Rows[0][6].ToString();
                s.Computer= dt.Rows[0][7].ToString();
                return s;
            }
            else
            {
                return null;
            }
               


        }
        public string update()
        {
            string sql = " update student set rnumber='"+Rnumber+"',name='"+Name+"',hindi='"+Hindi+"',english='"+English+"',math='"+Math+"',science='"+Science+"',computer='"+Computer+"' where sid='"+SId+"'";
            bool res = execute(sql);

            if (res == true)
            {
                return "data updated";

            }
            else
            {
                return "sorry";
            }
        }


        public string add()
        {
            string sql = "insert into student (rnumber,name,hindi,english,math,science,computer)values('"+Rnumber+"','"+Name+"','"+Hindi+"','"+English+"','"+Math+"','"+Science+"','"+Computer+"') ";
            bool res = execute(sql);

            if (res==true)
            {
                return "data inserted";

            }
            else
            {
                return "sorry";
            }
        }
        public string delete(int id)
        {
            string sql = "delete from student where Sid='"+id+"'";
            bool res = execute(sql);

            if (res == true)
            {
                return "data deleted";

            }
            else
            {
                return "sorry";
            }
        }
        public int firstadmission()
        {
            string sql = "select min(sid) from student ";
            int res = ex(sql);
            return res;

        }
        public int newadmission()
        {
            string sql = "select max(sid) from student ";
            int res = ex(sql);
            return res;

        }





    }


}