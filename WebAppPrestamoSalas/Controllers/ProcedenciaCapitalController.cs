using Microsoft.AspNetCore.Mvc;
using WebAppPrestamoSalas.Models;
using WebAppPrestamoSalas.Datos;

namespace WebAppPrestamoSalas.Controllers
{
    public class ProcedenciaCapitalController : Controller
    {
        private ProcedenciaCapitalDA _datos = new ProcedenciaCapitalDA();
        public IActionResult Listar()
        {
            var oLista = _datos.Listar();
            return View(oLista);
        }

        [HttpGet]
        public IActionResult Guardar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Guardar(ProcedenciaCapitalModel objeto)
        {
            if (!ModelState.IsValid)
            {
                return View(objeto);
            }
            var respuesta = _datos.Guardar(objeto);
            if (respuesta)
            {
                return RedirectToAction("Listar");
            }
            else
            {
                return View(objeto);
            }
        }

        [HttpGet]
        public IActionResult Editar(int Id)
        {
            var oObjeto = _datos.Obtener(Id);
            if (oObjeto == null) return NotFound();
            return View(oObjeto);
        }

        [HttpPost]
        public IActionResult Editar(ProcedenciaCapitalModel objeto)
        {
            if (!ModelState.IsValid)
            {
                return View(objeto);
            }
            var respuesta = _datos.Editar(objeto);
            if (respuesta)
            {
                return RedirectToAction("Listar");
            }
            else
            {
                return View(objeto);
            }
        }

        [HttpGet]
        public IActionResult Eliminar(int Id)
        {
            var oObjeto = _datos.Obtener(Id);
            if (oObjeto == null) return NotFound();
            return View(oObjeto);
        }

        [HttpPost]
        public IActionResult Eliminar(ProcedenciaCapitalModel objeto)
        {
            var respuesta = _datos.Eliminar(objeto.Id);
            if (respuesta)
            {
                return RedirectToAction("Listar");
            }
            else
            {
                return View(objeto);
            }
        }
    }
}
