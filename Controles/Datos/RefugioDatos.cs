using MySqlConnector;
using NaricesFriasUI.Forms;
using System;
using System.Collections.Generic;

namespace NaricesFriasUI.Controles.Datos
{
    public class RefugioDatos
    {
        internal List<Mascota> ObtenerMascotas()
        {
            List<Mascota> lista = new List<Mascota>();

            try
            {
                using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
                {
                    conexion.Open();
                    List<string> cols = ObtenerColumnas(conexion, "ANIMAL");

                    string sql = "SELECT * FROM ANIMAL;";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conexion))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Mascota m = new Mascota();

                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                if (reader.IsDBNull(i)) continue;
                                string col = i < cols.Count ? cols[i].ToLowerInvariant() : reader.GetName(i).ToLowerInvariant();
                                object val = reader.GetValue(i);

                                if (col == "id_animal" || col == "id")
                                {
                                    if (int.TryParse(val.ToString(), out int id)) m.Id = id;
                                }
                                else if (col.Contains("nombre"))
                                {
                                    m.Nombre = val.ToString() ?? "";
                                }
                                else if (col.Contains("especie") || col.Contains("tipo"))
                                {
                                    m.Especie = val.ToString() ?? "";
                                }
                                else if (col.Contains("raza"))
                                {
                                    m.Raza = val.ToString() ?? "";
                                }
                                else if (col.Contains("edad"))
                                {
                                    if (int.TryParse(val.ToString(), out int edad)) m.Edad = edad;
                                }
                                else if (col.Contains("estado") || col.Contains("sexo"))
                                {
                                    if (string.IsNullOrWhiteSpace(m.Sexo) || col.Contains("estado"))
                                    {
                                        m.Sexo = val.ToString() ?? "";
                                    }
                                }
                            }

