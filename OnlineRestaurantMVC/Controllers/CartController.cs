using OnlineRestaurantMVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace OnlineRestaurantMVC.Controllers
{
    public class CartController : Controller
    {
        public List<CartItem> GetCart()
        {
            if (Session["Cart"] == null)
                Session["Cart"] = new List<CartItem>();

            return (List<CartItem>)Session["Cart"];
        }

        public ActionResult AddToCart(int id, string name, decimal price)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(c => c.ProductId == id);
            if (item == null)
            {
                cart.Add(new CartItem
                {
                    ProductId = id,
                    ProductName = name,
                    Price = price,
                    Quantity = 1
                });
            }
            else
            {
                item.Quantity++;
            }

            return RedirectToAction("ViewCart");
        }

        public ActionResult ViewCart()
        {
            return View(GetCart());
        }
    }
}