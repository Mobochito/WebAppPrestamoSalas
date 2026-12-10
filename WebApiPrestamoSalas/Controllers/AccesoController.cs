using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiPrestamoSalas.Custom;
using WebApiPrestamoSalas.Models;
using WebApiPrestamoSalas.Models.DTOs;
using Microsoft.AspNetCore.Authorization;


namespace WebApiPrestamoSalas.Controllers
{
    [Route("api/[controller]")]
    [AllowAnonymous]
    [ApiController]
    public class AccesoController : ControllerBase
    {
        private readonly DbprestamoSalasContext _context;
        private readonly Utilidades _utilidades;
        public AccesoController(DbprestamoSalasContext context, Utilidades utilidades)
        {
            _context = context;
            _utilidades = utilidades;
        }

        [HttpPost]
        [Route("Registrarse")]
        public async Task<IActionResult> Registrase(UsuarioDTO objeto)
        {
            var modeloUsuario = new TblUsuario()
            {
                Usuario = objeto.Usuario,
                Email= objeto.Email,
                Contrasenia = _utilidades.encriptarSHA256(objeto.Contrasenia),
                FechaRegistro = System.DateTime.Now,
                FechaModificacion=System.DateTime.Now
            } ;

            await _context.TblUsuarios.AddAsync(modeloUsuario);
            await _context.SaveChangesAsync();
            if (modeloUsuario.Id !=0)
            {
                return StatusCode(StatusCodes.Status200OK,new {isSuccess = true});
            }
            else
            {
                return StatusCode(StatusCodes.Status200OK,new {isSuccess = false});
            }
        }

        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login(LoginDTO objeto)
        {
            var usuarioEncontrado = await _context.TblUsuarios
                                    .Where(u=> 
                                        u.Email == objeto.Email &&
                                        u.Contrasenia == _utilidades.encriptarSHA256(objeto.Contrasenia)
                                    ).FirstOrDefaultAsync();
            
            if (usuarioEncontrado ==null)
            {
                return StatusCode(StatusCodes.Status200OK,new {isSuccess= false,token = ""});
            }
            else
            {
                return StatusCode(StatusCodes.Status200OK,new {isSuccess=true,token = _utilidades.generarJWT(usuarioEncontrado)});
            }
        }
    }
}
