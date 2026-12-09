using System;
using System.IO;

namespace NaricesFriasUI.Controles
{
    public static class FotosMascotas
    {
        private static readonly string[] Extensiones = { ".jpg", ".jpeg", ".png", ".bmp" };

        public static string? ObtenerRuta(string nombreMascota)
        {
            if (string.IsNullOrWhiteSpace(nombreMascota)) return null;

            string carpeta = Path.Combine(AppContext.BaseDirectory, "Fotos");
            if (!Directory.Exists(carpeta))
                carpeta = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\..\..\Fotos"));

            foreach (string ext in Extensiones)
            {
                string ruta = Path.Combine(carpeta, nombreMascota.Trim() + ext);
                if (File.Exists(ruta)) return ruta;
            }
            return null;
        }
    }
}