using System.Collections.Generic;
using System.Windows.Forms;

namespace NaricesFriasUI.Controles
{
    public partial class MascotasControl : UserControl
    {
        public MascotasControl() { InitializeComponent(); }

        public TextBox Buscar => txtBuscar;
        public TextBox Nombre => txtNombreMascota;
        public ComboBox Especie => cboEspecie;
        public TextBox Raza => txtRaza;
        public NumericUpDown Edad => numEdad;
        public ComboBox Sexo => cboSexo;
        public ComboBox Adoptante => cboAdoptante;
        public DataGridView Tabla => dgvMascotas;
        public Button BotonBuscar => btnBuscar;
        public Button BotonVerTodos => btnVerTodos;
        public Button BotonLimpiar => btnLimpiar;
        public Button BotonGuardar => btnGuardar;
        public Button BotonEliminar => btnEliminar;

        public void CargarAdoptantes(IEnumerable<string> nombres)
        {
            string seleccionado = cboAdoptante.SelectedItem?.ToString();
            cboAdoptante.Items.Clear();
            foreach (string nombre in nombres) cboAdoptante.Items.Add(nombre);
            if (seleccionado != null && cboAdoptante.Items.Contains(seleccionado))
                cboAdoptante.SelectedItem = seleccionado;
            else if (cboAdoptante.Items.Count > 0)
                cboAdoptante.SelectedIndex = 0;
        }

        private void txtNombreMascota_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
