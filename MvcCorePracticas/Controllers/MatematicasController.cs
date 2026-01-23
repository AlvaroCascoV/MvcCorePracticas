using Microsoft.AspNetCore.Mvc;
using MvcCorePracticas.Models;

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

        public IActionResult ConjeturaCollatz()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ConjeturaCollatz(int?numero)
        {
            List<int?> numerosCollatz = new List<int?>();
            ViewData["MENSAJE"]="";
            if (numero!=null)
            {
                numerosCollatz.Add(numero);
                while (numero!=1)
                {
                    if ((numero % 2)==0)
                    {
                        numero = numero / 2;
                    }
                    else
                    {
                        numero = (numero * 3) + 1;
                    }
                    numerosCollatz.Add(numero);
                }
                foreach (int? num in numerosCollatz)
                {
                    ViewData["MENSAJE"] += num.ToString() + ",";
                }
            }
            else
            {
                ViewData["MENSAJE"] = "numero no valido";
            }
            return View();
        }

        public IActionResult TablaMultiplicar()
        {
            return View();
        }
        [HttpPost]
        public IActionResult TablaMultiplicar(int numero)
        {
            TablaMulti model = new TablaMulti();
            for (int i = 1; i <=10 ; i++)
            {
                string operacion = numero + "*" + i;
                int resul = numero * i;
                model.resultados.Add(resul);
                model.operaciones.Add(operacion);
            }
            return View(model);
        }
    }
}
