using Microsoft.AspNetCore.Mvc;

namespace Ejercicio1_MVC.Controllers
{
    public class ArticulosController : Controller
    {
        public IActionResult Articulo(int id)
        {
            ViewBag.Mensaje = $"Cargando artículo ID: {id}";
            Console.WriteLine($"Artículo solicitado con ID: {id}");
            return View();
        }
    }
}
