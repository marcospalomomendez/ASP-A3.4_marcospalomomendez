using Ejercicio1_MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace Ejercicio1_MVC.Controllers
{
    public class RegistroController : Controller
    {
        
        public IActionResult Login()
        {
            return View();
        }
        
        [HttpPost]
        public IActionResult Login(LoginModel model)
        {
            if (model.Usuario == "admin")
            {
                return RedirectToAction("Usuario");
            }

            return View(model);
        }
    }
}