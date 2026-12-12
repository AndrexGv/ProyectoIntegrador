using System;
using System.Collections.Generic;
using MySqlConnector;

namespace NaricesFriasUI.Controles.Datos
{
    public class DatosMedicosBase
    {
        public int EnRecuperacion { get; set; }
        public int EnObservacion { get; set; }
        public List<string> NombresEnCuidado { get; set; } = new List<string>();
        public DateTime? FechaPrimeraAtencion { get; set; }
        public int TotalConsultas { get; set; }
        public bool HayAlertaVirus { get; set; }
    }

    internal class ControlMedicoDatos
    {
        public DatosMedicosBase ObtenerDatosMedicos()
        {
            DatosMedicosBase datos = new DatosMedicosBase();

            try
            {
                using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
                {
                    conexion.Open();

                    string sqlAnimales = "SELECT nombre, estado_actual, fecha_rescate FROM ANIMAL;";
                    using (MySqlCommand cmd = new MySqlCommand(sqlAnimales, conexion))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string nombre = !reader.IsDBNull(0) ? reader.GetString(0) : "Sin nombre";
                            string estado = !reader.IsDBNull(1) ? reader.GetString(1).ToLowerInvariant() : "";

                            if (!reader.IsDBNull(2) && DateTime.TryParse(reader.GetValue(2).ToString(), out DateTime f))
                            {
                                if (!datos.FechaPrimeraAtencion.HasValue || f < datos.FechaPrimeraAtencion.Value)
                                {
                                    datos.FechaPrimeraAtencion = f;
                                }
                            }

                            if (estado.Contains("recuper"))
                            {
                                datos.EnRecuperacion++;
                                datos.NombresEnCuidado.Add(nombre);
                            }
                            else if (estado.Contains("observ") || estado.Contains("tratamiento") || estado.Contains("enferm"))
                            {
                                datos.EnObservacion++;
                                datos.NombresEnCuidado.Add(nombre);
                            }

                            if (estado.Contains("virus") || estado.Contains("contagio"))
                            {
                                datos.HayAlertaVirus = true;
                            }
                        }
                    }

                    List<string> columnasSeg = ObtenerColumnas(conexion, "SEGUIMIENTO_POST_ADOPCION");

                    string sqlSeguimiento = "SELECT * FROM SEGUIMIENTO_POST_ADOPCION;";
                    using (MySqlCommand cmdSeg = new MySqlCommand(sqlSeguimiento, conexion))
                    using (MySqlDataReader readerSeg = cmdSeg.ExecuteReader())
                    {
                        while (readerSeg.Read())
                        {
                            datos.TotalConsultas++;

                            for (int i = 0; i < readerSeg.FieldCount; i++)
                            {
                                if (readerSeg.IsDBNull(i)) continue;

                                object valor = readerSeg.GetValue(i);
                                string texto = valor.ToString() ?? "";
                                string textoMinus = texto.ToLowerInvariant();
                                string colMinus = i < columnasSeg.Count ? columnasSeg[i].ToLowerInvariant() : "";

                                if (textoMinus.Contains("virus") || textoMinus.Contains("contagio") || textoMinus.Contains("emergencia"))
                                {
                                    datos.HayAlertaVirus = true;
                                }

                                if (colMinus.Contains("fecha") && DateTime.TryParse(texto, out DateTime fechaSeg))
                                {
                                    if (!datos.FechaPrimeraAtencion.HasValue || fechaSeg < datos.FechaPrimeraAtencion.Value)
                                    {
                                        datos.FechaPrimeraAtencion = fechaSeg;
                                    }
                                }
                            }
                        }
                    }
                }

                return datos;
            }
            catch (MySqlException ex)
            {
                throw new Exception("Error de base de datos al cargar control médico: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error inesperado al obtener datos médicos: " + ex.Message, ex);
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
    }
}