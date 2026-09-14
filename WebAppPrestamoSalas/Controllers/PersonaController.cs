using Microsoft.AspNetCore.Mvc;
using WebAppPrestamoSalas.Models;
using WebAppPrestamoSalas.Datos;

namespace WebAppPrestamoSalas.Controllers
{
    public class PersonaController : Controller
    {
        PersonaDA _datos = new PersonaDA();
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
        public IActionResult Guardar(PersonaModel objeto)
        {
            if (!ModelState.IsValid)
            {
                return View();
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
            var oPersona = _datos.Obtener(Id);
            return View(oPersona);
        }
        [HttpPost]
        public IActionResult Editar(PersonaModel objeto)
        {
            if (!ModelState.IsValid)
            {
                return View();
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
        public IActionResult ELiminar(int Id)
        {
            //var repo = new PersonaDA(); // o la clase/servicio que uses
            var persona = _datos.Obtener(Id); // debe devolver Model o null
            if (persona == null) return NotFound();
            return View(persona);
        }
        [HttpPost]
        public IActionResult Eliminar(PersonaModel objeto)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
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
