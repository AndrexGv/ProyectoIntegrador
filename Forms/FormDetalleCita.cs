using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace NaricesFriasUI.Forms
{
    public partial class FormDetalleCita : Form
    {
        public FormDetalleCita(
            string mascota, string especie, string raza, string edad, string estadoMascota,
            string adoptante, string fecha, string observaciones, string estadoCita,
            string? rutaFoto)
        {
            InitializeComponent();

            Text = "Detalle de la mascota";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(640, 400);
            BackColor = Color.FromArgb(253, 232, 215);

            // Foto
            var pic = new PictureBox
            {
                Location = new Point(20, 20),
                Size = new Size(220, 360),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(246, 210, 184),
                BorderStyle = BorderStyle.FixedSingle
            };
            if (!string.IsNullOrWhiteSpace(rutaFoto) && File.Exists(rutaFoto))
            {
                using var fs = new FileStream(rutaFoto, FileMode.Open, FileAccess.Read);
                pic.Image = Image.FromStream(fs);
            }
            Controls.Add(pic);

            // Nombre grande
            Controls.Add(new Label
            {
                Text = mascota,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 42, 56),
                AutoSize = true,
                Location = new Point(260, 18)
            });

            int y = 70;

            void Seccion(string texto)
            {
                Controls.Add(new Label
                {
                    Text = texto,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(232, 106, 23),
                    AutoSize = true,
                    Location = new Point(260, y)
                });
                y += 26;
            }

            void Fila(string titulo, string valor, int alto = 22)
            {
                Controls.Add(new Label
                {
                    Text = titulo,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(31, 58, 95),
                    AutoSize = true,
                    Location = new Point(260, y)
                });
                Controls.Add(new Label
                {
                    Text = string.IsNullOrWhiteSpace(valor) ? "-" : valor,
                    Font = new Font("Segoe UI", 10F),
                    Location = new Point(370, y - 2),
                    Size = new Size(250, alto)
                });
                y += alto + 6;
            }

            Seccion("DATOS DE LA MASCOTA");
            Fila("Especie", especie);
            Fila("Raza", raza);
            Fila("Edad", edad);
            Fila("Estado", estadoMascota);

            y += 10;
            Seccion("DATOS DE LA CITA");
            Fila("Adoptante", adoptante);
            Fila("Fecha", fecha);
            Fila("Estado", estadoCita);
            Fila("Observaciones", observaciones, 50);
        }
    }
}