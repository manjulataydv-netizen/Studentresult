using Studentresult.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Configuration;
using System.Web;
using System.Web.Mvc;

namespace Studentresult.Controllers
{
    public class AdminController : Controller
    {
        // GET: Admin
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Index(admin ad)
        { 
            var res = ad.adminshow();
            if (res != null) {
                Session["admin"]=res;
                return RedirectToAction("dashboard");
            }
            else
            {
                ViewBag.msg = "credential is incorrect";
            }

                return View();
        }
        public ActionResult dashboard()
        {
            var user = Session["admin"] as admin;
            admin ad = new admin();
            if (user != null)
            {
                int res = ad.totalstudent();
                ViewBag.res = res;
                student stu = new student();
                int ress = stu.firstadmission();
                ViewBag.msg = ress;
                int nya = stu.newadmission();
                ViewBag.mg = nya;
                int course = ad.totalcourse();
                ViewBag.crs = course;

                return View(user);
                
            }
            else
            {
                return RedirectToAction("index");
            }

        }
        public ActionResult addstudent()
        { 


            return View();
        }
        [HttpPost]
        public ActionResult addstudent(student stu)
        {
             string res = stu.add();
            ViewBag.msg = res;
            return View();
        }

        public ActionResult allstudent(student st)
        {
            List<student> lst = st.allstudent();
            return View(lst);
        }
       
        public ActionResult delete(int id)
        {
            student st = new student();
            string res = st.delete(id);
            return RedirectToAction("allstudent");
        }
        public ActionResult edit(int id,student st)
        {
            student dt =st.show2(id);
            return View(dt);

        }
        [HttpPost]
        public ActionResult edit(student stu)
        {
            string res = stu.update();
            ViewBag.msg = res;

            return RedirectToAction("allstudent");

        }


    }
}
