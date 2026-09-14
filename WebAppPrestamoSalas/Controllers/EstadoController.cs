using Microsoft.AspNetCore.Mvc;
using WebAppPrestamoSalas.Models;
using WebAppPrestamoSalas.Datos;

namespace WebAppPrestamoSalas.Controllers
{
    public class EstadoController : Controller
    {
        private EstadoDA _datos = new EstadoDA();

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
        public IActionResult Guardar(EstadoModel objeto)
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
        public IActionResult Editar(EstadoModel objeto)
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
        public IActionResult Eliminar(EstadoModel objeto)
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
        public JsonResult ObtenerEstadosPorDestino(bool aplicaParaCabecera)
        {
            var estadoDa = new EstadoDA();
            // Asumiendo que tu método Listar() trae todos los estados de la base de datos
            var listaCompleta = estadoDa.Listar();

            // Filtramos usando LINQ según la propiedad de tu modelo EstadoModel
            var listaFiltrada = listaCompleta
                .Where(x => x.bstAplicaParaCabecera == aplicaParaCabecera)
                .Select(x => new { id = x.Id, nombre = x.Nombre })
                .ToList();

            return Json(listaFiltrada);
        }

    }
}
