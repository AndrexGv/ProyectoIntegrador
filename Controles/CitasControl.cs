using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace NaricesFriasUI.Controles
{
    public partial class CitasControl : UserControl
    {
        // Se dispara al hacer clic en una celda de la columna "Mascota"
        public event Action<string, int>? MascotaClic;

        public CitasControl()
        {
            InitializeComponent();

            // Mensajes de ayuda dentro de los campos
            txtBuscar.PlaceholderText = "Ingrese el nombre de la mascota o del adoptante...";
            txtMotivo.PlaceholderText = "Ej.: vacuna, control médico";

            dgvCitas.CellClick += DgvCitas_CellClick;
            dgvCitas.DataBindingComplete += (s, e) => OcultarColumnasExtra();
            dgvCitas.ColumnAdded += (s, e) => OcultarColumnasExtra();
        }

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

        // Deja visibles solo Mascota y Adoptante (las demás siguen existiendo, solo ocultas)
        private void OcultarColumnasExtra()
        {
            foreach (DataGridViewColumn col in dgvCitas.Columns)
            {
                bool visible = col.HeaderText == "Mascota" || col.HeaderText == "Adoptante";
                if (col.Visible != visible) col.Visible = visible;
            }
        }

        private void DgvCitas_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvCitas.Columns[e.ColumnIndex].HeaderText != "Mascota") return;

            string nombre = dgvCitas.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString() ?? "";
            MascotaClic?.Invoke(nombre, e.RowIndex);
        }

        // Lee el valor de cualquier columna (visible u oculta) de una fila
        public string ValorFila(int fila, string encabezado)
        {
            foreach (DataGridViewColumn col in dgvCitas.Columns)
                if (col.HeaderText == encabezado)
                    return dgvCitas.Rows[fila].Cells[col.Index].Value?.ToString() ?? "";
            return "";
        }

        public void CargarMascotas(IEnumerable<string> nombres)
        {
            string? seleccionado = cboMascota.SelectedItem?.ToString();
            cboMascota.Items.Clear();
            foreach (string nombre in nombres) cboMascota.Items.Add(nombre);
            if (seleccionado != null && cboMascota.Items.Contains(seleccionado))
                cboMascota.SelectedItem = seleccionado;
            else if (cboMascota.Items.Count > 0)
                cboMascota.SelectedIndex = 0;
        }

        public void CargarAdoptantes(IEnumerable<string> nombres)
        {
            string? seleccionado = cboAdoptante.SelectedItem?.ToString();
            cboAdoptante.Items.Clear();
            foreach (string nombre in nombres) cboAdoptante.Items.Add(nombre);
            if (seleccionado != null && cboAdoptante.Items.Contains(seleccionado))
                cboAdoptante.SelectedItem = seleccionado;
            else if (cboAdoptante.Items.Count > 0)
                cboAdoptante.SelectedIndex = 0;
        }
    }
}
