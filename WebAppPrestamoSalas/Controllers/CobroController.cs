using Microsoft.AspNetCore.Mvc;
using WebAppPrestamoSalas.Datos;
using WebAppPrestamoSalas.Models;

namespace WebAppPrestamoSalas.Controllers
{
    public class CobroController : Controller
    {
        CobroDA _datos = new CobroDA();

        public IActionResult Listar()
        {
            var oLista = _datos.Listar();
            return View(oLista);
        }

        
        [HttpGet]
        public IActionResult ListarPorCobrar(DateTime? fechaCorte)
        {
            // Si no se envía fecha, se obtiene el último día del mes en vigencia
            DateTime fechaEfectiva = fechaCorte ?? ObtenerUltimoDiaDelMesActual();

            // Pasamos la fecha a la vista a través de ViewBag para mostrarla en un input de fecha/filtro
            ViewBag.FechaCorte = fechaEfectiva.ToString("yyyy-MM-dd");

            // Ejecutamos el método del DA enviando la fecha calculada o recibida
            var oLista = _datos.ListarPorCobrar(fechaEfectiva);

            return View(oLista);
        }

        // Método auxiliar para obtener el último día del mes en curso
        private DateTime ObtenerUltimoDiaDelMesActual()
        {
            DateTime hoy = DateTime.Today;
            int diasEnElMes = DateTime.DaysInMonth(hoy.Year, hoy.Month);
            return new DateTime(hoy.Year, hoy.Month, diasEnElMes);
        }

        [HttpGet]
        public IActionResult Guardar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Guardar(CobroModel objeto)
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
            var oCobro = _datos.Obtener(Id);
            return View(oCobro);
        }

        [HttpPost]
        public IActionResult Editar(CobroModel objeto)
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
        public IActionResult BuscarCuotaPorCobrar(int Id)
        {
            var oCobro = _datos.ObtenerCuota(Id);
            return View(oCobro);
        }

        // POST: Cobro/Guardar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult GuardarCuotaPorCobrar(CobroViewModel modelo)
        {
            // 1. Total exigible (Monto por Cobrar + Monto por Mora)
            decimal moraEfectiva = modelo.AplicarMora ? modelo.MontoPorMora : 0;
            decimal totalExigible = modelo.MontoPorCobrar + moraEfectiva;

            // 2. Validación en backend de la regla de negocio
            if (modelo.MontoCobro < 0)
            {
                ModelState.AddModelError("MontoCobro", $"El monto a cobrar no puede ser menor a CERO.");
            }
            else if (modelo.MontoCobro > totalExigible)
            {
                ModelState.AddModelError("MontoCobro", $"El monto a cobrar no puede ser mayor a ${totalExigible:N2}.");
            }

            // 3. Si el modelo no es válido, recargar la vista con los datos del modelo
            if (!ModelState.IsValid)
            {
                // Asegurar que el saldo se mantenga calculado para renderizar la vista
                modelo.Saldo = totalExigible - modelo.MontoCobro;
                return View("BuscarCuotaPorCobrar", modelo);
            }

            try
            {
                // 4. Calcular saldo final y guardar mediante la capa DA
                modelo.Saldo = totalExigible - modelo.MontoCobro;

                string nota = $"Mora condonada: ${modelo.MontoPorMora.ToString("N2", System.Globalization.CultureInfo.InvariantCulture)} ({modelo.DiasPorMora} días de atraso)";
                string observacion = (modelo.Observacion ?? string.Empty).Trim();
                if (!modelo.AplicarMora && modelo.MontoPorMora > 0)
                {
                    if (!observacion.Contains(nota))
                    {
                        observacion = string.IsNullOrEmpty(observacion) ? nota : $"{observacion} | {nota}";
                    }
                }
                else if (observacion.Contains(nota))
                {
                    observacion = observacion.Replace(" | " + nota, "").Replace(nota + " | ", "").Replace(nota, "").Trim();
                }

                CobroModel cobro = new CobroModel()
                {
                    IdSolicitudCab = modelo.IdSolicitudCab,
                    IdSolicitudDet = modelo.IdSolicitudDet,
                    Monto = modelo.MontoCobro,
                    Fecha = modelo.FechaCobro,
                    Observacion = observacion,
                    FechaRegistro = DateTime.Now,
                    MontoPorMora = moraEfectiva,
                    DiasPorMora = modelo.DiasPorMora,
                };

                bool guardadoExitoso = _datos.GuardarTransaccion(cobro);

                if (guardadoExitoso)
                {

                    TempData["MensajeSuccess"] = "El cobro se ha registrado exitosamente.";
                    return RedirectToAction("ListarPorCobrar");
                }
                else
                {
                    TempData["MensajeError"] = "No se pudo registrar el cobro en la base de datos.";
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Ocurrió un error inesperado: {ex.Message}");
            }

            return View("BuscarCuotaPorCobrar", modelo);
        }

        [HttpGet]
        public IActionResult Eliminar(int Id)
        {
            var repo = new CobroDA();
            var cobro = repo.Obtener(Id);
            if (cobro == null) return NotFound();
            return View(cobro);
        }

        [HttpPost]
        public IActionResult Eliminar(CobroModel objeto)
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
