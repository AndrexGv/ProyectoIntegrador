using System.Collections.Generic;
using System.Windows.Forms;

namespace NaricesFriasUI.Controles
{
    public partial class CitasControl : UserControl
    {
        public CitasControl() { InitializeComponent(); }

        public TextBox Buscar => txtBuscar;
        public ComboBox Mascota => cboMascota;
        public ComboBox Adoptante => cboAdoptante;
        public DateTimePicker FechaHora => dtpFechaHora;
        public TextBox Motivo => txtMotivo;
        public ComboBox Estado => cboEstado;
        public DataGridView Tabla => dgvCitas;
        public Button BotonBuscar => btnBuscar;
        public Button BotonVerTodos => btnVerTodos;
        public Button BotonLimpiar => btnLimpiar;
        public Button BotonGuardar => btnGuardar;
        public Button BotonEliminar => btnEliminar;

        public void CargarMascotas(IEnumerable<string> nombres)
        {
            string seleccionado = cboMascota.SelectedItem?.ToString();
            cboMascota.Items.Clear();
            foreach (string nombre in nombres) cboMascota.Items.Add(nombre);
            if (seleccionado != null && cboMascota.Items.Contains(seleccionado))
                cboMascota.SelectedItem = seleccionado;
            else if (cboMascota.Items.Count > 0)
                cboMascota.SelectedIndex = 0;
        }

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
    }
}
