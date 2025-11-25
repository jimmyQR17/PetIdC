using System.Data.SqlClient;
using PetId.Core.Dtos;
using PetId.Core.Interfaces;
using PetId.Infrastructure.Data;
using System.Data;
using System.Data.SqlClient;

namespace PetId.Infrastructure.Repositories
{
    public class ReporteMascotaEncontradaRepository : IReporteMascotaEncontradaRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public ReporteMascotaEncontradaRepository(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        private SqlConnection CreateSqlConnection()
            => (SqlConnection)_connectionFactory.CreateConnection();

        public async Task<long> RegistrarAsync(ReporteMascotaEncontradaCreateDto dto)
        {
            using var connection = CreateSqlConnection();
            using var command = connection.CreateCommand();

            command.CommandText = StoredProcedures.Reporte_Registrar;
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(new SqlParameter("@IdMascota", SqlDbType.BigInt) { Value = dto.IdMascota });
            command.Parameters.Add(new SqlParameter("@TelefonoReportante", SqlDbType.VarChar, 20)
            {
                Value = (object?)dto.TelefonoReportante ?? DBNull.Value
            });
            command.Parameters.Add(new SqlParameter("@NotaReportante", SqlDbType.NVarChar, 300)
            {
                Value = (object?)dto.NotaReportante ?? DBNull.Value
            });
            command.Parameters.Add(new SqlParameter("@Origen", SqlDbType.VarChar, 30)
            {
                Value = dto.Origen
            });
            command.Parameters.Add(new SqlParameter("@Usuario", SqlDbType.VarChar, 50)
            {
                Value = (object?)dto.Usuario ?? DBNull.Value
            });

            var outParam = new SqlParameter("@IdReporte", SqlDbType.BigInt)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(outParam);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();

            return (long)(outParam.Value ?? 0L);
        }

        public async Task<IEnumerable<ReporteMascotaEncontradaDto>> ListarPorMascotaAsync(long idMascota)
        {
            var lista = new List<ReporteMascotaEncontradaDto>();

            using var connection = CreateSqlConnection();
            using var command = connection.CreateCommand();

            command.CommandText = StoredProcedures.Reporte_ListarPorMascota;
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(new SqlParameter("@IdMascota", SqlDbType.BigInt) { Value = idMascota });

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(MapReporte(reader));
            }

            return lista;
        }

        public async Task<ReporteMascotaEncontradaDto?> ObtenerPorIdAsync(long idReporte)
        {
            using var connection = CreateSqlConnection();
            using var command = connection.CreateCommand();

            command.CommandText = StoredProcedures.Reporte_ObtenerPorId;
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(new SqlParameter("@IdReporte", SqlDbType.BigInt) { Value = idReporte });

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
                return MapReporte(reader);

            return null;
        }

        private static ReporteMascotaEncontradaDto MapReporte(IDataRecord r)
        {
            var dto = new ReporteMascotaEncontradaDto
            {
                IdReporte = Convert.ToInt64(r["IdReporte"]),
                IdMascota = Convert.ToInt64(r["IdMascota"]),
                ReportadoUtc = (DateTime)r["ReportadoUtc"],
                Origen = r["Origen"].ToString() ?? string.Empty,
                FC = (DateTime)r["FC"],
                FM = r["FM"] == DBNull.Value ? null : (DateTime?)r["FM"],
                TelefonoReportante = r["TelefonoReportante"] == DBNull.Value
                                        ? null
                                        : r["TelefonoReportante"].ToString(),
                NotaReportante = r["NotaReportante"] == DBNull.Value
                                        ? null
                                        : r["NotaReportante"].ToString()
            };

            return dto;
        }
    }
}
