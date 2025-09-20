using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using GarajeMVC.Models;

namespace GarajeMVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
           
            Garaje garaje = new Garaje(1, "Tu Nombre Completo", 10, 0);

          
            garaje.ingresarauto(new Auto(1, "Toyota", "HAG 3034"));
            garaje.ingresarauto(new Auto(2, "Honda", "HAZ 8990"));
            garaje.ingresarauto(new Auto(3, "Nissan", "ZAW 2019"));
            return View(garaje);
        }
    }
}
