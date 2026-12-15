using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using MySqlConnector;

namespace NaricesFriasUI.Controles.Datos
{
    public class Donante
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string Carnet { get; set; } = "";
        public string Telefono { get; set; } = "";
        public string Direccion { get; set; } = "";
    }

    public class DonacionRegistro
    {
        public int Id { get; set; }
        public string Tipo { get; set; } = "";
        public string Detalle { get; set; } = "";
        public decimal Monto { get; set; }
        public int IdDonante { get; set; }
        public string NombreDonante { get; set; } = "";
        public string Carnet { get; set; } = "";
        public string Telefono { get; set; } = "";
        public string Direccion { get; set; } = "";
        public DateTime? Fecha { get; set; }
    }

    public class DonacionesDatos
    {
        public static readonly string[] TiposDonacion =
        {
            "Comida para perro",
            "Comida para gato",
            "Frazadas",
            "Medicamentos",
            "Juguetes",
            "Productos de limpieza",
            "Dinero",
            "Otro"
        };

        private static bool _tablasListas;

        // ---------- Consultas ----------

        public List<DonacionRegistro> ObtenerDonaciones()
        {
            List<DonacionRegistro> lista = new List<DonacionRegistro>();

            try
            {
                using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
                {
                    conexion.Open();
                    AsegurarTablas(conexion);

                    string sql = @"SELECT dn.id_donacion, dn.tipo, dn.descripcion, dn.monto, dn.fecha_donacion,
                                          d.nombre_completo, d.telefono, d.id_donante, d.carnet_identidad, d.direccion
                                   FROM DONACIONES dn
                                   INNER JOIN DONANTE d ON d.id_donante = dn.id_donante
                                   ORDER BY dn.fecha_donacion DESC, dn.id_donacion DESC;";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conexion))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            decimal monto = reader.IsDBNull(3) ? 0m : Convert.ToDecimal(reader.GetValue(3));
                            string tipo = reader.IsDBNull(1) ? "" : reader.GetString(1);

                            // Donaciones antiguas (sin tipo): se muestran como Dinero u Otro
                            if (tipo == "") tipo = monto > 0 ? "Dinero" : "Otro";

                            lista.Add(new DonacionRegistro
                            {
                                Id = reader.GetInt32(0),
                                Tipo = tipo,
                                Detalle = reader.IsDBNull(2) ? "" : reader.GetString(2),
                                Monto = monto,
                                Fecha = reader.IsDBNull(4) ? (DateTime?)null : reader.GetDateTime(4),
                                NombreDonante = reader.IsDBNull(5) ? "" : reader.GetString(5),
                                Telefono = reader.IsDBNull(6) ? "" : reader.GetString(6),
                                IdDonante = reader.IsDBNull(7) ? 0 : reader.GetInt32(7),
                                Carnet = reader.IsDBNull(8) ? "" : reader.GetString(8),
                                Direccion = reader.IsDBNull(9) ? "" : reader.GetString(9)
                            });
                        }
                    }
                }

                return lista;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener donaciones: " + ex.Message, ex);
            }
        }

        // ---------- Guardar (donante + donación en una sola transacción) ----------

        public void GuardarDonacion(Donante donante, string tipo, string detalle, decimal monto, DateTime fecha, string nombreUsuario)
        {
            if (donante == null) throw new ArgumentNullException(nameof(donante));

            try
            {
                using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
                {
                    conexion.Open();
                    AsegurarTablas(conexion);

                    using (MySqlTransaction transaccion = conexion.BeginTransaction())
                    {
                        try
                        {
                            int idUsuario = ObtenerIdUsuario(conexion, transaccion, nombreUsuario);
                            int idDonante = GuardarOActualizarDonante(conexion, transaccion, donante, idUsuario);

                            string sql = @"INSERT INTO DONACIONES (id_donante, id_usuario, monto, descripcion, fecha_donacion, tipo)
                                           VALUES (@donante, @usuario, @monto, @descripcion, @fecha, @tipo);";

                            using (MySqlCommand cmd = new MySqlCommand(sql, conexion, transaccion))
                            {
                                cmd.Parameters.AddWithValue("@donante", idDonante);
                                cmd.Parameters.AddWithValue("@usuario", idUsuario);
                                cmd.Parameters.AddWithValue("@monto", monto > 0 ? (object)monto : DBNull.Value);
                                cmd.Parameters.AddWithValue("@descripcion", detalle ?? "");
                                cmd.Parameters.AddWithValue("@fecha", fecha.Date);
                                cmd.Parameters.AddWithValue("@tipo", tipo ?? "");
                                cmd.ExecuteNonQuery();
                            }

                            transaccion.Commit();
                        }
                        catch
                        {
                            transaccion.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al guardar la donación: " + ex.Message, ex);
            }
        }

        private int ObtenerIdUsuario(MySqlConnection conexion, MySqlTransaction transaccion, string nombreUsuario)
        {
            using (MySqlCommand cmd = new MySqlCommand("SELECT id_usuario FROM USUARIO WHERE nombre = @nombre LIMIT 1;", conexion, transaccion))
            {
                cmd.Parameters.AddWithValue("@nombre", nombreUsuario ?? "");
                object resultado = cmd.ExecuteScalar();

                if (resultado == null || resultado == DBNull.Value)
                    throw new Exception("No se encontró el usuario de la sesión (" + nombreUsuario + ") en la base de datos.");

                return Convert.ToInt32(resultado);
            }
        }

        // Si el carnet ya existe se actualizan sus datos; si no, se crea el donante.
        private int GuardarOActualizarDonante(MySqlConnection conexion, MySqlTransaction transaccion, Donante donante, int idUsuario)
        {
            string carnet = NormalizarCarnet(donante.Carnet);
            object direccion = string.IsNullOrWhiteSpace(donante.Direccion) ? (object)DBNull.Value : donante.Direccion.Trim();
            int idDonante = 0;

            using (MySqlCommand cmd = new MySqlCommand("SELECT id_donante FROM DONANTE WHERE carnet_identidad = @carnet LIMIT 1;", conexion, transaccion))
            {
                cmd.Parameters.AddWithValue("@carnet", carnet);
                object resultado = cmd.ExecuteScalar();
                if (resultado != null && resultado != DBNull.Value) idDonante = Convert.ToInt32(resultado);
            }

            if (idDonante > 0)
            {
                string sqlUpd = "UPDATE DONANTE SET nombre_completo = @nombre, telefono = @telefono, direccion = @direccion WHERE id_donante = @id;";
                using (MySqlCommand cmd = new MySqlCommand(sqlUpd, conexion, transaccion))
                {
                    cmd.Parameters.AddWithValue("@nombre", donante.Nombre.Trim());
                    cmd.Parameters.AddWithValue("@telefono", donante.Telefono.Trim());
                    cmd.Parameters.AddWithValue("@direccion", direccion);
                    cmd.Parameters.AddWithValue("@id", idDonante);
                    cmd.ExecuteNonQuery();
                }
                return idDonante;
            }

            string sqlIns = @"INSERT INTO DONANTE (id_usuario, nombre_completo, carnet_identidad, telefono, direccion)
                              VALUES (@usuario, @nombre, @carnet, @telefono, @direccion);";
            using (MySqlCommand cmd = new MySqlCommand(sqlIns, conexion, transaccion))
            {
                cmd.Parameters.AddWithValue("@usuario", idUsuario);
                cmd.Parameters.AddWithValue("@nombre", donante.Nombre.Trim());
                cmd.Parameters.AddWithValue("@carnet", carnet);
                cmd.Parameters.AddWithValue("@telefono", donante.Telefono.Trim());
                cmd.Parameters.AddWithValue("@direccion", direccion);
                cmd.ExecuteNonQuery();
                return Convert.ToInt32(cmd.LastInsertedId);
            }
        }

        /// <summary>Deja el carnet como en la base: números + espacio + 2 letras en mayúscula (ej.: 7894561 CB).</summary>
        public static string NormalizarCarnet(string carnet)
        {
            string texto = (carnet ?? "").Trim();
            Match m = Regex.Match(texto, @"^([0-9]+) ?([A-Za-z]{2})?$");
            if (!m.Success) return texto;
            return m.Groups[2].Success ? m.Groups[1].Value + " " + m.Groups[2].Value.ToUpperInvariant() : m.Groups[1].Value;
        }

        // ---------- Editar y eliminar ----------

        // Actualiza los datos del donante y de la donación en una sola transacción.
        public void ActualizarDonacion(int idDonacion, Donante donante, string tipo, string detalle, decimal monto, DateTime fecha)
        {
            if (donante == null) throw new ArgumentNullException(nameof(donante));

            try
            {
                using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
                {
                    conexion.Open();
                    AsegurarTablas(conexion);

                    using (MySqlTransaction transaccion = conexion.BeginTransaction())
                    {
                        try
                        {
                            string carnet = NormalizarCarnet(donante.Carnet);

                            // El carnet no puede repetirse en otro donante
                            using (MySqlCommand cmd = new MySqlCommand("SELECT COUNT(*) FROM DONANTE WHERE carnet_identidad = @carnet AND id_donante <> @id;", conexion, transaccion))
                            {
                                cmd.Parameters.AddWithValue("@carnet", carnet);
                                cmd.Parameters.AddWithValue("@id", donante.Id);
                                if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                                    throw new Exception("Ya existe otro donante con ese carnet de identidad.");
                            }

                            string sqlDonante = @"UPDATE DONANTE
                                                  SET nombre_completo = @nombre, carnet_identidad = @carnet, telefono = @telefono, direccion = @direccion
                                                  WHERE id_donante = @id;";
                            using (MySqlCommand cmd = new MySqlCommand(sqlDonante, conexion, transaccion))
                            {
                                cmd.Parameters.AddWithValue("@nombre", donante.Nombre.Trim());
                                cmd.Parameters.AddWithValue("@carnet", carnet);
                                cmd.Parameters.AddWithValue("@telefono", donante.Telefono.Trim());
                                cmd.Parameters.AddWithValue("@direccion", string.IsNullOrWhiteSpace(donante.Direccion) ? (object)DBNull.Value : donante.Direccion.Trim());
                                cmd.Parameters.AddWithValue("@id", donante.Id);
                                cmd.ExecuteNonQuery();
                            }

                            string sqlDonacion = @"UPDATE DONACIONES
                                                   SET monto = @monto, descripcion = @descripcion, fecha_donacion = @fecha, tipo = @tipo
                                                   WHERE id_donacion = @id;";
                            using (MySqlCommand cmd = new MySqlCommand(sqlDonacion, conexion, transaccion))
                            {
                                cmd.Parameters.AddWithValue("@monto", monto > 0 ? (object)monto : DBNull.Value);
                                cmd.Parameters.AddWithValue("@descripcion", detalle ?? "");
                                cmd.Parameters.AddWithValue("@fecha", fecha.Date);
                                cmd.Parameters.AddWithValue("@tipo", tipo ?? "");
                                cmd.Parameters.AddWithValue("@id", idDonacion);
                                cmd.ExecuteNonQuery();
                            }

                            transaccion.Commit();
                        }
                        catch
                        {
                            transaccion.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar la donación: " + ex.Message, ex);
            }
        }

        // Elimina solo la donación; el donante se conserva por si tiene otras donaciones.
        public void EliminarDonacion(int idDonacion)
        {
            try
            {
                using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
                {
                    conexion.Open();
                    AsegurarTablas(conexion);

                    using (MySqlCommand cmd = new MySqlCommand("DELETE FROM DONACIONES WHERE id_donacion = @id;", conexion))
                    {
                        cmd.Parameters.AddWithValue("@id", idDonacion);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar la donación: " + ex.Message, ex);
            }
        }

        // ---------- Tablas ----------

        // Crea las tablas si faltan y agrega la columna "tipo" a DONACIONES si todavía no existe.
        private static void AsegurarTablas(MySqlConnection conexion)
        {
            if (_tablasListas) return;

            Ejecutar(conexion, @"CREATE TABLE IF NOT EXISTS DONANTE (
                                    id_donante       INT AUTO_INCREMENT PRIMARY KEY,
                                    id_usuario       INT,
                                    nombre_completo  VARCHAR(150),
                                    carnet_identidad VARCHAR(20),
                                    telefono         VARCHAR(20),
                                    direccion        VARCHAR(150),
                                    FOREIGN KEY (id_usuario) REFERENCES USUARIO(id_usuario)
                                 );");

            Ejecutar(conexion, @"CREATE TABLE IF NOT EXISTS DONACIONES (
                                    id_donacion    INT AUTO_INCREMENT,
                                    id_donante     INT,
                                    id_usuario     INT,
                                    monto          DOUBLE,
                                    descripcion    VARCHAR(255),
                                    fecha_donacion DATE,
                                    tipo           VARCHAR(50),
                                    PRIMARY KEY (id_donacion, id_donante, id_usuario),
                                    FOREIGN KEY (id_donante) REFERENCES DONANTE(id_donante),
                                    FOREIGN KEY (id_usuario) REFERENCES USUARIO(id_usuario)
                                 );");

            string sqlColumna = @"SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
                                  WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'DONACIONES' AND COLUMN_NAME = 'tipo';";
            using (MySqlCommand cmd = new MySqlCommand(sqlColumna, conexion))
            {
                if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                {
                    Ejecutar(conexion, "ALTER TABLE DONACIONES ADD COLUMN tipo VARCHAR(50) NULL;");
                }
            }

            _tablasListas = true;
        }

        private static void Ejecutar(MySqlConnection conexion, string sql)
        {
            using (MySqlCommand cmd = new MySqlCommand(sql, conexion))
            {
                cmd.ExecuteNonQuery();
            }
        }
    }
}