using System.Web.Mvc;
using AzaleaDrinks.Models;

namespace AzaleaDrinks.Controllers
{
    public class AccountController : Controller
    {
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string email, string password)
        {
            int id = AccountRepository.Login(email, password);

            if (id > 0)
            {
                Session["UserId"] = id;
                Session["UserName"] = AccountRepository.Name(id);

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Email hoặc mật khẩu chưa đúng.";
            return View();
        }

        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Register(string name, string email, string password, string confirm)
        {
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(email) ||
                password == null || password.Length < 6)
            {
                ViewBag.Error = "Vui lòng nhập đủ thông tin. Mật khẩu tối thiểu 6 ký tự.";
                return View();
            }

            if (password != confirm)
            {
                ViewBag.Error = "Mật khẩu nhập lại chưa khớp.";
                return View();
            }

            if (!AccountRepository.Register(name, email, password))
            {
                ViewBag.Error = "Email này đã được sử dụng.";
                return View();
            }

            return RedirectToAction("Login");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}