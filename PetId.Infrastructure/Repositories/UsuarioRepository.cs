using System.Data;
using System.Data.SqlClient;
using PetId.Core.Dtos;
using PetId.Core.Dtos.Usuario;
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

        // ============================================================
        // LOGIN (ya lo tenías)
        // ============================================================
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

                IdRol = reader.GetInt32(reader.GetOrdinal("IdRol")),
               

                IdDueno = reader.IsDBNull(reader.GetOrdinal("IdDueno"))
        ? (long?)null
        : reader.GetInt64(reader.GetOrdinal("IdDueno")),

                IdVeterinario = reader.IsDBNull(reader.GetOrdinal("IdVeterinario"))
        ? (int?)null
        : reader.GetInt32(reader.GetOrdinal("IdVeterinario"))
            };


            return result;
        }

        // ============================================================
        // REGISTRO (nuevo método)
        // ============================================================
        public async Task<RegistrarUsuarioResponseDto> RegistrarUsuarioAsync(RegistrarUsuarioRequestDto request)
        {
            using var connection = (SqlConnection)_connectionFactory.CreateConnection();
            using var command = new SqlCommand("dbo.usp_Usuario_Registrar", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@UsuarioLogin", request.UsuarioLogin);
            command.Parameters.AddWithValue("@Email", request.Email);
            command.Parameters.AddWithValue("@Password", request.Password);
            command.Parameters.AddWithValue("@IdRol", request.IdRol);
            command.Parameters.AddWithValue(
                "@IdDueno",
                request.IdDueno.HasValue && request.IdDueno.Value > 0
                    ? request.IdDueno.Value
                    : (object)DBNull.Value);
            command.Parameters.AddWithValue(
                "@IdVeterinario",
                request.IdVeterinario.HasValue && request.IdVeterinario.Value > 0
                    ? request.IdVeterinario.Value
                    : (object)DBNull.Value);

            await connection.OpenAsync();

            RegistrarUsuarioResponseDto response = new();

            using (var reader = await command.ExecuteReaderAsync())
            {
                if (await reader.ReadAsync())
                {
                    response.Codigo = reader.GetInt32(reader.GetOrdinal("Codigo"));
                    response.Mensaje = reader.GetString(reader.GetOrdinal("Mensaje"));

                    // 🔒 Intentar leer IdUsuario solo si existe
                    try
                    {
                        int col = reader.GetOrdinal("IdUsuario");
                        response.IdUsuario = reader.IsDBNull(col)
                            ? (long?)null
                            : reader.GetInt64(col);
                    }
                    catch (IndexOutOfRangeException)
                    {
                        // Si el SP no devuelve IdUsuario, lo dejamos en null
                        response.IdUsuario = null;
                    }
                }
            }

            return response;
        }

        public async Task<OperacionSimpleResponseDto> AsignarDuenoAsync(long idUsuario, long idDueno, string usuario)
        {
            using var connection = (SqlConnection)_connectionFactory.CreateConnection();
            using var command = new SqlCommand("dbo.usp_Usuario_AsignarDueno", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@IdUsuario", idUsuario);
            command.Parameters.AddWithValue("@IdDueno", idDueno);
            command.Parameters.AddWithValue("@Usuario", usuario);

            await connection.OpenAsync();

            var response = new OperacionSimpleResponseDto();

            using (var reader = await command.ExecuteReaderAsync())
            {
                if (await reader.ReadAsync())
                {
                    response.Codigo = reader.GetInt32(reader.GetOrdinal("Codigo"));
                    response.Mensaje = reader.GetString(reader.GetOrdinal("Mensaje"));
                }
            }

            return response;
        }

    }
}
