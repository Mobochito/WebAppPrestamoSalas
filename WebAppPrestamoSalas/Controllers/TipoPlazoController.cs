using Microsoft.AspNetCore.Mvc;
using WebAppPrestamoSalas.Models;
using WebAppPrestamoSalas.Datos;

namespace WebAppPrestamoSalas.Controllers
{
    public class TipoPlazoController : Controller
    {
        private TipoPlazoDA _datos = new TipoPlazoDA();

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
        public IActionResult Guardar(TipoPlazoModel objeto)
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
        public IActionResult Editar(TipoPlazoModel objeto)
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
        public IActionResult Eliminar(TipoPlazoModel objeto)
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


        [HttpGet]
        public JsonResult ObtenerDiasPorId(int id)
        {
            var tipoPlazoDa = new TipoPlazoDA();
            var tipoPlazo = tipoPlazoDa.Obtener(id);

            if (tipoPlazo == null)
            {
                return Json(new { success = false, dias = 0, message = "Tipo de Plazo no encontrado." });
            }

            // Retorna la propiedad que mapea los días en tu modelo (ej. CantidadDias)
            return Json(new { success = true, dias = tipoPlazo.CantidadDias });
        }
    }
}
