using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiPrestamoSalas.Custom;
using WebApiPrestamoSalas.Models;
using WebApiPrestamoSalas.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;


namespace WebApiPrestamoSalas.Controllers
{
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ApiController]
    public class TipoPlazoController : ControllerBase
    {

        private readonly DbprestamoSalasContext _context;

        public TipoPlazoController(DbprestamoSalasContext context)
        {
            _context = context;
        }


        [HttpGet]
        [Route("Lista")]
        public async Task<ActionResult<List<TipoPlazoDTO>>> Get()
        {
            var lista = await _context.TblTipoPlazos.ToListAsync();
            var listaDTO = new List<TipoPlazoDTO>();
            foreach (var item in lista)
            {
                var objetoDTO = new TipoPlazoDTO()
                {
                    Id = item?.Id ?? 0,
                    Nombre = item?.Nombre ?? string.Empty,
                    CantidadDias = item?.CantidadDias ?? 0,
                    FechaRegistro = item?.FechaRegistro ?? DateTime.MinValue,
                    FechaModificacion = item?.FechaModificacion ?? DateTime.MinValue
                };
                listaDTO.Add(objetoDTO);
            }
            return Ok(listaDTO);
        }

        [HttpGet]
        [Route("Buscar/{id:int}")]
        public async Task<ActionResult<TipoPlazoDTO>> Get(int id)
        {
            var item = await _context.TblTipoPlazos.FirstOrDefaultAsync(x => x.Id == id);
            if (item == null)
            {
                return NotFound();
            }
            var objetoDTO = new TipoPlazoDTO()
            {
                Id = item?.Id ?? 0,
                Nombre = item?.Nombre ?? string.Empty,
                CantidadDias = item?.CantidadDias ?? 0,
                FechaRegistro = item?.FechaRegistro ?? DateTime.MinValue,
                FechaModificacion = item?.FechaModificacion ?? DateTime.MinValue
            };
            return Ok(objetoDTO);
        }

        [HttpPost]
        [Route("Guardar")]
        public async Task<ActionResult<TipoPlazoDTO>> Post(TipoPlazoDTO objetoDTO)
        {
            try
            {
                var entidad = new TblTipoPlazo()
                {
                    Nombre = objetoDTO.Nombre,
                    CantidadDias = objetoDTO.CantidadDias,
                    FechaRegistro = DateTime.Now,
                    FechaModificacion = DateTime.Now
                };
                await _context.TblTipoPlazos.AddAsync(entidad);
                await _context.SaveChangesAsync();
                objetoDTO.Id = entidad.Id;
                return Ok(objetoDTO);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        [Route("Editar")]
        public async Task<ActionResult<TipoPlazoDTO>> Put(TipoPlazoDTO objetoDTO)
        {
            var entidad = await _context.TblTipoPlazos.FirstOrDefaultAsync(x => x.Id == objetoDTO.Id);
            if (entidad == null)
            {
                return NotFound();
            }
            entidad.Nombre = objetoDTO.Nombre;
            entidad.CantidadDias = objetoDTO.CantidadDias;
            entidad.FechaModificacion = DateTime.Now;
            try
            {
                _context.TblTipoPlazos.Update(entidad);
                await _context.SaveChangesAsync();
                return Ok(objetoDTO);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]


    }
}
