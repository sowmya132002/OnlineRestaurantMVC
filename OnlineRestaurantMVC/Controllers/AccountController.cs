using OnlineRestaurantMVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace OnlineRestaurantMVC.Controllers
{
    public class AccountController : Controller
    {
        OnlineRestaurantDBEntities db = new OnlineRestaurantDBEntities();

        // GET: Login
        public ViewResult Login()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            var user = db.Users
                         .FirstOrDefault(u => u.Username == username
                                           && u.Password == password);

            if (user != null)
            {
                // Store user info in Session
                Session["UserId"] = user.UserId;
                Session["Username"] = user.Username;
                Session["Role"] = user.Role;

                // ROLE BASED REDIRECT
                if (user.Role == "Admin")
                    return RedirectToAction("Categories", "Admin");
                else
                    return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Invalid Username or Password";
            return View();
        }

        // LOGOUT
        public RedirectToRouteResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }

}