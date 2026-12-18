using System.Web.Mvc;
using AzaleaDrinks.Models;
namespace AzaleaDrinks.Controllers
{
    public class InvoiceController : Controller
    {
        public ActionResult Details(int id){if(Session["UserId"]==null)return RedirectToAction("Login","Account");int uid=(int)Session["UserId"];var repo=new InvoiceRepository();var items=repo.Details(id,uid);if(items.Count==0)return HttpNotFound();ViewBag.Total=repo.Total(id,uid);ViewBag.InvoiceId=id;return View(items);}
    }
}
