using MySqlConnector;

namespace NaricesFriasUI.Controles.Datos
{
    public static class ConexionBD
    {
        private static string servidor = "mysql-3872aacb-unifranz-5670.l.aivencloud.com";
        private static string puerto = "12545";
        private static string baseDatos = "refugio_animales";
        private static string usuario = "avnadmin";
        private static string contrasena = "AVNS_vwdoH_Klyc0y6Nvlep3";
        private static bool usarSsl = true;

        private static string CadenaConexion
        {
            get
            {
                string ssl = usarSsl ? "SslMode=Required;" : "SslMode=None;";
                return $"Server={servidor};Port={puerto};Database={baseDatos};User ID={usuario};Password={contrasena};{ssl}";
            }
        }

        public static MySqlConnection ObtenerConexion()
        {
            return new MySqlConnection(CadenaConexion);
        }
    }
}