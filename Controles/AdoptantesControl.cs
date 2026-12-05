using System.Windows.Forms;

namespace NaricesFriasUI.Controles
{
    public partial class AdoptantesControl : UserControl
    {
        public AdoptantesControl() { InitializeComponent(); }

        public TextBox Buscar => txtBuscar;
        public TextBox Nombre => txtNombre;
        public TextBox Documento => txtDocumento;
        public TextBox Telefono => txtTelefono;
        public TextBox Direccion => txtDireccion;
        public TextBox Correo => txtCorreo;
        public DataGridView Tabla => dgvAdoptantes;
        public Button BotonBuscar => btnBuscar;
        public Button BotonVerTodos => btnVerTodos;
        public Button BotonLimpiar => btnLimpiar;
        public Button BotonGuardar => btnGuardar;
        public Button BotonEliminar => btnEliminar;

        private void dgvAdoptantes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblListado_Click(object sender, EventArgs e)
        {

        }
    }
}
