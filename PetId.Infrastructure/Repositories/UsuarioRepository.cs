using System.Data;
using System.Data.SqlClient;
using PetId.Core.Dtos;
using PetId.Core.Interfaces;
using PetId.Infrastructure.Data;

namespace PetId.Infrastructure.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public UsuarioRepository(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<LoginResultDto?> LoginAsync(string usuarioLogin, string password)
        {
            using var connection = (SqlConnection)_connectionFactory.CreateConnection();
            using var command = new SqlCommand("dbo.usp_Usuario_Login", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@UsuarioLogin", usuarioLogin);
            command.Parameters.AddWithValue("@Password", password);

            await connection.OpenAsync();

            using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            var result = new LoginResultDto
            {
                IdUsuario = reader.GetInt64(reader.GetOrdinal("IdUsuario")),
                UsuarioLogin = reader.GetString(reader.GetOrdinal("UsuarioLogin")),
                Email = reader.IsDBNull(reader.GetOrdinal("Email"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Email")),
                Rol = reader.GetString(reader.GetOrdinal("Rol")),
                IdDueno = reader.IsDBNull(reader.GetOrdinal("IdDueno"))
                    ? (long?)null
                    : reader.GetInt64(reader.GetOrdinal("IdDueno")),
                IdVeterinario = reader.IsDBNull(reader.GetOrdinal("IdVeterinario"))
                    ? (int?)null
                    : reader.GetInt32(reader.GetOrdinal("IdVeterinario"))
            };

            return result;
        }
    }
}
