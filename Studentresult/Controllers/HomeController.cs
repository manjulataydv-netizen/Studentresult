using Studentresult.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Studentresult.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Index(student s)
        {
            var res = s.show();
            if(res!=null)
            {
                Session["result"]=res;
                return RedirectToAction("Student");
            }
            else
            {
                ViewBag.msg = "Sorry Please Enter Correct Roll Number";
                return View();
            }
            
        }
        public ActionResult Student()
        {
            var res = Session["result"] as student;
            return View(res);
        }
    }
}