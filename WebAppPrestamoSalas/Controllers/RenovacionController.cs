using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;
using System.Data.SqlClient;
using WebAppPrestamoSalas.Datos;
using WebAppPrestamoSalas.Models;

namespace WebAppPrestamoSalas.Controllers
{
 

    public class RenovacionController : Controller
    {
        private RenovacionDA _datos = new RenovacionDA();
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
        public IActionResult Guardar(RenovacionModel objeto)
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
        public IActionResult Editar(RenovacionModel objeto)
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
        public IActionResult Eliminar(RenovacionModel objeto)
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
        public IActionResult GuardarTransaccion(int id)
        {
            // Llenar ViewBags para los Comboboxes (Datos Foráneos)
            ViewBag.Personas = new SelectList(_personaDa.Listar(), "Id", "Nombre");
            ViewBag.TiposPlazo = new SelectList(_tipoPlazoDa.Listar(), "Id", "Nombre");
            var estadoCabecera = _estadoDa.Listar().Where(e => e.bstAplicaParaCabecera == true).ToList();
            //var estadoDetalle = _estadoDa.Listar().Where(e => e.bstAplicaParaCabecera == false).ToList();
            ViewBag.EstadosCabecera = new SelectList(estadoCabecera, "Id", "Nombre");
            ViewBag.ProcedenciaCapital = new SelectList(_procedenciaCapitalDa.Listar(), "Id", "Nombre");
            ViewBag.IdSolicitudCab = id;
            string vista = "";
            if (id > 0){vista = "SolicitudCab";}
            ViewBag.Vista = vista;
            return View(new RenovacionViewModel());
        }

        [HttpPost]
        public IActionResult GuardarTransaccion([FromBody] RenovacionViewModel model)
        {
            if (model == null || model.Cabecera == null || model.Detalles == null || model.Detalles.Count == 0 || model.Renovacion == null)
            {
                return Json(new { success = false, message = "Datos inválidos o sin detalles." });
            }

            bool respuesta = _datos.GuardarTransaccion(model);

            if (respuesta)
            {
                if (model.Vista == "SolicitudCab")
                {
                    return Json(new { success = true, redirectToUrl = Url.Action("Listar", "SolicitudCab") });
                }
                else 
                {
                    return Json(new { success = true, redirectToUrl = Url.Action("Listar", "Renovacion") });
                }
                
            }

            return Json(new { success = false, message = "Ocurrió un error al guardar en base de datos." });
        }

    }
}
