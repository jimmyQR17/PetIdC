using System.Data;
using System.Data.SqlClient;
using PetId.Core.Dtos;
using PetId.Core.Interfaces;
using PetId.Infrastructure.Data;

namespace PetId.Infrastructure.Repositories
{
    public class DuenoRepository : IDuenoRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public DuenoRepository(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<DuenoDto>> ListarAsync()
        {
            var lista = new List<DuenoDto>();

            using var connection = (SqlConnection)_connectionFactory.CreateConnection();
            using var command = new SqlCommand("dbo.usp_Dueno_Listar", connection);
            command.CommandType = CommandType.StoredProcedure;

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var dto = new DuenoDto
                {
                    IdDueno = reader.GetInt64(reader.GetOrdinal("IdDueno")),
                    IdEstado = reader.GetByte(reader.GetOrdinal("IdEstado")),
                    CodigoEstado = reader.GetString(reader.GetOrdinal("CodigoEstado")),
                    Nombres = reader.GetString(reader.GetOrdinal("Nombres")),
                    Apellidos = reader.GetString(reader.GetOrdinal("Apellidos")),
                    TipoDocumento = reader.IsDBNull(reader.GetOrdinal("TipoDocumento")) ? null : reader.GetString(reader.GetOrdinal("TipoDocumento")),
                    Documento = reader.IsDBNull(reader.GetOrdinal("Documento")) ? null : reader.GetString(reader.GetOrdinal("Documento")),
                    Genero = reader.IsDBNull(reader.GetOrdinal("Genero")) ? null : reader.GetString(reader.GetOrdinal("Genero")),
                    FechaNacimiento = reader.IsDBNull(reader.GetOrdinal("FechaNacimiento")) ? null : reader.GetDateTime(reader.GetOrdinal("FechaNacimiento")),
                    Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                    AceptaComunicaciones = reader.GetBoolean(reader.GetOrdinal("AceptaComunicaciones")),
                    AceptaTerminos = reader.GetBoolean(reader.GetOrdinal("AceptaTerminos")),
                    FechaAceptaTerminos = reader.IsDBNull(reader.GetOrdinal("FechaAceptaTerminos")) ? null : reader.GetDateTime(reader.GetOrdinal("FechaAceptaTerminos"))
                };

                lista.Add(dto);
            }

            return lista;
        }

        public async Task<DuenoDto?> ObtenerPorIdAsync(long idDueno)
        {
            using var connection = (SqlConnection)_connectionFactory.CreateConnection();
            using var command = new SqlCommand("dbo.usp_Dueno_ObtenerPorId", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@IdDueno", idDueno);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            var dto = new DuenoDto
            {
                IdDueno = reader.GetInt64(reader.GetOrdinal("IdDueno")),
                IdEstado = reader.GetByte(reader.GetOrdinal("IdEstado")),
                CodigoEstado = reader.GetString(reader.GetOrdinal("CodigoEstado")),
                Nombres = reader.GetString(reader.GetOrdinal("Nombres")),
                Apellidos = reader.GetString(reader.GetOrdinal("Apellidos")),
                TipoDocumento = reader.IsDBNull(reader.GetOrdinal("TipoDocumento")) ? null : reader.GetString(reader.GetOrdinal("TipoDocumento")),
                Documento = reader.IsDBNull(reader.GetOrdinal("Documento")) ? null : reader.GetString(reader.GetOrdinal("Documento")),
                Genero = reader.IsDBNull(reader.GetOrdinal("Genero")) ? null : reader.GetString(reader.GetOrdinal("Genero")),
                FechaNacimiento = reader.IsDBNull(reader.GetOrdinal("FechaNacimiento")) ? null : reader.GetDateTime(reader.GetOrdinal("FechaNacimiento")),
                Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                AceptaComunicaciones = reader.GetBoolean(reader.GetOrdinal("AceptaComunicaciones")),
                AceptaTerminos = reader.GetBoolean(reader.GetOrdinal("AceptaTerminos")),
                FechaAceptaTerminos = reader.IsDBNull(reader.GetOrdinal("FechaAceptaTerminos")) ? null : reader.GetDateTime(reader.GetOrdinal("FechaAceptaTerminos"))
            };

            return dto;
        }

        public async Task<long> GuardarAsync(DuenoGuardarRequestDto request, string usuario)
        {
            using var connection = (SqlConnection)_connectionFactory.CreateConnection();
            using var command = new SqlCommand("dbo.usp_Dueno_Guardar", connection);
            command.CommandType = CommandType.StoredProcedure;

            var idParam = new SqlParameter("@IdDueno", SqlDbType.BigInt)
            {
                Direction = ParameterDirection.InputOutput,
                Value = (object?)request.IdDueno ?? 0
            };
            command.Parameters.Add(idParam);

            command.Parameters.AddWithValue("@Nombres", request.Nombres);
            command.Parameters.AddWithValue("@Apellidos", request.Apellidos);
            command.Parameters.AddWithValue("@TipoDocumento", (object?)request.TipoDocumento ?? DBNull.Value);
            command.Parameters.AddWithValue("@Documento", (object?)request.Documento ?? DBNull.Value);
            command.Parameters.AddWithValue("@Genero", (object?)request.Genero ?? DBNull.Value);
            command.Parameters.AddWithValue("@FechaNacimiento", (object?)request.FechaNacimiento ?? DBNull.Value);
            command.Parameters.AddWithValue("@Email", (object?)request.Email ?? DBNull.Value);
            command.Parameters.AddWithValue("@AceptaComunicaciones", request.AceptaComunicaciones);
            command.Parameters.AddWithValue("@AceptaTerminos", request.AceptaTerminos);
            command.Parameters.AddWithValue("@Usuario", usuario);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();

            return (long)idParam.Value;
        }

        public async Task CambiarEstadoAsync(long idDueno, string codigoEstado, string usuario)
        {
            using var connection = (SqlConnection)_connectionFactory.CreateConnection();
            using var command = new SqlCommand("dbo.usp_Dueno_CambiarEstado", connection);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@IdDueno", idDueno);
            command.Parameters.AddWithValue("@CodigoEstado", codigoEstado);
            command.Parameters.AddWithValue("@Usuario", usuario);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }
    }
}
