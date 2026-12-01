using System;
using System.Collections.Generic;
using MySqlConnector;
using NaricesFriasUI.Forms;

namespace NaricesFriasUI.Controles.Datos
{
    internal class RefugioDatos
    {
        public List<Adoptante> ObtenerAdoptantes()
        {
            List<Adoptante> lista = new List<Adoptante>();

            using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                string sql = "SELECT * FROM ADOPTANTE ORDER BY 1 DESC;";

                using (MySqlCommand cmd = new MySqlCommand(sql, conexion))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Adoptante
                        {
                            Id = reader.FieldCount > 0 && !reader.IsDBNull(0) ? Convert.ToInt32(reader.GetValue(0)) : 0,
                            Nombre = reader.FieldCount > 1 && !reader.IsDBNull(1) ? reader.GetValue(1).ToString() : "",
                            Documento = reader.FieldCount > 2 && !reader.IsDBNull(2) ? reader.GetValue(2).ToString() : "",
                            Telefono = reader.FieldCount > 3 && !reader.IsDBNull(3) ? reader.GetValue(3).ToString() : "",
                            Direccion = reader.FieldCount > 4 && !reader.IsDBNull(4) ? reader.GetValue(4).ToString() : "",
                            Correo = reader.FieldCount > 5 && !reader.IsDBNull(5) ? reader.GetValue(5).ToString() : ""
                        });
                    }
                }
            }

            return lista;
        }

        public void GuardarAdoptante(Adoptante a)
        {
            using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                List<string> cols = ObtenerColumnas(conexion, "ADOPTANTE");

                string sql = a.Id == 0
                    ? $"INSERT INTO ADOPTANTE ({cols[1]}, {cols[2]}, {cols[3]}, {cols[4]}, {cols[5]}) VALUES (@nombre, @doc, @tel, @dir, @correo);"
                    : $"UPDATE ADOPTANTE SET {cols[1]} = @nombre, {cols[2]} = @doc, {cols[3]} = @tel, {cols[4]} = @dir, {cols[5]} = @correo WHERE {cols[0]} = @id;";

                using (MySqlCommand cmd = new MySqlCommand(sql, conexion))
                {
                    if (a.Id != 0) cmd.Parameters.AddWithValue("@id", a.Id);
                    cmd.Parameters.AddWithValue("@nombre", a.Nombre);
                    cmd.Parameters.AddWithValue("@doc", a.Documento);
                    cmd.Parameters.AddWithValue("@tel", a.Telefono);
                    cmd.Parameters.AddWithValue("@dir", a.Direccion);
                    cmd.Parameters.AddWithValue("@correo", a.Correo);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void EliminarAdoptante(int id)
        {
            using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                List<string> cols = ObtenerColumnas(conexion, "ADOPTANTE");
                string sql = $"DELETE FROM ADOPTANTE WHERE {cols[0]} = @id;";
                using (MySqlCommand cmd = new MySqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Mascota> ObtenerMascotas()
        {
            List<Mascota> lista = new List<Mascota>();

            using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                string sql = @"SELECT a.id_animal, a.nombre, a.especie, a.raza, a.edad_aprox, a.estado_actual,
                                      IFNULL((SELECT adp.nombre_completo 
                                              FROM ADOPCION ad 
                                              JOIN ADOPTANTE adp ON ad.id_adoptante = adp.id_adoptante 
                                              WHERE ad.id_animal = a.id_animal 
                                              ORDER BY ad.id_adopcion DESC LIMIT 1), 'Sin adoptante') AS adoptante
                               FROM ANIMAL a
                               ORDER BY a.id_animal DESC;";

                using (MySqlCommand cmd = new MySqlCommand(sql, conexion))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Mascota
                        {
                            Id = reader.GetInt32(0),
                            Nombre = reader.IsDBNull(1) ? "" : reader.GetString(1),
                            Especie = reader.IsDBNull(2) ? "" : reader.GetString(2),
                            Raza = reader.IsDBNull(3) ? "" : reader.GetString(3),
                            Edad = reader.IsDBNull(4) ? 0 : reader.GetInt32(4),
                            Sexo = reader.IsDBNull(5) ? "En refugio" : reader.GetString(5),
                            Adoptante = reader.IsDBNull(6) ? "Sin adoptante" : reader.GetString(6)
                        });
                    }
                }
            }

            return lista;
        }

        public void GuardarMascota(Mascota m)
        {
            using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                string estado = string.IsNullOrWhiteSpace(m.Adoptante) || m.Adoptante == "Sin adoptante"
                    ? "En refugio"
                    : "Adoptado";

                string sql = m.Id == 0
                    ? @"INSERT INTO ANIMAL (nombre, especie, raza, edad_aprox, fecha_rescate, estado_actual)
                        VALUES (@nombre, @especie, @raza, @edad, @fecha, @estado);"
                    : @"UPDATE ANIMAL 
                        SET nombre = @nombre, especie = @especie, raza = @raza, 
                            edad_aprox = @edad, estado_actual = @estado 
                        WHERE id_animal = @id;";

                using (MySqlCommand cmd = new MySqlCommand(sql, conexion))
                {
                    if (m.Id != 0) cmd.Parameters.AddWithValue("@id", m.Id);
                    cmd.Parameters.AddWithValue("@nombre", m.Nombre);
                    cmd.Parameters.AddWithValue("@especie", m.Especie);
                    cmd.Parameters.AddWithValue("@raza", m.Raza);
                    cmd.Parameters.AddWithValue("@edad", m.Edad);
                    cmd.Parameters.AddWithValue("@fecha", DateTime.Today.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@estado", estado);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void EliminarMascota(int id)
        {
            using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                string sql = "DELETE FROM ANIMAL WHERE id_animal = @id;";
                using (MySqlCommand cmd = new MySqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Cita> ObtenerCitas()
        {
            List<Cita> lista = new List<Cita>();

            using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                string sql = @"SELECT s.*, a.nombre, adp.nombre_completo
                               FROM SEGUIMIENTO_POST_ADOPCION s
                               JOIN ADOPCION ad ON s.id_adopcion = ad.id_adopcion
                               JOIN ANIMAL a ON ad.id_animal = a.id_animal
                               JOIN ADOPTANTE adp ON ad.id_adoptante = adp.id_adoptante
                               ORDER BY 1 DESC;";

                using (MySqlCommand cmd = new MySqlCommand(sql, conexion))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    int total = reader.FieldCount;
                    while (reader.Read())
                    {
                        lista.Add(new Cita
                        {
                            Id = !reader.IsDBNull(0) ? Convert.ToInt32(reader.GetValue(0)) : 0,
                            FechaHora = !reader.IsDBNull(2) && DateTime.TryParse(reader.GetValue(2).ToString(), out DateTime f) ? f : DateTime.Now,
                            Motivo = !reader.IsDBNull(3) ? reader.GetValue(3).ToString() : "",
                            Estado = !reader.IsDBNull(4) ? reader.GetValue(4).ToString() : "Pendiente",
                            Mascota = !reader.IsDBNull(total - 2) ? reader.GetValue(total - 2).ToString() : "",
                            Adoptante = !reader.IsDBNull(total - 1) ? reader.GetValue(total - 1).ToString() : ""
                        });
                    }
                }
            }

            return lista;
        }

        public void GuardarCita(Cita c)
        {
            using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                List<string> cols = ObtenerColumnas(conexion, "SEGUIMIENTO_POST_ADOPCION");
                int idAdopcion = ObtenerOCrearIdAdopcion(conexion, c.Mascota, c.Adoptante);

                string sql = c.Id == 0
                    ? $"INSERT INTO SEGUIMIENTO_POST_ADOPCION ({cols[1]}, {cols[2]}, {cols[3]}, {cols[4]}) VALUES (@idAdopcion, @fecha, @motivo, @estado);"
                    : $"UPDATE SEGUIMIENTO_POST_ADOPCION SET {cols[1]} = @idAdopcion, {cols[2]} = @fecha, {cols[3]} = @motivo, {cols[4]} = @estado WHERE {cols[0]} = @id;";

                using (MySqlCommand cmd = new MySqlCommand(sql, conexion))
                {
                    if (c.Id != 0) cmd.Parameters.AddWithValue("@id", c.Id);
                    cmd.Parameters.AddWithValue("@idAdopcion", idAdopcion);
                    cmd.Parameters.AddWithValue("@fecha", c.FechaHora.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@motivo", c.Motivo);
                    cmd.Parameters.AddWithValue("@estado", c.Estado);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void EliminarCita(int id)
        {
            using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                List<string> cols = ObtenerColumnas(conexion, "SEGUIMIENTO_POST_ADOPCION");
                string sql = $"DELETE FROM SEGUIMIENTO_POST_ADOPCION WHERE {cols[0]} = @id;";
                using (MySqlCommand cmd = new MySqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private List<string> ObtenerColumnas(MySqlConnection conexion, string tabla)
        {
            List<string> columnas = new List<string>();
            using (MySqlCommand cmd = new MySqlCommand($"DESCRIBE {tabla};", conexion))
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    columnas.Add(reader.GetString(0));
                }
            }
            return columnas;
        }

        private int ObtenerOCrearIdAdopcion(MySqlConnection conexion, string nombreMascota, string nombreAdoptante)
        {
            string sqlBuscar = @"SELECT ad.id_adopcion 
                                 FROM ADOPCION ad
                                 JOIN ANIMAL a ON ad.id_animal = a.id_animal
                                 JOIN ADOPTANTE adp ON ad.id_adoptante = adp.id_adoptante
                                 WHERE a.nombre = @mascota AND adp.nombre_completo = @adoptante
                                 LIMIT 1;";

            using (MySqlCommand cmd = new MySqlCommand(sqlBuscar, conexion))
            {
                cmd.Parameters.AddWithValue("@mascota", nombreMascota);
                cmd.Parameters.AddWithValue("@adoptante", nombreAdoptante);
                object resultado = cmd.ExecuteScalar();
                if (resultado != null) return Convert.ToInt32(resultado);
            }

            string sqlInsertar = @"INSERT INTO ADOPCION (id_animal, id_adoptante, fecha_adopcion, observaciones)
                                   VALUES (
                                       (SELECT id_animal FROM ANIMAL WHERE nombre = @mascota LIMIT 1),
                                       (SELECT id_adoptante FROM ADOPTANTE WHERE nombre_completo = @adoptante LIMIT 1),
                                       @fecha,
                                       'Registrado desde sistema'
                                   );
                                   SELECT LAST_INSERT_ID();";

            using (MySqlCommand cmd = new MySqlCommand(sqlInsertar, conexion))
            {
                cmd.Parameters.AddWithValue("@mascota", nombreMascota);
                cmd.Parameters.AddWithValue("@adoptante", nombreAdoptante);
                cmd.Parameters.AddWithValue("@fecha", DateTime.Today.ToString("yyyy-MM-dd"));
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }
}