using Microsoft.AspNetCore.Mvc;
using WebAppPrestamoSalas.Models;
using WebAppPrestamoSalas.Datos;

namespace WebAppPrestamoSalas.Controllers
{
    public class UsuarioController : Controller
    {
        UsuarioDA _datos = new UsuarioDA();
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
        public IActionResult Guardar(UsuarioModel objeto)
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
            var oUsuario = _datos.Obtener(Id);
            return View(oUsuario);
        }
        [HttpPost]
        public IActionResult Editar(UsuarioModel objeto)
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
            var repo = new UsuarioDA(); // o la clase/servicio que uses
            var usuario = repo.Obtener(Id); // debe devolver UsuarioModel o null
            if (usuario == null) return NotFound();
            return View(usuario);
        }
        [HttpPost]
        public IActionResult Eliminar(UsuarioModel objeto)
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
