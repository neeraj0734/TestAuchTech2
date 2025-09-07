using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using TestAuchTechAuthentication.Models;

namespace TestAuchTechAuthentication.Controllers
{
    public class AccountController : Controller
    {
        UserDBContext db = new UserDBContext();
        // GET: Account

        [HttpGet]
        public ActionResult Login()
        {
            ViewBag.userrole = db.UserRoles.ToList();
            return View();
        }

        [HttpPost]
        public ActionResult Login(string Email, string Password)
        {
            ViewBag.userrole = db.UserRoles.ToList();
            var user = db.Users.Where(a => a.Email == Email && a.Password == Password).FirstOrDefault();
            if(user != null)
            {
                FormsAuthentication.SetAuthCookie("Email",false);
                Session["Email"] = Email;

                TempData["LoggedIn"] = "Login successfully!";
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpGet]
        public ActionResult Register()
        {
            ViewBag.userrole = db.UserRoles.ToList();
            return View();
        }
        [HttpPost]
        public ActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                db.Users.Add(user);
                int res = db.SaveChanges();
                if (res > 0)
                {
                    TempData["success"] = "Registered successfully!";
                    return RedirectToAction("Index", "Home");
                }
            }
            return View();
        }
        public ActionResult Logout()
        {
            Session["Email"] = null;
            Session.Abandon();
            TempData["LoggedOut"] = "Logged out";
            return RedirectToAction("Index","Home");
        }
        public ActionResult Index()
        {
            return View();
        }
    }
}