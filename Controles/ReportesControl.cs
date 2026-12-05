using System.Windows.Forms;

namespace NaricesFriasUI.Controles
{
    public partial class ReportesControl : UserControl
    {
        public ReportesControl() { InitializeComponent(); }

        public DataGridView Tabla => dgvReportes;
        public Button BotonActualizar => btnActualizar;
        public Button BotonExportar => btnExportar;

        public void ActualizarContadores(int adoptantes, int mascotas, int citas)
        {
            lblTotalAdoptantes.Text = adoptantes.ToString();
            lblTotalMascotas.Text = mascotas.ToString();
            lblTotalCitas.Text = citas.ToString();
        }

        private void dgvReportes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
