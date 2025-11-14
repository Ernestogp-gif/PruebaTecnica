using Core.Entities;
using Infrastructure.Queries;
using Infrastructure.Queries.interfaces;
using Microsoft.AspNetCore.Mvc;

namespace PruebaTecnicaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlumnoController : ControllerBase
    {

        private readonly IAlumnoQuery _alumnoQuery;

        public AlumnoController(IAlumnoQuery alumnoQuery)
        {
            _alumnoQuery = alumnoQuery;
        }


        [Route("saludar")]
        [HttpGet]
        public ActionResult Saludo()
        {
            return Ok("Saludos Inlearning");
        }

        [HttpGet("ListarPorAula")]
        public async Task<IActionResult> ListarPorAula(int idAula)
        {
            var alumnos = await _alumnoQuery.ListarAlumnosPorAulaAsync(idAula);

            return Ok(alumnos);
        }


        [HttpPost("ListarPorDocente")]
        public async Task<IActionResult> ListarPorDocente([FromBody] Docente docente)
        {
            if (docente == null)
                return BadRequest("Docente inválido.");

            var alumnos = await _alumnoQuery.ListarAlumnoxDocente(docente);

            return Ok(alumnos);
        }


        [HttpDelete("Eliminar/{idAlumno}")]
        public async Task<IActionResult> Eliminar(int idAlumno)
        {
            if (idAlumno <= 0)
                return BadRequest("IdAlumno inválido.");

            await _alumnoQuery.EliminarAlumno(idAlumno);

            return Ok($"Alumno con id {idAlumno} eliminado correctamente.");
        }


        [HttpPut("update")]
        public async Task<IActionResult> UpdateAlumno([FromBody] Alumno alumno)
        {
            var result = await _alumnoQuery.UpdateAlumnoAsync(alumno);

            if (!result)
                return BadRequest("No se pudo actualizar el alumno.");

            return Ok("Alumno actualizado correctamente.");
        }

        [HttpPost("asignar")]
        public async Task<IActionResult> AsignarAlumnoAula(int idAlumno, int idAula)
        {
            var result = await _alumnoQuery.AsignarAlumnoAulaAsync(idAlumno, idAula);

            return Ok(result);
        }
    }
}
