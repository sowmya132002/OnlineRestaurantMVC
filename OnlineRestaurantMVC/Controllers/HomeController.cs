using OnlineRestaurantMVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace OnlineRestaurantMVC.Controllers
{
    public class HomeController : Controller
    {
        OnlineRestaurantDBEntities db = new OnlineRestaurantDBEntities();

        public ViewResult Index()
        {
            var categories = db.Categories.Where(c => c.IsActive == true).ToList();
            
            return View(categories);
        }
        public ViewResult FoodItems(int id)
        {
            var foods = db.FoodItems.Where(f => f.CategoryId == id).ToList();
            return View(foods);
        }
    }
}