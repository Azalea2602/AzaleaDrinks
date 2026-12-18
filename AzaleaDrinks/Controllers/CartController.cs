using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using AzaleaDrinks.Models;
namespace AzaleaDrinks.Controllers
{
    public class CartController : Controller
    {
        private List<CartItem> Cart { get { if(Session["Cart"]==null) Session["Cart"]=new List<CartItem>(); return (List<CartItem>)Session["Cart"]; } }
        public ActionResult Index(){return View(Cart);}
        [HttpPost] public ActionResult Add(int id){var p=new ProductRepository().Get(id);if(p!=null){var item=Cart.FirstOrDefault(x=>x.ProductId==id);if(item==null)Cart.Add(new CartItem{ProductId=p.ProductId,Name=p.Name,ImageUrl=p.ImageUrl,Price=p.Price,Quantity=1});else item.Quantity++;}return RedirectToAction("Index");}
        [HttpPost] public ActionResult Change(int id,int delta){var item=Cart.FirstOrDefault(x=>x.ProductId==id);if(item!=null){item.Quantity+=delta;if(item.Quantity<=0)Cart.Remove(item);}return RedirectToAction("Index");}
        [HttpPost] public ActionResult Remove(int id){var item=Cart.FirstOrDefault(x=>x.ProductId==id);if(item!=null)Cart.Remove(item);return RedirectToAction("Index");}
        [HttpPost] public ActionResult Checkout(){if(Session["UserId"]==null)return RedirectToAction("Login","Account");if(Cart.Count==0)return RedirectToAction("Index");int id=new InvoiceRepository().Checkout((int)Session["UserId"],Cart);Session["Cart"]=new List<CartItem>();return RedirectToAction("Details","Invoice",new{id=id});}
    }
}
