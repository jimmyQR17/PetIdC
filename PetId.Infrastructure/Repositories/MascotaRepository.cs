using System.Data;
using System.Data.SqlClient;
using PetId.Core.Dtos;
using PetId.Core.Interfaces;
using PetId.Infrastructure.Data;

namespace PetId.Infrastructure.Repositories
{
    public class MascotaRepository : IMascotaRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public MascotaRepository(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<MascotaDto>> ListarPorDuenoAsync(long idDueno)
        {
            var lista = new List<MascotaDto>();

            using var connection = (SqlConnection)_connectionFactory.CreateConnection();
            using var command = new SqlCommand("dbo.usp_Mascota_ListarPorDueno", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@IdDueno", idDueno);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var dto = new MascotaDto
                {
                    IdMascota = reader.GetInt64(reader.GetOrdinal("IdMascota")),
                    IdEstado = reader.GetByte(reader.GetOrdinal("IdEstado")),
                    IdDueno = reader.GetInt64(reader.GetOrdinal("IdDueno")),
                    IdEspecie = reader.IsDBNull(reader.GetOrdinal("IdEspecie"))
                        ? (byte?)null
                        : reader.GetByte(reader.GetOrdinal("IdEspecie")),
                    IdRaza = reader.IsDBNull(reader.GetOrdinal("IdRaza"))
                        ? (int?)null
                        : Convert.ToInt32(reader.GetValue(reader.GetOrdinal("IdRaza"))),
                    CodigoInterno = reader.IsDBNull(reader.GetOrdinal("CodigoInterno"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("CodigoInterno")),
                    CodigoMicrochip = reader.IsDBNull(reader.GetOrdinal("CodigoMicrochip"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("CodigoMicrochip")),
                    Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                    Sexo = reader.IsDBNull(reader.GetOrdinal("Sexo"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("Sexo")),
                    FechaNacimiento = reader.IsDBNull(reader.GetOrdinal("FechaNacimiento"))
                        ? (DateTime?)null
                        : reader.GetDateTime(reader.GetOrdinal("FechaNacimiento")),
                    EdadAproxMeses = reader.IsDBNull(reader.GetOrdinal("EdadAproxMeses"))
                        ? (int?)null
                        : reader.GetInt32(reader.GetOrdinal("EdadAproxMeses")),
                    IdColor = reader.IsDBNull(reader.GetOrdinal("IdColor"))
                        ? (int?)null
                        : Convert.ToInt32(reader.GetValue(reader.GetOrdinal("IdColor"))),
                    IdTalla = reader.IsDBNull(reader.GetOrdinal("IdTalla"))
                        ? (int?)null
                        : Convert.ToInt32(reader.GetValue(reader.GetOrdinal("IdTalla"))),
                    PesoKg = reader.IsDBNull(reader.GetOrdinal("PesoKg"))
                        ? (decimal?)null
                        : reader.GetDecimal(reader.GetOrdinal("PesoKg")),
                    FotoUrl = reader.IsDBNull(reader.GetOrdinal("FotoUrl"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("FotoUrl")),
                    Castrado = reader.GetBoolean(reader.GetOrdinal("Castrado")),
                    Alergias = reader.IsDBNull(reader.GetOrdinal("Alergias"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("Alergias")),
                    CondicionesCronicas = reader.IsDBNull(reader.GetOrdinal("CondicionesCronicas"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("CondicionesCronicas")),
                    FechaDefuncion = reader.IsDBNull(reader.GetOrdinal("FechaDefuncion"))
                        ? (DateTime?)null
                        : reader.GetDateTime(reader.GetOrdinal("FechaDefuncion")),
                    CausaDefuncion = reader.IsDBNull(reader.GetOrdinal("CausaDefuncion"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("CausaDefuncion")),
                    Notas = reader.IsDBNull(reader.GetOrdinal("Notas"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("Notas"))
                };

                lista.Add(dto);
            }

            return lista;
        }


        public async Task<MascotaDto?> ObtenerPorIdAsync(long idMascota)
        {
            using var connection = (SqlConnection)_connectionFactory.CreateConnection();
            using var command = new SqlCommand("dbo.usp_Mascota_ObtenerPorId", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@IdMascota", idMascota);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            var dto = new MascotaDto
            {
                IdMascota = reader.GetInt64(reader.GetOrdinal("IdMascota")),
                IdEstado = reader.GetByte(reader.GetOrdinal("IdEstado")),           // TINYINT
                IdDueno = reader.GetInt64(reader.GetOrdinal("IdDueno")),
                IdEspecie = reader.IsDBNull(reader.GetOrdinal("IdEspecie"))
                    ? (byte?)null
                    : reader.GetByte(reader.GetOrdinal("IdEspecie")),              // TINYINT
                IdRaza = reader.IsDBNull(reader.GetOrdinal("IdRaza"))
                    ? (int?)null
                    : Convert.ToInt32(reader.GetValue(reader.GetOrdinal("IdRaza"))), // SMALLINT o INT → int
                CodigoInterno = reader.IsDBNull(reader.GetOrdinal("CodigoInterno"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("CodigoInterno")),
                CodigoMicrochip = reader.IsDBNull(reader.GetOrdinal("CodigoMicrochip"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("CodigoMicrochip")),
                Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                Sexo = reader.IsDBNull(reader.GetOrdinal("Sexo"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Sexo")),
                FechaNacimiento = reader.IsDBNull(reader.GetOrdinal("FechaNacimiento"))
                    ? (DateTime?)null
                    : reader.GetDateTime(reader.GetOrdinal("FechaNacimiento")),
                EdadAproxMeses = reader.IsDBNull(reader.GetOrdinal("EdadAproxMeses"))
                    ? (int?)null
                    : reader.GetInt32(reader.GetOrdinal("EdadAproxMeses")),        // INT
                IdColor = reader.IsDBNull(reader.GetOrdinal("IdColor"))
                    ? (int?)null
                    : Convert.ToInt32(reader.GetValue(reader.GetOrdinal("IdColor"))), // SMALLINT → int
                IdTalla = reader.IsDBNull(reader.GetOrdinal("IdTalla"))
                    ? (int?)null
                    : Convert.ToInt32(reader.GetValue(reader.GetOrdinal("IdTalla"))), // SMALLINT → int
                PesoKg = reader.IsDBNull(reader.GetOrdinal("PesoKg"))
                    ? (decimal?)null
                    : reader.GetDecimal(reader.GetOrdinal("PesoKg")),
                FotoUrl = reader.IsDBNull(reader.GetOrdinal("FotoUrl"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("FotoUrl")),
                Castrado = reader.GetBoolean(reader.GetOrdinal("Castrado")),
                Alergias = reader.IsDBNull(reader.GetOrdinal("Alergias"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Alergias")),
                CondicionesCronicas = reader.IsDBNull(reader.GetOrdinal("CondicionesCronicas"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("CondicionesCronicas")),
                FechaDefuncion = reader.IsDBNull(reader.GetOrdinal("FechaDefuncion"))
                    ? (DateTime?)null
                    : reader.GetDateTime(reader.GetOrdinal("FechaDefuncion")),
                CausaDefuncion = reader.IsDBNull(reader.GetOrdinal("CausaDefuncion"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("CausaDefuncion")),
                Notas = reader.IsDBNull(reader.GetOrdinal("Notas"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Notas"))
            };

            return dto;
        }


        public async Task<long> GuardarAsync(MascotaGuardarRequestDto request, string usuario)
        {
            using var connection = (SqlConnection)_connectionFactory.CreateConnection();
            using var command = new SqlCommand("dbo.usp_Mascota_Guardar", connection);
            command.CommandType = CommandType.StoredProcedure;

            var idParam = new SqlParameter("@IdMascota", SqlDbType.BigInt)
            {
                Direction = ParameterDirection.InputOutput,
                Value = (object?)request.IdMascota ?? 0
            };
            command.Parameters.Add(idParam);

            command.Parameters.AddWithValue("@IdDueno", request.IdDueno);
            command.Parameters.AddWithValue("@IdEspecie", (object?)request.IdEspecie ?? DBNull.Value);
            command.Parameters.AddWithValue("@IdRaza", (object?)request.IdRaza ?? DBNull.Value);
            command.Parameters.AddWithValue("@CodigoInterno", (object?)request.CodigoInterno ?? DBNull.Value);
            command.Parameters.AddWithValue("@CodigoMicrochip", (object?)request.CodigoMicrochip ?? DBNull.Value);
            command.Parameters.AddWithValue("@Nombre", request.Nombre);
            command.Parameters.AddWithValue("@Sexo", (object?)request.Sexo ?? DBNull.Value);
            command.Parameters.AddWithValue("@FechaNacimiento", (object?)request.FechaNacimiento ?? DBNull.Value);
            command.Parameters.AddWithValue("@EdadAproxMeses", (object?)request.EdadAproxMeses ?? DBNull.Value);
            command.Parameters.AddWithValue("@IdColor", (object?)request.IdColor ?? DBNull.Value);
            command.Parameters.AddWithValue("@IdTalla", (object?)request.IdTalla ?? DBNull.Value);
            command.Parameters.AddWithValue("@PesoKg", (object?)request.PesoKg ?? DBNull.Value);
            command.Parameters.AddWithValue("@FotoUrl", (object?)request.FotoUrl ?? DBNull.Value);
            command.Parameters.AddWithValue("@Castrado", request.Castrado);
            command.Parameters.AddWithValue("@Alergias", (object?)request.Alergias ?? DBNull.Value);
            command.Parameters.AddWithValue("@CondicionesCronicas", (object?)request.CondicionesCronicas ?? DBNull.Value);
            command.Parameters.AddWithValue("@FechaDefuncion", (object?)request.FechaDefuncion ?? DBNull.Value);
            command.Parameters.AddWithValue("@CausaDefuncion", (object?)request.CausaDefuncion ?? DBNull.Value);
            command.Parameters.AddWithValue("@Notas", (object?)request.Notas ?? DBNull.Value);
            command.Parameters.AddWithValue("@Usuario", usuario);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();

            return (long)idParam.Value;
        }

        public async Task CambiarEstadoAsync(long idMascota, string codigoEstado, string usuario)
        {
            using var connection = (SqlConnection)_connectionFactory.CreateConnection();
            using var command = new SqlCommand("dbo.usp_Mascota_CambiarEstado", connection);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@IdMascota", idMascota);
            command.Parameters.AddWithValue("@CodigoEstado", codigoEstado);
            command.Parameters.AddWithValue("@Usuario", usuario);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }
    }
}
