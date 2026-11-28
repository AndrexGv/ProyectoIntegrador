using MySqlConnector;

namespace NaricesFriasUI.Controles.Datos
{
    public class UsuarioDatos
    {
        public string ValidarLogin(string nombre, string contrasena)
        {
            string rolEncontrado = "";

            using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                string sql = "SELECT rol FROM USUARIO WHERE nombre = @nombre AND contrasena = @contrasena;";

                using (MySqlCommand cmd = new MySqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@contrasena", contrasena);

                    object? resultado = cmd.ExecuteScalar();

                    if (resultado != null)
                    {
                        rolEncontrado = resultado.ToString() ?? "";
                    }
                }
            }

            return rolEncontrado;
        }
    }
}