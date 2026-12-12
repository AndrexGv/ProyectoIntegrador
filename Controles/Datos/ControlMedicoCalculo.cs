using System;
using System.Collections.Generic;
using System.Linq;

namespace NaricesFriasUI.Controles.Datos
{
    public class ResumenMedicoCalculado
    {
        public int PeluditosEnCuidado { get; set; }
        public int EnRecuperacion { get; set; }
        public int EnObservacion { get; set; }
        public string NombresCuidadoTexto { get; set; } = "";
        public int DiasEvaluacion { get; set; }
        public double PromedioConsultasDia { get; set; }
        public bool HayVirusEmergencia { get; set; }
        public string EstadoGeneral { get; set; } = "";
        public string DetalleEstado { get; set; } = "";
        public string MensajeEmergencia { get; set; } = "";
    }

    internal class ControlMedicoCalculo
    {
        private readonly ControlMedicoDatos _datos = new ControlMedicoDatos();

        public ResumenMedicoCalculado Calcular()
        {
            try
            {
                DatosMedicosBase baseDatos = _datos.ObtenerDatosMedicos();

                int recuperacion = Math.Max(0, baseDatos.EnRecuperacion);
                int observacion = Math.Max(0, baseDatos.EnObservacion);
                int totalCuidado = recuperacion + observacion;

                List<string> nombresLimpios = (baseDatos.NombresEnCuidado ?? new List<string>())
                    .Where(n => !string.IsNullOrWhiteSpace(n))
                    .Distinct()
                    .ToList();

                string nombresTexto = nombresLimpios.Count > 0
                    ? " (" + string.Join(", ", nombresLimpios) + ")"
                    : "";

                int dias = 0;
                if (baseDatos.FechaPrimeraAtencion.HasValue && (totalCuidado > 0 || baseDatos.TotalConsultas > 0))
                {
                    int diferencia = (DateTime.Today - baseDatos.FechaPrimeraAtencion.Value.Date).Days + 1;
                    dias = Math.Max(1, Math.Min(diferencia, 30));
                }

                double promedio = dias > 0
                    ? Math.Round((double)baseDatos.TotalConsultas / dias, 1)
                    : 0;

                bool emergencia = baseDatos.HayAlertaVirus;

                return new ResumenMedicoCalculado
                {
                    PeluditosEnCuidado = totalCuidado,
                    EnRecuperacion = recuperacion,
                    EnObservacion = observacion,
                    NombresCuidadoTexto = nombresTexto,
                    DiasEvaluacion = dias,
                    PromedioConsultasDia = promedio,
                    HayVirusEmergencia = emergencia,
                    EstadoGeneral = emergencia ? "EMERGENCIA" : "CONTROLADO",
                    DetalleEstado = emergencia ? "Virus detectado · Atención urgente" : "Sin emergencias graves · Pico de contagios superado",
                    MensajeEmergencia = emergencia ? "EMERGENCIA: Posible virus detectado en los animales" : string.Empty
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Error al calcular el resumen médico: " + ex.Message, ex);
            }
        }
    }
}