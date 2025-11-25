using System.Data.SqlClient;
using PetId.Core.Dtos;
using PetId.Core.Interfaces;
using PetId.Infrastructure.Data;
using System.Data;
using System.Data.SqlClient;

namespace PetId.Infrastructure.Repositories
{
    public class TokenRepository : ITokenRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public TokenRepository(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        private SqlConnection CreateSqlConnection()
            => (SqlConnection)_connectionFactory.CreateConnection();

        public async Task<TokenPublicoDto?> GenerarAsync(TokenGenerateDto dto)
        {
            using var connection = CreateSqlConnection();
            using var command = connection.CreateCommand();

            command.CommandText = StoredProcedures.Token_Generar;
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(new SqlParameter("@IdMascota", SqlDbType.BigInt) { Value = dto.IdMascota });

            var tokenParam = new SqlParameter("@Token", SqlDbType.VarChar, 64)
            {
                Direction = ParameterDirection.InputOutput,
                Value = DBNull.Value
            };
            command.Parameters.Add(tokenParam);

            command.Parameters.Add(new SqlParameter("@UidTag", SqlDbType.VarChar, 32)
            {
                Value = (object?)dto.UidTag ?? DBNull.Value
            });

            command.Parameters.Add(new SqlParameter("@TipoDispositivo", SqlDbType.VarChar, 30)
            {
                Value = (object?)dto.TipoDispositivo ?? DBNull.Value
            });

            command.Parameters.Add(new SqlParameter("@IdVeterinariaEmision", SqlDbType.Int)
            {
                Value = (object?)dto.IdVeterinariaEmision ?? DBNull.Value
            });

            command.Parameters.Add(new SqlParameter("@Usuario", SqlDbType.VarChar, 50)
            {
                Value = (object?)dto.Usuario ?? DBNull.Value
            });

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();

            var token = tokenParam.Value as string;
            if (string.IsNullOrWhiteSpace(token))
                return null;

            // volvemos a la SP que devuelve toda la info
            return await ObtenerPorTokenAsync(token);
        }

        public async Task<TokenPublicoDto?> ObtenerPorTokenAsync(string token)
        {
            using var connection = CreateSqlConnection();
            using var command = connection.CreateCommand();

            command.CommandText = StoredProcedures.Token_ObtenerPorToken;
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(new SqlParameter("@Token", SqlDbType.VarChar, 64) { Value = token });

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
                return MapTokenPublico(reader);

            return null;
        }

        public async Task<TokenPublicoDto?> RegistrarScanAsync(string token)
        {
            using var connection = CreateSqlConnection();
            using var command = connection.CreateCommand();

            command.CommandText = StoredProcedures.Token_RegistrarScan;
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(new SqlParameter("@Token", SqlDbType.VarChar, 64) { Value = token });

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
                return MapTokenPublico(reader);

            return null;
        }

        public async Task<bool> RevocarAsync(long idTokenPublico, string usuario)
        {
            using var connection = CreateSqlConnection();
            using var command = connection.CreateCommand();

            command.CommandText = StoredProcedures.Token_Revocar;
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(new SqlParameter("@IdTokenPublico", SqlDbType.BigInt) { Value = idTokenPublico });
            command.Parameters.Add(new SqlParameter("@Usuario", SqlDbType.VarChar, 50)
            {
                Value = (object?)usuario ?? DBNull.Value
            });

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();

            // Si la SP falla lanza excepción; si no, asumimos OK
            return true;
        }

        private static TokenPublicoDto MapTokenPublico(IDataRecord r)
        {
            var dto = new TokenPublicoDto
            {
                IdTokenPublico = r.GetInt64(r.GetOrdinal("IdTokenPublico")),
                IdMascota = r.GetInt64(r.GetOrdinal("IdMascota")),
                Token = r.GetString(r.GetOrdinal("Token")),
                Activo = Convert.ToBoolean(r["Activo"]),
                EmitidoUtc = (DateTime)r["EmitidoUtc"],
                TotalScans = Convert.ToInt32(r["TotalScans"]),
                NombreMascota = r.GetString(r.GetOrdinal("NombreMascota")),
                Sexo = r.GetString(r.GetOrdinal("Sexo")),
                IdEspecie = Convert.ToByte(r["IdEspecie"]),
                IdDueno = Convert.ToInt64(r["IdDueno"]),
                NombresDueno = r.GetString(r.GetOrdinal("NombresDueno")),
                ApellidosDueno = r.GetString(r.GetOrdinal("ApellidosDueno"))
            };

            int ord;

            ord = r.GetOrdinal("RevocadoUtc");
            dto.RevocadoUtc = r.IsDBNull(ord) ? null : r.GetDateTime(ord);

            ord = r.GetOrdinal("UidTag");
            dto.UidTag = r.IsDBNull(ord) ? null : r.GetString(ord);

            ord = r.GetOrdinal("TipoDispositivo");
            dto.TipoDispositivo = r.IsDBNull(ord) ? null : r.GetString(ord);

            ord = r.GetOrdinal("IdVeterinariaEmision");
            dto.IdVeterinariaEmision = r.IsDBNull(ord) ? null : (int?)r.GetInt32(ord);

            ord = r.GetOrdinal("FechaUltimoScan");
            dto.FechaUltimoScan = r.IsDBNull(ord) ? null : r.GetDateTime(ord);

            ord = r.GetOrdinal("FotoUrl");
            dto.FotoUrl = r.IsDBNull(ord) ? null : r.GetString(ord);

            ord = r.GetOrdinal("IdRaza");
            dto.IdRaza = r.IsDBNull(ord) ? null : (int?)r.GetInt32(ord);

            return dto;
        }
    }
}
