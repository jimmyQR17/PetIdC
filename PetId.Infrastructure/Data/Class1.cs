namespace PetId.Infrastructure.Data
{
    public static class StoredProcedures
    {
        public const string Token_Generar = "usp_TokenPublicoMascota_Generar";
        public const string Token_ObtenerPorToken = "usp_TokenPublicoMascota_ObtenerPorToken";
        public const string Token_RegistrarScan = "usp_TokenPublicoMascota_RegistrarScan";
        public const string Token_Revocar = "usp_TokenPublicoMascota_Revocar";

        public const string Reporte_Registrar = "usp_ReporteMascotaEncontrada_Registrar";
        public const string Reporte_ListarPorMascota = "usp_ReporteMascotaEncontrada_ListarPorMascota";
        public const string Reporte_ObtenerPorId = "usp_ReporteMascotaEncontrada_ObtenerPorId";
    }
}
