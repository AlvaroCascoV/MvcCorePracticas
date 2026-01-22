using Microsoft.AspNetCore.Mvc;

namespace MvcCorePracticas.Controllers
{
    public class MatematicasController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult SumarNumerosGet(int?numero1,int?numero2)
        {
            ViewData["SUMAGET"] = numero1 + " + " + numero2 + " = " + (numero1 + numero2);
            return View();
        }

        public IActionResult SumarNumerosPost()
        {
            return View();
        }
        [HttpPost]
        public IActionResult SumarNumerosPost(int?numero1, int?numero2)
        {
            if (numero1!=null && numero2!=null)
            {
                ViewData["SUMAPOST"] = numero1 + " + " + numero2 + " = " + (numero1 + numero2);
            }
            else
            {
                ViewData["SUMAPOST"] = "No has puesto numeros";
            }
            return View();
        }
    }
}
