using Ejercicio1_MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace Ejercicio1_MVC.Controllers
{
    public class UsuarioController : Controller
    {
        public IActionResult Perfil()
        {
            var model = new PerfilViewModel
            {
                Nombre = "Marcos Palomo",
                Email = "marcos.palomomendez.25@campusfp.es",
                EsAdmin = true
            };
            ViewBag.TituloPagina = "Mi Perfil de Usuario";
            ViewData["FechaActual"] = DateTime.Now.ToShortDateString();
            return View(model);
        }
    }
}