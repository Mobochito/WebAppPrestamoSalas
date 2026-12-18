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
                if (EsSolicitudFetch())
                {
                    return Json(new
                    {
                        success = false,
                        message = "Verifique los datos ingresados.",
                        errors = ObtenerErroresModelState()
                    });
                }

                TempData["MensajeError"] = "Verifique los datos ingresados.";
                return View(objeto);
            }

            var respuesta = _datos.Guardar(objeto);
            if (respuesta)
            {
                TempData["MensajeSuccess"] = "Registro guardado correctamente.";

                if (EsSolicitudFetch())
                {
                    return Json(new
                    {
                        success = true,
                        message = "Registro guardado correctamente.",
                        redirectToUrl = Url.Action("Listar", "Estado")
                    });
                }

                return RedirectToAction("Listar");
            }
            else
            {
                if (EsSolicitudFetch())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No se pudo guardar el registro."
                    });
                }

                TempData["MensajeError"] = "No se pudo guardar el registro.";
                return View(objeto);
            }
        }

        [HttpGet]
        public IActionResult Editar(int Id)
        {
            var oObjeto = _datos.Obtener(Id);
            if (oObjeto == null || oObjeto.Id == 0) return NotFound();
            return View(oObjeto);
        }

        [HttpPost]
        public IActionResult Editar(EstadoModel objeto)
        {
            if (!ModelState.IsValid)
            {
                if (EsSolicitudFetch())
                {
                    return Json(new
                    {
                        success = false,
                        message = "Verifique los datos ingresados.",
                        errors = ObtenerErroresModelState()
                    });
                }

                TempData["MensajeError"] = "Verifique los datos ingresados.";
                return View(objeto);
            }

            var respuesta = _datos.Editar(objeto);
            if (respuesta)
            {
                TempData["MensajeSuccess"] = "Registro actualizado correctamente.";

                if (EsSolicitudFetch())
                {
                    return Json(new
                    {
                        success = true,
                        message = "Registro actualizado correctamente.",
                        redirectToUrl = Url.Action("Listar", "Estado")
                    });
                }

                return RedirectToAction("Listar");
            }
            else
            {
                if (EsSolicitudFetch())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No se pudo actualizar el registro."
                    });
                }

                TempData["MensajeError"] = "No se pudo actualizar el registro.";
                return View(objeto);
            }
        }

        [HttpGet]
        public IActionResult Eliminar(int Id)
        {
            var oObjeto = _datos.Obtener(Id);
            if (oObjeto == null || oObjeto.Id == 0) return NotFound();
            return View(oObjeto);
        }

        [HttpPost]
        public IActionResult Eliminar(EstadoModel objeto)
        {
            if (objeto.Id <= 0)
            {
                if (EsSolicitudFetch())
                {
                    return Json(new
                    {
                        success = false,
                        message = "Registro no válido para eliminar."
                    });
                }

                TempData["MensajeError"] = "Registro no válido para eliminar.";
                return View(objeto);
            }

            var respuesta = _datos.Eliminar(objeto.Id);
            if (respuesta)
            {
                TempData["MensajeSuccess"] = "Registro eliminado correctamente.";

                if (EsSolicitudFetch())
                {
                    return Json(new
                    {
                        success = true,
                        message = "Registro eliminado correctamente.",
                        redirectToUrl = Url.Action("Listar", "Estado")
                    });
                }

                return RedirectToAction("Listar");
            }
            else
            {
                if (EsSolicitudFetch())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No se pudo eliminar el registro."
                    });
                }

                TempData["MensajeError"] = "No se pudo eliminar el registro.";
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

        private bool EsSolicitudFetch()
        {
            return string.Equals(Request.Headers["X-Requested-With"], "Fetch", StringComparison.OrdinalIgnoreCase);
        }

        private List<string> ObtenerErroresModelState()
        {
            return ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage) ? "Dato inválido." : e.ErrorMessage)
                .ToList();
        }

    }
}
