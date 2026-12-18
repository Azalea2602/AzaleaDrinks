using System.Linq;
using System.Web.Mvc;
using AzaleaDrinks;

namespace AzaleaDrinks.Controllers
{
    public class ProductController : Controller
    {
        public ActionResult Index(string q)
        {
            ViewBag.Keyword = q;
            using (Entities1 db = new Entities1())
            {
                var products = db.Products
                    .Where(p => p.IsActive &&
                        (string.IsNullOrEmpty(q) ||
                        p.Name.Contains(q) ||
                        (p.Description != null && p.Description.Contains(q))))
                    .ToList();

                return View(products);
            }
        }

        public ActionResult Details(int id)
        {
            using (Entities1 db = new Entities1())
            {
                var p = db.Products.FirstOrDefault(x =>
                    x.ProductId == id && x.IsActive);

                if (p == null)
                    return HttpNotFound();

                return View(p);
            }
        }
    }
}