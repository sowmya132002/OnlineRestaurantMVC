using OnlineRestaurantMVC.Models;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace OnlineRestaurantMVC.Controllers
{
    public class AdminController : Controller
    {
        OnlineRestaurantDBEntities db = new OnlineRestaurantDBEntities();

        // 🔐 ADMIN ROLE CHECK
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                filterContext.Result =
                    RedirectToAction("Login", "Account");
            }
            base.OnActionExecuting(filterContext);
        }

        // ------------------ CATEGORY CRUD ------------------

        public ActionResult Categories()
        {
            return View(db.Categories.ToList());
        }

        [HttpGet]
        public ActionResult CreateCategory()
        {
            return View();
        }

        [HttpPost]
        public ActionResult CreateCategory(Category c)
        {
            if (ModelState.IsValid)
            {
                db.Categories.Add(c);
                db.SaveChanges();
                return RedirectToAction("Categories");
            }
            return View(c);
        }

        [HttpGet]
        public ActionResult EditCategory(int id)
        {
            var category = db.Categories.Find(id);
            if (category == null)
                return RedirectToAction("Categories");

            return View(category);
        }

        [HttpPost]
        public ActionResult EditCategory(Category c)
        {
            if (ModelState.IsValid)
            {
                db.Entry(c).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Categories");
            }
            return View(c);
        }

        public ActionResult DeleteCategory(int id)
        {
            var c = db.Categories.Find(id);
            if (c != null)
            {
                db.Categories.Remove(c);
                db.SaveChanges();
            }
            return RedirectToAction("Categories");
        }

        // ------------------ FOOD CRUD ------------------

        public ActionResult FoodItems()
        {
            return View(db.FoodItems.ToList());
        }

        [HttpGet]
        public ActionResult CreateFood()
        {
            ViewBag.CategoryId =
                new SelectList(db.Categories, "CategoryId", "CategoryName");
            return View();
        }

        [HttpPost]
        public ActionResult CreateFood(FoodItem f)
        {
            if (ModelState.IsValid)
            {
                db.FoodItems.Add(f);
                db.SaveChanges();
                return RedirectToAction("FoodItems");
            }

            ViewBag.CategoryId =
                new SelectList(db.Categories, "CategoryId", "CategoryName", f.CategoryId);

            return View(f);
        }
    }
}
