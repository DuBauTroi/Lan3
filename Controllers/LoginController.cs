using Lan3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Lan3.Controllers
{
    public class LoginController : Controller
    {
        CompanyContext db = new CompanyContext();
        // GET: Login
        public ActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            var acc = db.Accouts.FirstOrDefault(a => a.username == username && a.password == password);
            if (acc == null)
            {
                ViewBag.msg = "Sai tên đăng nhập hoặc mật khẩu";
                return View();
            }
            else
            {
                Session["username"] = username;
                return RedirectToAction("Index", "Management");
            }
        }
        public ActionResult Logout()
        {
            Session.Abandon();
            return RedirectToAction("Index", "Management");
        }

    }
}