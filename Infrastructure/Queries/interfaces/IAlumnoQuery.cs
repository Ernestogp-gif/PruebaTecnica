using Core.Entities;

namespace Infrastructure.Queries.interfaces
{
    public interface IAlumnoQuery
    {
        Task<List<Alumno>> ListarAlumnosPorAulaAsync(int idAula);

        Task<List<Alumno>> ListarAlumnoxDocente(Docente docente);
        Task EliminarAlumno(int idAlumno);
        Task<bool> UpdateAlumnoAsync(Alumno alumno);
        Task<string> AsignarAlumnoAulaAsync(int idAlumno, int idAula);
    }
}