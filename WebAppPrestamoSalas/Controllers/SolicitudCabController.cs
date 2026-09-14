using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebAppPrestamoSalas.Datos;
using WebAppPrestamoSalas.Models;

namespace WebAppPrestamoSalas.Controllers
{

    
    public class SolicitudCabController : Controller
    {
        private SolicitudCabDA _datos = new SolicitudCabDA();
        private SolicitudDetDA _datosDet = new SolicitudDetDA();
        private PersonaDA _personaDa = new PersonaDA();
        private TipoPlazoDA _tipoPlazoDa = new TipoPlazoDA();
        private EstadoDA _estadoDa = new EstadoDA();
        private ProcedenciaCapitalDA _procedenciaCapitalDa = new ProcedenciaCapitalDA();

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
        public IActionResult Guardar(SolicitudCabModel objeto)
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
        public IActionResult Editar(SolicitudCabModel objeto)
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
        public IActionResult Eliminar(SolicitudCabModel objeto)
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
        public IActionResult ObtenerSolicitudTarget(int id)
        {
            try
            {
                var oObjeto = _datos.ObtenerTarget(id);
                if (oObjeto == null) return NotFound();

                var oObjetoDet = _datosDet.ListarPorSolicitud(id);
                if (oObjetoDet == null) return NotFound();

                SolicitudTargetViewModel solicitudTarget = new SolicitudTargetViewModel
                {
                    Cabecera = oObjeto,
                    Detalles = oObjetoDet
                };

                // Si la solicitud viene por AJAX, devolver la vista parcial
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return PartialView("_SolicitudTargetCabeceraDetalleModal", solicitudTarget);
                }

               
                // Devolver la vista parcial
                return PartialView("_SolicitudTargetCabeceraDetalleModal", solicitudTarget);
            }
            catch (Exception ex)
            {
                // Log del error completo
                Console.WriteLine($"ERROR en ObtenerSolicitudTarget: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");

                // Devolver error detallado para debug
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
           
        }

        [HttpGet]
        public IActionResult GuardarSolicitud()
        {
            var solicitudDTO = new Models.DTO.SolicitudDTO();
            return View("Solicitud", solicitudDTO);
        }
        [HttpGet]
        public IActionResult GuardarTransaccional()
        {
            // Llenar ViewBags para los Comboboxes (Datos Foráneos)
            ViewBag.Personas = new SelectList(_personaDa.Listar(), "Id", "Nombre");
            ViewBag.TiposPlazo = new SelectList(_tipoPlazoDa.Listar(), "Id", "Nombre");
            var estadoCabecera = _estadoDa.Listar().Where(e => e.bstAplicaParaCabecera == true).ToList();
            //var estadoDetalle = _estadoDa.Listar().Where(e => e.bstAplicaParaCabecera == false).ToList();
            ViewBag.EstadosCabecera = new SelectList(estadoCabecera, "Id", "Nombre");
            ViewBag.ProcedenciaCapital = new SelectList(_procedenciaCapitalDa.Listar(), "Id", "Nombre");

            return View(new SolicitudViewModel());
        }
        [HttpPost]
        public IActionResult GuardarTransaccional([FromBody] SolicitudViewModel model)
        {
            if (model == null || model.Cabecera == null || model.Detalles == null || model.Detalles.Count == 0)
            {
                return Json(new { success = false, message = "Datos inválidos o sin detalles." });
            }

            bool respuesta = _datos.GuardarTransaccional(model);

            if (respuesta)
            {
                return Json(new { success = true, redirectToUrl = Url.Action("Listar", "SolicitudCab") });
            }

            return Json(new { success = false, message = "Ocurrió un error al guardar en base de datos." });
        }
        // Endpoint auxiliar para obtener datos del plazo vía AJAX
        [HttpGet]
        public JsonResult ObtenerDiasTipoPlazo(int idTipoPlazo)
        {
            var tipoPlazo = _tipoPlazoDa.Obtener(idTipoPlazo);
            return Json(new { nombre = tipoPlazo?.Nombre, dias = tipoPlazo?.CantidadDias ?? 0 });
        }

        [HttpGet]
        public JsonResult ObtenerPrestamosActivos(int idPersona)
        {
            var lista = _datos.ListarActivos(idPersona);
            return Json(lista);
        }

        [HttpGet]
        public JsonResult ObtenerSolicitud(int id)
        {
            var objeto = _datos.Obtener(id);
            return Json(objeto);
        }


        [HttpPost]
        public JsonResult EditarObservacion(int idSolicitudCab,string observacion)
        {
            var result = _datos.EditarObservacion(idSolicitudCab, observacion);
            return Json(new { success = result });
        }


    }
}
