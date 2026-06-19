using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace MarcasBlancasApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MarcasController : ControllerBase
    {
        [HttpGet("subdivisiones")]
        public IActionResult GetSubdivisiones()
        {
            var subdivisiones = new List<object>
            {
                new { Tipo = "Tradicional", Generacion = "Primera", Descripcion = "Mismo nombre de la cadena. Fondo blanco original." },
                new { Tipo = "Segunda Generación", Generacion = "Segunda", Descripcion = "Compite con líderes del mercado (Ej: Carrefour)." },
                new { Tipo = "Marcas Privadas", Generacion = "Tercera", Descripcion = "Marca única y propia exclusiva (Ej: First Line)." }
            };
            return Ok(subdivisiones);
        }

        [HttpGet("calcular-ahorro/{precioTradicional}/{esPostre}")]
        public IActionResult CalcularAhorro(double precioTradicional, bool esPostre)
        {
            // Aplica 50% si es postre (0.50), sino 45% (0.45) para bebidas y lácteos según el caso
            double porcentajeAhorro = esPostre ? 0.50 : 0.45;
            double precioMarcaBlanca = precioTradicional * (1 - porcentajeAhorro);
            
            return Ok(new {
                PrecioOriginal = precioTradicional,
                PrecioMarcaBlanca = precioMarcaBlanca,
                AhorroTotal = precioTradicional - precioMarcaBlanca
            });
        }
    }
}