using System.Linq;
using System.Web.Mvc;
using AzaleaDrinks;
using AzaleaDrinks.Models;

namespace AzaleaDrinks.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            using (Entities1 db = new Entities1())
            {
                ViewBag.Featured = db.Products
                .Where(p => p.IsActive)
                .Take(5)
                .ToList();
            }
            return View();
        }

        public ActionResult About()
        {
            return View();
        }

        public ActionResult Promotions()
        {
            return View();
        }

        public ActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Contact(string name, string email, string message)
        {
            if (!string.IsNullOrWhiteSpace(name) &&
                !string.IsNullOrWhiteSpace(email) &&
                !string.IsNullOrWhiteSpace(message))
            {
                ContactRepository.Save(name, email, message);
                ViewBag.Sent = true;
            }

            return View();
        }
    }
}
