using System;
using System.Windows.Forms;

namespace NaricesFriasUI.Controles
{
    public partial class InicioControl : UserControl
    {
        public InicioControl()
        {
            InitializeComponent();
        }

        public void ConfigurarSesion(string usuario, string rol, string hora, string saludo, string fecha)
        {
            lblSaludo.Text = saludo + ", " + usuario;
            lblFecha.Text = fecha;
            lblUsuarioValor.Text = usuario;
            lblRolValor.Text = rol;
            lblIngresoValor.Text = hora;
        }

        public void ActualizarResumen(int totalAdoptantes, int totalMascotas, int totalCitas)
        {
            lblTotalAdoptantes.Text = totalAdoptantes.ToString();
            lblTotalMascotas.Text = totalMascotas.ToString();
            lblTotalCitas.Text = totalCitas.ToString();
        }

        private void grpSesion_Enter(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }
    }
}