                            if (!string.IsNullOrWhiteSpace(m.Nombre))
                            {
                                lista.Add(m);
                            }
                        }
                    }

                    if (ExisteTabla(conexion, "ADOPCION") && ExisteTabla(conexion, "ADOPTANTE"))
                    {
                        List<string> colsAdop = ObtenerColumnas(conexion, "ADOPCION");
                        List<string> colsAdp = ObtenerColumnas(conexion, "ADOPTANTE");

                        string colIdAnimal = colsAdop.Find(c => c.ToLowerInvariant().Contains("animal")) ?? "id_animal";
                        string colIdAdoptante = colsAdop.Find(c => c.ToLowerInvariant().Contains("adoptante")) ?? "id_adoptante";
                        string colNombreAdp = colsAdp.Find(c => c.ToLowerInvariant().Contains("nombre")) ?? "nombre_completo";

                        string sqlRel = $@"SELECT a.id_animal, a.nombre, adp.{colNombreAdp}
                                          FROM ADOPCION ad
                                          JOIN ANIMAL a ON ad.{colIdAnimal} = a.id_animal
                                          JOIN ADOPTANTE adp ON ad.{colIdAdoptante} = adp.id_adoptante;";

                        using (MySqlCommand cmdRel = new MySqlCommand(sqlRel, conexion))
                        using (MySqlDataReader readerRel = cmdRel.ExecuteReader())
                        {
                            while (readerRel.Read())
                            {
                                if (readerRel.IsDBNull(2)) continue;
                                int idAni = !readerRel.IsDBNull(0) && int.TryParse(readerRel.GetValue(0).ToString(), out int parsedId) ? parsedId : 0;
                                string nomMascota = !readerRel.IsDBNull(1) ? readerRel.GetString(1) : "";
                                string nomAdoptante = readerRel.GetString(2);

                                Mascota encontrada = lista.Find(x =>
                                    (idAni > 0 && x.Id == idAni) ||
                                    (!string.IsNullOrWhiteSpace(nomMascota) && string.Equals(x.Nombre, nomMascota, StringComparison.OrdinalIgnoreCase)));

                                if (encontrada != null && !string.IsNullOrWhiteSpace(nomAdoptante))
                                {
                                    encontrada.Adoptante = nomAdoptante;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener mascotas: " + ex.Message, ex);
            }

            return lista;
        }

        internal void GuardarMascota(Mascota mascota)
        {
            if (mascota == null || string.IsNullOrWhiteSpace(mascota.Nombre))
                throw new Exception("El nombre de la mascota es obligatorio.");

            try
            {
                using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
                {
                    conexion.Open();
                    List<string> cols = ObtenerColumnas(conexion, "ANIMAL");
                    string colIdAnimal = cols.Find(c => c.ToLowerInvariant() == "id_animal" || c.ToLowerInvariant() == "id") ?? "id_animal";

                    int? idAnimal = null;
                    if (mascota.Id > 0)
                    {
                        idAnimal = mascota.Id;
                    }
                    else
                    {
                        string sqlBuscar = $"SELECT {colIdAnimal} FROM ANIMAL WHERE nombre = @nombre LIMIT 1;";
                        using (MySqlCommand cmdBuscar = new MySqlCommand(sqlBuscar, conexion))
                        {
                            cmdBuscar.Parameters.AddWithValue("@nombre", mascota.Nombre.Trim());
                            object res = cmdBuscar.ExecuteScalar();
                            if (res != null && res != DBNull.Value)
                            {
                                idAnimal = Convert.ToInt32(res);
                            }
                        }
                    }

                    if (idAnimal.HasValue)
                    {
                        List<string> sets = new List<string>();
                        foreach (string col in cols)
                        {
                            string cLow = col.ToLowerInvariant();
                            if (cLow == colIdAnimal.ToLowerInvariant()) continue;

                            if (cLow.Contains("nombre"))
                                sets.Add($"{col} = @nombre");
                            else if (cLow.Contains("especie") && !string.IsNullOrWhiteSpace(mascota.Especie))
                                sets.Add($"{col} = @especie");
                            else if (cLow.Contains("raza") && !string.IsNullOrWhiteSpace(mascota.Raza))
                                sets.Add($"{col} = @raza");
                            else if (cLow.Contains("edad"))
                                sets.Add($"{col} = @edad");
                            else if ((cLow.Contains("estado") || cLow.Contains("sexo")) && !string.IsNullOrWhiteSpace(mascota.Sexo))
                                sets.Add($"{col} = @estado");
                        }

                        if (sets.Count > 0)
                        {
                            string sqlUpdate = $"UPDATE ANIMAL SET {string.Join(", ", sets)} WHERE {colIdAnimal} = @id;";
                            using (MySqlCommand cmdUpd = new MySqlCommand(sqlUpdate, conexion))
                            {
                                cmdUpd.Parameters.AddWithValue("@id", idAnimal.Value);
                                cmdUpd.Parameters.AddWithValue("@nombre", mascota.Nombre.Trim());
                                cmdUpd.Parameters.AddWithValue("@especie", string.IsNullOrWhiteSpace(mascota.Especie) ? "Perro" : mascota.Especie.Trim());
                                cmdUpd.Parameters.AddWithValue("@raza", string.IsNullOrWhiteSpace(mascota.Raza) ? "Mestizo" : mascota.Raza.Trim());
                                cmdUpd.Parameters.AddWithValue("@edad", mascota.Edad);
                                cmdUpd.Parameters.AddWithValue("@estado", string.IsNullOrWhiteSpace(mascota.Sexo) ? "En refugio" : mascota.Sexo.Trim());
                                cmdUpd.ExecuteNonQuery();
                            }
                        }
                    }
                    else
                    {
                        List<string> insertCols = new List<string>();
                        List<string> insertParams = new List<string>();

                        foreach (string col in cols)
                        {
                            string cLow = col.ToLowerInvariant();
                            if (cLow == colIdAnimal.ToLowerInvariant()) continue;

                            if (cLow.Contains("nombre"))
                            {
                                insertCols.Add(col);
                                insertParams.Add("@nombre");
                            }
                            else if (cLow.Contains("especie"))
                            {
                                insertCols.Add(col);
                                insertParams.Add("@especie");
                            }
                            else if (cLow.Contains("raza"))
                            {
                                insertCols.Add(col);
                                insertParams.Add("@raza");
                            }
                            else if (cLow.Contains("edad"))
                            {
                                insertCols.Add(col);
                                insertParams.Add("@edad");
                            }
                            else if (cLow.Contains("estado") || cLow.Contains("sexo"))
                            {
                                insertCols.Add(col);
                                insertParams.Add("@estado");
                            }
                        }

                        if (insertCols.Count > 0)
                        {
                            string sqlIns = $"INSERT INTO ANIMAL ({string.Join(", ", insertCols)}) VALUES ({string.Join(", ", insertParams)}); SELECT LAST_INSERT_ID();";
                            using (MySqlCommand cmdIns = new MySqlCommand(sqlIns, conexion))
                            {
                                cmdIns.Parameters.AddWithValue("@nombre", mascota.Nombre.Trim());
                                cmdIns.Parameters.AddWithValue("@especie", string.IsNullOrWhiteSpace(mascota.Especie) ? "Perro" : mascota.Especie.Trim());
                                cmdIns.Parameters.AddWithValue("@raza", string.IsNullOrWhiteSpace(mascota.Raza) ? "Mestizo" : mascota.Raza.Trim());
                                cmdIns.Parameters.AddWithValue("@edad", mascota.Edad);
                                cmdIns.Parameters.AddWithValue("@estado", string.IsNullOrWhiteSpace(mascota.Sexo) ? "En refugio" : mascota.Sexo.Trim());
                                object newId = cmdIns.ExecuteScalar();
                                if (newId != null && newId != DBNull.Value)
                                {
                                    idAnimal = Convert.ToInt32(newId);
                                }
                            }
                        }
                    }

                    if (idAnimal.HasValue && ExisteTabla(conexion, "ADOPCION") && ExisteTabla(conexion, "ADOPTANTE"))
                    {
                        SincronizarAdopcionMascota(conexion, idAnimal.Value, mascota.Adoptante);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al guardar mascota: " + ex.Message, ex);
            }
        }

        private object ValorFechaSeguroMySql(MySqlConnection conexion, string tabla, string columna)
        {
            string tipoCol = ObtenerTipoColumna(conexion, tabla, columna).ToLowerInvariant();
            DateTime ahora = DateTime.Now;
            if (ahora.Year < 1900) ahora = new DateTime(2026, 1, 12, 8, 0, 0);

            if (tipoCol.Contains("datetime") || tipoCol.Contains("timestamp"))
                return ahora;
            if (tipoCol.Contains("date"))
                return ahora.Date;
            if (tipoCol.Contains("year"))
                return ahora.Year;

            return ahora.Date;
        }

        private void SincronizarAdopcionMascota(MySqlConnection conexion, int idAnimal, string nombreAdoptante)
        {
            List<string> colsAdop = ObtenerColumnas(conexion, "ADOPCION");
            List<string> colsAdp = ObtenerColumnas(conexion, "ADOPTANTE");

            string colIdAdop = colsAdop.Find(c => c.ToLowerInvariant().Contains("adopcion")) ?? "id_adopcion";
            string colIdAnimal = colsAdop.Find(c => c.ToLowerInvariant().Contains("animal")) ?? "id_animal";
            string colIdAdoptante = colsAdop.Find(c => c.ToLowerInvariant().Contains("adoptante")) ?? "id_adoptante";
            string colIdAdpMain = colsAdp.Find(c => c.ToLowerInvariant() == "id_adoptante" || c.ToLowerInvariant() == "id") ?? "id_adoptante";
            string colNombreAdp = colsAdp.Find(c => c.ToLowerInvariant().Contains("nombre")) ?? "nombre_completo";

            bool sinAdoptante = string.IsNullOrWhiteSpace(nombreAdoptante) ||
                                string.Equals(nombreAdoptante.Trim(), "Sin adoptante", StringComparison.OrdinalIgnoreCase);

            if (sinAdoptante)
            {
                try
                {
                    using (MySqlCommand cmdDel = new MySqlCommand($"DELETE FROM ADOPCION WHERE {colIdAnimal} = @idAnimal;", conexion))
                    {
                        cmdDel.Parameters.AddWithValue("@idAnimal", idAnimal);
                        cmdDel.ExecuteNonQuery();
                    }
                }
                catch
                {
                }
                return;
            }

            object idAdpObj = null;
            using (MySqlCommand cmdFindAdp = new MySqlCommand($"SELECT {colIdAdpMain} FROM ADOPTANTE WHERE {colNombreAdp} = @nombre LIMIT 1;", conexion))
            {
                cmdFindAdp.Parameters.AddWithValue("@nombre", nombreAdoptante.Trim());
                idAdpObj = cmdFindAdp.ExecuteScalar();
            }

            if (idAdpObj == null || idAdpObj == DBNull.Value) return;
            int idAdoptante = Convert.ToInt32(idAdpObj);

            object idAdopExistente = null;
            using (MySqlCommand cmdFindAdop = new MySqlCommand($"SELECT {colIdAdop} FROM ADOPCION WHERE {colIdAnimal} = @idAnimal LIMIT 1;", conexion))
            {
                cmdFindAdop.Parameters.AddWithValue("@idAnimal", idAnimal);
                idAdopExistente = cmdFindAdop.ExecuteScalar();
            }

            if (idAdopExistente != null && idAdopExistente != DBNull.Value)
            {
                using (MySqlCommand cmdUpdAdop = new MySqlCommand($"UPDATE ADOPCION SET {colIdAdoptante} = @idAdp WHERE {colIdAdop} = @idAdop;", conexion))
                {
                    cmdUpdAdop.Parameters.AddWithValue("@idAdp", idAdoptante);
                    cmdUpdAdop.Parameters.AddWithValue("@idAdop", Convert.ToInt32(idAdopExistente));
                    cmdUpdAdop.ExecuteNonQuery();
                }
            }
            else
            {
                List<string> insCols = new List<string>();
                List<string> insParams = new List<string>();
                List<KeyValuePair<string, object>> prms = new List<KeyValuePair<string, object>>();

                foreach (string col in colsAdop)
                {
                    string cLow = col.ToLowerInvariant();
                    if (cLow == colIdAdop.ToLowerInvariant()) continue;

                    if (cLow.Contains("animal"))
                    {
                        insCols.Add(col);
                        string p = "@p_" + col;
                        insParams.Add(p);
                        prms.Add(new KeyValuePair<string, object>(p, idAnimal));
                    }
                    else if (cLow.Contains("adoptante"))
                    {
                        insCols.Add(col);
                        string p = "@p_" + col;
                        insParams.Add(p);
                        prms.Add(new KeyValuePair<string, object>(p, idAdoptante));
                    }
                    else if (cLow.Contains("fecha"))
                    {
                        insCols.Add(col);
                        string p = "@p_" + col;
                        insParams.Add(p);
                        prms.Add(new KeyValuePair<string, object>(p, ValorFechaSeguroMySql(conexion, "ADOPCION", col)));
                    }
                    else if (cLow.Contains("observ") || cLow.Contains("nota") || cLow.Contains("motivo") || cLow.Contains("estado"))
                    {
                        insCols.Add(col);
                        string p = "@p_" + col;
                        insParams.Add(p);
                        prms.Add(new KeyValuePair<string, object>(p, cLow.Contains("estado") ? "Aprobada" : "Asignado desde sistema"));
                    }
                }

                if (insCols.Count > 0)
                {
                    string sqlInsAdop = $"INSERT INTO ADOPCION ({string.Join(", ", insCols)}) VALUES ({string.Join(", ", insParams)});";
                    using (MySqlCommand cmdInsAdop = new MySqlCommand(sqlInsAdop, conexion))
                    {
                        foreach (var kv in prms)
                            cmdInsAdop.Parameters.AddWithValue(kv.Key, kv.Value);
                        cmdInsAdop.ExecuteNonQuery();
                    }
                }
            }
        }

        public void EliminarMascota(int id)
        {
            try
            {
                using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
                {
                    conexion.Open();
                    using (MySqlCommand cmd = new MySqlCommand("DELETE FROM ANIMAL WHERE id_animal = @id;", conexion))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar mascota: " + ex.Message, ex);
            }
        }

        internal List<Adoptante> ObtenerAdoptantes()
        {
            List<Adoptante> lista = new List<Adoptante>();

            try
            {
                using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
                {
                    conexion.Open();
                    if (!ExisteTabla(conexion, "ADOPTANTE")) return lista;

                    AsegurarColumnaCorreoAdoptante(conexion);

                    List<string> cols = ObtenerColumnas(conexion, "ADOPTANTE");
                    string sql = "SELECT * FROM ADOPTANTE;";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conexion))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Adoptante adp = new Adoptante();

                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                if (reader.IsDBNull(i)) continue;
                                string col = i < cols.Count ? cols[i].ToLowerInvariant() : reader.GetName(i).ToLowerInvariant();
                                object val = reader.GetValue(i);

                                if (col == "id_adoptante" || col == "id")
                                {
                                    if (int.TryParse(val.ToString(), out int id)) adp.Id = id;
                                }
                                else if (col.Contains("nombre"))
                                {
                                    adp.Nombre = val.ToString() ?? "";
                                }
                                else if (col == "ci" || col.Contains("carnet") || col.Contains("cedula") || col.Contains("identidad") || col.Contains("documento"))
                                {
                                    adp.Documento = val.ToString() ?? "";
                                }
                                else if (col.Contains("tel") || col.Contains("cel") || col.Contains("fono"))
                                {
                                    adp.Telefono = val.ToString() ?? "";
                                }
                                else if (col.Contains("direc") || col.Contains("domicilio") || col.Contains("ubicacion"))
                                {
                                    adp.Direccion = val.ToString() ?? "";
                                }
                                else if (col.Contains("correo") || col.Contains("email") || col.Contains("mail"))
                                {
                                    adp.Correo = val.ToString() ?? "";
                                }
                            }

                            if (!string.IsNullOrWhiteSpace(adp.Nombre))
                            {
                                lista.Add(adp);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener adoptantes: " + ex.Message, ex);
            }

            return lista;
        }

        internal void GuardarAdoptante(Adoptante adoptante)
        {
            if (adoptante == null || string.IsNullOrWhiteSpace(adoptante.Nombre))
                throw new Exception("El nombre del adoptante es obligatorio.");

            try
            {
                using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
                {
                    conexion.Open();
                    List<string> cols = ObtenerColumnas(conexion, "ADOPTANTE");
                    string colId = cols.Find(c => c.ToLowerInvariant() == "id_adoptante" || c.ToLowerInvariant() == "id") ?? "id_adoptante";

                    bool existe = false;
                    if (adoptante.Id > 0)
                    {
                        using (MySqlCommand cmdCheck = new MySqlCommand($"SELECT COUNT(*) FROM ADOPTANTE WHERE {colId} = @id;", conexion))
                        {
                            cmdCheck.Parameters.AddWithValue("@id", adoptante.Id);
                            existe = Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0;
                        }
                    }

                    string valorCorreo = adoptante.Correo?.Trim() ?? "";

                    if (existe)
                    {
                        List<string> sets = new List<string>();
                        foreach (string col in cols)
                        {
                            string cLow = col.ToLowerInvariant();
                            if (cLow == colId.ToLowerInvariant()) continue;

                            if (cLow.Contains("nombre"))
                                sets.Add($"{col} = @nombre");
                            else if (cLow == "ci" || cLow.Contains("carnet") || cLow.Contains("cedula") || cLow.Contains("identidad") || cLow.Contains("documento"))
                                sets.Add($"{col} = @doc");
                            else if (cLow.Contains("tel") || cLow.Contains("cel") || cLow.Contains("fono"))
                                sets.Add($"{col} = @tel");
                            else if (cLow.Contains("direc") || cLow.Contains("domicilio") || cLow.Contains("ubicacion"))
                                sets.Add($"{col} = @dir");
                            else if (cLow.Contains("correo") || cLow.Contains("email") || cLow.Contains("mail"))
                                sets.Add($"{col} = @correo");
                        }

                        if (sets.Count > 0)
                        {
                            string sqlUpd = $"UPDATE ADOPTANTE SET {string.Join(", ", sets)} WHERE {colId} = @id;";
                            using (MySqlCommand cmd = new MySqlCommand(sqlUpd, conexion))
                            {
                                cmd.Parameters.AddWithValue("@id", adoptante.Id);
                                cmd.Parameters.AddWithValue("@nombre", adoptante.Nombre.Trim());
                                cmd.Parameters.AddWithValue("@doc", adoptante.Documento?.Trim() ?? "");
                                cmd.Parameters.AddWithValue("@tel", adoptante.Telefono?.Trim() ?? "");
                                cmd.Parameters.AddWithValue("@dir", adoptante.Direccion?.Trim() ?? "");
                                cmd.Parameters.AddWithValue("@correo", valorCorreo);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                    else
                    {
                        List<string> insertCols = new List<string>();
                        List<string> insertParams = new List<string>();

                        foreach (string col in cols)
                        {
                            string cLow = col.ToLowerInvariant();
                            if (cLow == colId.ToLowerInvariant()) continue;

                            if (cLow.Contains("nombre"))
                            {
                                insertCols.Add(col);
                                insertParams.Add("@nombre");
                            }
                            else if (cLow == "ci" || cLow.Contains("carnet") || cLow.Contains("cedula") || cLow.Contains("identidad") || cLow.Contains("documento"))
                            {
                                insertCols.Add(col);
                                insertParams.Add("@doc");
                            }
                            else if (cLow.Contains("tel") || cLow.Contains("cel") || cLow.Contains("fono"))
                            {
                                insertCols.Add(col);
                                insertParams.Add("@tel");
                            }
                            else if (cLow.Contains("direc") || cLow.Contains("domicilio") || cLow.Contains("ubicacion"))
                            {
                                insertCols.Add(col);
                                insertParams.Add("@dir");
                            }
                            else if (cLow.Contains("correo") || cLow.Contains("email") || cLow.Contains("mail"))
                            {
                                insertCols.Add(col);
                                insertParams.Add("@correo");
                            }
                        }

                        if (insertCols.Count > 0)
                        {
                            string sqlIns = $"INSERT INTO ADOPTANTE ({string.Join(", ", insertCols)}) VALUES ({string.Join(", ", insertParams)});";
                            using (MySqlCommand cmd = new MySqlCommand(sqlIns, conexion))
                            {
                                cmd.Parameters.AddWithValue("@nombre", adoptante.Nombre.Trim());
                                cmd.Parameters.AddWithValue("@doc", adoptante.Documento?.Trim() ?? "");
                                cmd.Parameters.AddWithValue("@tel", adoptante.Telefono?.Trim() ?? "");
                                cmd.Parameters.AddWithValue("@dir", adoptante.Direccion?.Trim() ?? "");
                                cmd.Parameters.AddWithValue("@correo", valorCorreo);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al guardar adoptante: " + ex.Message, ex);
            }
        }

        public void EliminarAdoptante(int id)
        {
            try
            {
                using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
                {
                    conexion.Open();
                    using (MySqlCommand cmd = new MySqlCommand("DELETE FROM ADOPTANTE WHERE id_adoptante = @id;", conexion))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar adoptante: " + ex.Message, ex);
            }
        }

        internal List<Cita> ObtenerCitas()
        {
            List<Cita> lista = new List<Cita>();

            try
            {
                using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
                {
                    conexion.Open();
                    if (!ExisteTabla(conexion, "SEGUIMIENTO_POST_ADOPCION")) return lista;

                    List<string> colsSeg = ObtenerColumnas(conexion, "SEGUIMIENTO_POST_ADOPCION");
                    List<string> colsAdop = ExisteTabla(conexion, "ADOPCION") ? ObtenerColumnas(conexion, "ADOPCION") : new List<string>();

                    string colIdAdopSeg = colsSeg.Find(c => c.ToLowerInvariant().Contains("adopcion")) ?? "id_adopcion";
                    string colIdAdopMain = colsAdop.Find(c => c.ToLowerInvariant().Contains("adopcion")) ?? "id_adopcion";
                    string colIdAnimal = colsAdop.Find(c => c.ToLowerInvariant().Contains("animal")) ?? "id_animal";
                    string colIdAdoptante = colsAdop.Find(c => c.ToLowerInvariant().Contains("adoptante")) ?? "id_adoptante";

                    string sql = $@"SELECT s.*, a.nombre AS nombre_animal, adp.nombre_completo AS nombre_adoptante
                                   FROM SEGUIMIENTO_POST_ADOPCION s
                                   LEFT JOIN ADOPCION ad ON s.{colIdAdopSeg} = ad.{colIdAdopMain}
                                   LEFT JOIN ANIMAL a ON ad.{colIdAnimal} = a.id_animal
                                   LEFT JOIN ADOPTANTE adp ON ad.{colIdAdoptante} = adp.id_adoptante;";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conexion))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Cita c = new Cita();

                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                if (reader.IsDBNull(i)) continue;
                                string col = reader.GetName(i).ToLowerInvariant();
                                object val = reader.GetValue(i);

                                if (col == "id_seguimiento" || col == "id")
                                {
                                    if (int.TryParse(val.ToString(), out int id)) c.Id = id;
                                }
                                else if (col == "nombre_animal")
                                {
                                    c.Mascota = val.ToString() ?? "";
                                }
                                else if (col == "nombre_adoptante")
                                {
                                    c.Adoptante = val.ToString() ?? "";
                                }
                                else if (col.Contains("fecha"))
                                {
                                    if (DateTime.TryParse(val.ToString(), out DateTime dt)) c.FechaHora = dt;
                                }
                                else if (col.Contains("observ") || col.Contains("motivo") || col.Contains("nota") || col.Contains("descrip") || col.Contains("receta") || col.Contains("vacuna"))
                                {
                                    if (string.IsNullOrWhiteSpace(c.Motivo))
                                        c.Motivo = val.ToString() ?? "";
                                }
                                else if (col.Contains("estado"))
                                {
                                    c.Estado = val.ToString() ?? "";
                                }
                            }

                            if (!string.IsNullOrWhiteSpace(c.Mascota) || !string.IsNullOrWhiteSpace(c.Motivo))
                            {
                                if (string.IsNullOrWhiteSpace(c.Mascota)) c.Mascota = "General";
                                if (string.IsNullOrWhiteSpace(c.Adoptante)) c.Adoptante = "Refugio Narices Frías";
                                if (string.IsNullOrWhiteSpace(c.Estado)) c.Estado = "Registrado";
                                lista.Add(c);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener registros clínicos / citas: " + ex.Message, ex);
            }

            return lista;
        }

        internal void GuardarCita(Cita cita)
        {
            if (cita == null) throw new Exception("Los datos del registro son inválidos.");

            try
            {
                using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
                {
                    conexion.Open();
                    int idAdopcion = ObtenerOCrearIdAdopcion(conexion, cita.Mascota, cita.Adoptante);

                    List<string> colsSeg = ObtenerColumnas(conexion, "SEGUIMIENTO_POST_ADOPCION");
                    List<string> insertCols = new List<string>();
                    List<string> insertParams = new List<string>();

                    bool tieneFecha = false;
                    bool tieneMotivo = false;
                    bool tieneEstado = false;

                    foreach (string col in colsSeg)
                    {
                        string cLow = col.ToLowerInvariant();
                        if (cLow == "id_seguimiento" || cLow == "id") continue;

                        if (cLow.Contains("adopcion"))
                        {
                            insertCols.Add(col);
                            insertParams.Add("@idAdopcion");
                        }
                        else if (cLow.Contains("fecha"))
                        {
                            insertCols.Add(col);
                            insertParams.Add("@fecha");
                            tieneFecha = true;
                        }
                        else if (cLow.Contains("observ") || cLow.Contains("motivo") || cLow.Contains("nota") || cLow.Contains("descrip") || cLow.Contains("receta") || cLow.Contains("vacuna"))
                        {
                            insertCols.Add(col);
                            insertParams.Add("@motivo");
                            tieneMotivo = true;
                        }
                        else if (cLow.Contains("estado"))
                        {
                            insertCols.Add(col);
                            insertParams.Add("@estado");
                            tieneEstado = true;
                        }
                    }

                    if (insertCols.Count == 0)
                        throw new Exception("No se encontraron columnas compatibles en SEGUIMIENTO_POST_ADOPCION.");

                    string sqlIns = $"INSERT INTO SEGUIMIENTO_POST_ADOPCION ({string.Join(", ", insertCols)}) VALUES ({string.Join(", ", insertParams)});";
                    using (MySqlCommand cmdIns = new MySqlCommand(sqlIns, conexion))
                    {
                        cmdIns.Parameters.AddWithValue("@idAdopcion", idAdopcion);
                        if (tieneFecha)
                            cmdIns.Parameters.AddWithValue("@fecha", cita.FechaHora.Date);
                        if (tieneMotivo)
                            cmdIns.Parameters.AddWithValue("@motivo", cita.Motivo ?? "");
                        if (tieneEstado)
                            cmdIns.Parameters.AddWithValue("@estado", string.IsNullOrWhiteSpace(cita.Estado) ? "Registrado" : cita.Estado);

                        cmdIns.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al guardar registro: " + ex.Message, ex);
            }
        }

        internal void ActualizarCita(Cita cita)
        {
            if (cita == null || cita.Id <= 0)
                throw new Exception("No se encontró un registro válido para editar.");

            try
            {
                using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
                {
                    conexion.Open();
                    List<string> colsSeg = ObtenerColumnas(conexion, "SEGUIMIENTO_POST_ADOPCION");
                    string colId = colsSeg.Find(c => c.ToLowerInvariant() == "id_seguimiento" || c.ToLowerInvariant() == "id") ?? "id_seguimiento";

                    List<string> sets = new List<string>();
                    bool tieneFecha = false;
                    bool tieneMotivo = false;
                    bool tieneEstado = false;

                    foreach (string col in colsSeg)
                    {
                        string cLow = col.ToLowerInvariant();
                        if (cLow == colId.ToLowerInvariant() || cLow.Contains("adopcion")) continue;

                        if (cLow.Contains("fecha"))
                        {
                            sets.Add($"{col} = @fecha");
                            tieneFecha = true;
                        }
                        else if (cLow.Contains("observ") || cLow.Contains("motivo") || cLow.Contains("nota") || cLow.Contains("descrip") || cLow.Contains("receta") || cLow.Contains("vacuna"))
                        {
                            sets.Add($"{col} = @motivo");
                            tieneMotivo = true;
                        }
                        else if (cLow.Contains("estado"))
                        {
                            sets.Add($"{col} = @estado");
                            tieneEstado = true;
                        }
                    }

                    if (sets.Count == 0)
                        throw new Exception("No se encontraron columnas editables en SEGUIMIENTO_POST_ADOPCION.");

                    string sqlUpd = $"UPDATE SEGUIMIENTO_POST_ADOPCION SET {string.Join(", ", sets)} WHERE {colId} = @id;";
                    using (MySqlCommand cmd = new MySqlCommand(sqlUpd, conexion))
                    {
                        cmd.Parameters.AddWithValue("@id", cita.Id);
                        if (tieneFecha)
                            cmd.Parameters.AddWithValue("@fecha", cita.FechaHora.Date);
                        if (tieneMotivo)
                            cmd.Parameters.AddWithValue("@motivo", cita.Motivo ?? "");
                        if (tieneEstado)
                            cmd.Parameters.AddWithValue("@estado", string.IsNullOrWhiteSpace(cita.Estado) ? "Registrado" : cita.Estado);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar registro: " + ex.Message, ex);
            }
        }

        public void EliminarCita(int id)
        {
            if (id <= 0)
                throw new Exception("El identificador del registro no es válido.");

            try
            {
                using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
                {
                    conexion.Open();
                    List<string> colsSeg = ObtenerColumnas(conexion, "SEGUIMIENTO_POST_ADOPCION");
                    string colId = colsSeg.Find(c => c.ToLowerInvariant() == "id_seguimiento" || c.ToLowerInvariant() == "id") ?? "id_seguimiento";

                    string sqlDel = $"DELETE FROM SEGUIMIENTO_POST_ADOPCION WHERE {colId} = @id;";
                    using (MySqlCommand cmd = new MySqlCommand(sqlDel, conexion))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar cita / seguimiento: " + ex.Message, ex);
            }
        }

        private int ObtenerOCrearIdAdopcion(MySqlConnection conexion, string nombreMascota, string nombreAdoptante)
        {
            List<string> colsAdop = ObtenerColumnas(conexion, "ADOPCION");
            string colIdAdop = colsAdop.Find(c => c.ToLowerInvariant().Contains("adopcion")) ?? "id_adopcion";
            string colIdAnimal = colsAdop.Find(c => c.ToLowerInvariant().Contains("animal")) ?? "id_animal";
            string colIdAdoptante = colsAdop.Find(c => c.ToLowerInvariant().Contains("adoptante")) ?? "id_adoptante";

            string sqlBuscar = $@"SELECT ad.{colIdAdop}
                                 FROM ADOPCION ad
                                 JOIN ANIMAL a ON ad.{colIdAnimal} = a.id_animal
                                 JOIN ADOPTANTE adp ON ad.{colIdAdoptante} = adp.id_adoptante
                                 WHERE a.nombre = @mascota AND adp.nombre_completo = @adoptante
                                 LIMIT 1;";

            using (MySqlCommand cmd = new MySqlCommand(sqlBuscar, conexion))
            {
                cmd.Parameters.AddWithValue("@mascota", nombreMascota ?? "");
                cmd.Parameters.AddWithValue("@adoptante", nombreAdoptante ?? "");
                object resultado = cmd.ExecuteScalar();
                if (resultado != null && resultado != DBNull.Value) return Convert.ToInt32(resultado);
            }

            object idAnimalObj = null;
            if (!string.IsNullOrWhiteSpace(nombreMascota))
            {
                using (MySqlCommand cmdAnimal = new MySqlCommand("SELECT id_animal FROM ANIMAL WHERE nombre = @mascota LIMIT 1;", conexion))
                {
                    cmdAnimal.Parameters.AddWithValue("@mascota", nombreMascota);
                    idAnimalObj = cmdAnimal.ExecuteScalar();
                }
            }

            if (idAnimalObj == null || idAnimalObj == DBNull.Value)
            {
                using (MySqlCommand cmdPrimerAnimal = new MySqlCommand("SELECT id_animal FROM ANIMAL LIMIT 1;", conexion))
                {
                    idAnimalObj = cmdPrimerAnimal.ExecuteScalar();
                }
            }

            object idAdoptanteObj = null;
            if (!string.IsNullOrWhiteSpace(nombreAdoptante))
            {
                using (MySqlCommand cmdAdoptante = new MySqlCommand("SELECT id_adoptante FROM ADOPTANTE WHERE nombre_completo = @adoptante LIMIT 1;", conexion))
                {
                    cmdAdoptante.Parameters.AddWithValue("@adoptante", nombreAdoptante);
                    idAdoptanteObj = cmdAdoptante.ExecuteScalar();
                }
            }

            if (idAdoptanteObj == null || idAdoptanteObj == DBNull.Value)
            {
                using (MySqlCommand cmdPrimerAdoptante = new MySqlCommand("SELECT id_adoptante FROM ADOPTANTE LIMIT 1;", conexion))
                {
                    idAdoptanteObj = cmdPrimerAdoptante.ExecuteScalar();
                }
            }

            if (idAnimalObj == null || idAnimalObj == DBNull.Value || idAdoptanteObj == null || idAdoptanteObj == DBNull.Value)
            {
                throw new Exception("No se encontró un animal o adoptante válido en la base de datos para crear el seguimiento.");
            }

            List<string> columnasInsert = new List<string>();
            List<string> parametrosInsert = new List<string>();
            List<KeyValuePair<string, object>> prms = new List<KeyValuePair<string, object>>();

            foreach (string col in colsAdop)
            {
                string cLower = col.ToLowerInvariant();
                if (cLower == colIdAdop.ToLowerInvariant()) continue;

                if (cLower.Contains("animal"))
                {
                    columnasInsert.Add(col);
                    string p = "@p_" + col;
                    parametrosInsert.Add(p);
                    prms.Add(new KeyValuePair<string, object>(p, Convert.ToInt32(idAnimalObj)));
                }
                else if (cLower.Contains("adoptante"))
                {
                    columnasInsert.Add(col);
                    string p = "@p_" + col;
                    parametrosInsert.Add(p);
                    prms.Add(new KeyValuePair<string, object>(p, Convert.ToInt32(idAdoptanteObj)));
                }
                else if (cLower.Contains("fecha"))
                {
                    columnasInsert.Add(col);
                    string p = "@p_" + col;
                    parametrosInsert.Add(p);
                    prms.Add(new KeyValuePair<string, object>(p, ValorFechaSeguroMySql(conexion, "ADOPCION", col)));
                }
                else if (cLower.Contains("observ") || cLower.Contains("nota") || cLower.Contains("motivo") || cLower.Contains("estado"))
                {
                    columnasInsert.Add(col);
                    string p = "@p_" + col;
                    parametrosInsert.Add(p);
                    prms.Add(new KeyValuePair<string, object>(p, cLower.Contains("estado") ? "Aprobada" : "Registrado desde sistema"));
                }
            }

            string sqlInsertar = $"INSERT INTO ADOPCION ({string.Join(", ", columnasInsert)}) VALUES ({string.Join(", ", parametrosInsert)}); SELECT LAST_INSERT_ID();";

            using (MySqlCommand cmdInsert = new MySqlCommand(sqlInsertar, conexion))
            {
                foreach (var kv in prms)
                    cmdInsert.Parameters.AddWithValue(kv.Key, kv.Value);
                return Convert.ToInt32(cmdInsert.ExecuteScalar());
            }
        }

        /// <summary>
        /// Si la tabla ADOPTANTE todavía no tiene columna de correo, la crea y llena
        /// correos de ejemplo (nombre.apellido@gmail.com). Solo actúa la primera vez.
        /// </summary>
        private void AsegurarColumnaCorreoAdoptante(MySqlConnection conexion)
        {
            try
            {
                List<string> cols = ObtenerColumnas(conexion, "ADOPTANTE");
                bool tieneCorreo = cols.Any(c =>
                {
                    string l = c.ToLowerInvariant();
                    return l.Contains("correo") || l.Contains("email") || l.Contains("mail");
                });
                if (tieneCorreo) return;

                string colId = cols.Find(c => c.ToLowerInvariant() == "id_adoptante" || c.ToLowerInvariant() == "id");
                string colNombre = cols.Find(c => c.ToLowerInvariant().Contains("nombre"));

                using (MySqlCommand alter = new MySqlCommand("ALTER TABLE ADOPTANTE ADD COLUMN correo VARCHAR(100);", conexion))
                {
                    alter.ExecuteNonQuery();
                }

                if (colId == null || colNombre == null) return;

                List<KeyValuePair<int, string>> adoptantes = new List<KeyValuePair<int, string>>();
                using (MySqlCommand sel = new MySqlCommand($"SELECT {colId}, {colNombre} FROM ADOPTANTE;", conexion))
                using (MySqlDataReader reader = sel.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (reader.IsDBNull(0) || reader.IsDBNull(1)) continue;
                        adoptantes.Add(new KeyValuePair<int, string>(Convert.ToInt32(reader.GetValue(0)), reader.GetString(1)));
                    }
                }

                foreach (KeyValuePair<int, string> a in adoptantes)
                {
                    using (MySqlCommand upd = new MySqlCommand($"UPDATE ADOPTANTE SET correo = @correo WHERE {colId} = @id;", conexion))
                    {
                        upd.Parameters.AddWithValue("@correo", CorreoDeEjemplo(a.Value));
                        upd.Parameters.AddWithValue("@id", a.Key);
                        upd.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                // Si no se puede modificar la tabla (permisos, etc.), el programa sigue funcionando sin correos.
            }
        }

        private static string CorreoDeEjemplo(string nombreCompleto)
        {
            string normal = (nombreCompleto ?? "").Trim().ToLowerInvariant().Normalize(System.Text.NormalizationForm.FormD);
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            foreach (char c in normal)
            {
                if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) == System.Globalization.UnicodeCategory.NonSpacingMark) continue;
                if (c >= 'a' && c <= 'z') sb.Append(c);
                else if (c == ' ' && sb.Length > 0 && sb[sb.Length - 1] != '.') sb.Append('.');
            }
            string usuario = sb.ToString().Trim('.');
            if (usuario == "") usuario = "adoptante";
            return usuario + "@gmail.com";
        }

        private bool ExisteTabla(MySqlConnection conexion, string tabla)
        {
            string sql = "SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = DATABASE() AND LOWER(table_name) = LOWER(@tabla);";
            using (MySqlCommand cmd = new MySqlCommand(sql, conexion))
            {
                cmd.Parameters.AddWithValue("@tabla", tabla);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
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

        private string ObtenerTipoColumna(MySqlConnection conexion, string tabla, string columna)
        {
            using (MySqlCommand cmd = new MySqlCommand($"DESCRIBE {tabla};", conexion))
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    if (string.Equals(reader.GetString(0), columna, StringComparison.OrdinalIgnoreCase))
                    {
                        return reader.GetString(1);
                    }
                }
            }
            return "DATE";
        }
    }
}