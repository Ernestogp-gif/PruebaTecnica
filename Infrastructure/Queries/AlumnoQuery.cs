using Core.Entities;
using Dapper;
using Infrastructure.Queries.interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Queries
{
    public class AlumnoQuery : IAlumnoQuery
    {
        private readonly string _connectionString;

        public AlumnoQuery(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("PruebaTecnicaDB")
                               ?? throw new Exception("ConnectionString 'PruebaTecnicaDB' no encontrada");
        }

        public async Task<List<Alumno>> ListarAlumnosPorAulaAsync(int idAula)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = @"
            SELECT 
                IdAlumno,
                Nombre,
                Apellido,
                IdAula
            FROM Alumno
            WHERE IdAula = @IdAula
        ";

                var alumnos = await connection.QueryAsync<Alumno>(sql, new { IdAula = idAula });

                return alumnos.ToList();
            }
        }


        public async Task<List<Alumno>> ListarAlumnoxDocente(Docente docente)
        {
            if (docente == null)
                throw new ArgumentNullException(nameof(docente));

            var sql = @"
                SELECT 
                    A.IdAlumno,
                    A.Nombre,
                    A.Apellido,
                    A.IdAula
                FROM Alumno A
                INNER JOIN Aula AU ON A.IdAula = AU.IdAula
                INNER JOIN Docente D ON D.IdAula = AU.IdAula
                WHERE D.IdDocente = @IdDocente;
            ";

            using var connection = new SqlConnection(_connectionString);

            var alumnos = await connection.QueryAsync<Alumno>(sql, new
            {
                IdDocente = docente.IdDocente
            });

            return alumnos.ToList();
        }

        public async Task EliminarAlumno(int idAlumno)
        {
            var sql = @"DELETE FROM Alumno WHERE IdAlumno = @IdAlumno;";

            using var connection = new SqlConnection(_connectionString);

            await connection.ExecuteAsync(sql, new
            {
                IdAlumno = idAlumno
            });
        }

        public async Task<bool> UpdateAlumnoAsync(Alumno alumno)
        {
            var sql = @"UPDATE Alumno
                SET Nombre = @Nombre,
                    Apellido = @Apellido,
                    IdAula = @IdAula
                WHERE IdAlumno = @IdAlumno;";

            using (var connection = new SqlConnection(_connectionString))
            {
                var result = await connection.ExecuteAsync(sql, new
                {
                    alumno.IdAlumno,
                    alumno.Nombre,
                    alumno.Apellido,
                    alumno.IdAula
                });

                return result > 0;
            }
        }

        public async Task<string> AsignarAlumnoAulaAsync(int idAlumno, int idAula)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                // 1. Verificar cantidad de alumnos en el aula
                var sqlCount = @"SELECT COUNT(*) FROM Alumno WHERE IdAula = @IdAula";

                int total = await connection.ExecuteScalarAsync<int>(sqlCount, new { IdAula = idAula });

                if (total >= 5)
                {
                    return "El aula ya tiene el máximo permitido de 5 alumnos.";
                }

                // 2. Asignar alumno al aula
                var sqlUpdate = @"UPDATE Alumno
                          SET IdAula = @IdAula
                          WHERE IdAlumno = @IdAlumno";

                var result = await connection.ExecuteAsync(sqlUpdate, new
                {
                    IdAlumno = idAlumno,
                    IdAula = idAula
                });

                if (result > 0)
                    return "Alumno asignado correctamente.";

                return "No se pudo asignar el alumno.";
            }
        }
    }
}
