using System;
using System.Drawing;
using System.Windows.Forms;
using NaricesFriasUI.Forms;

namespace NaricesFriasUI.Controles
{
    public partial class AdoptantesControl : UserControl
    {
        private Bitmap _icoLapiz;
        private Bitmap _icoBasurero;

        public event Action<DataGridViewRow> EditarFilaSolicitado;
        public event Action<DataGridViewRow> EliminarFilaSolicitado;

        public AdoptantesControl()
        {
            InitializeComponent();
        }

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

        private bool EsAdminActivo()
        {
            string rol = MainForm.RolActual ?? "";
            return string.IsNullOrWhiteSpace(rol) || rol.ToLowerInvariant().Contains("admin");
        }

        public void ConfigurarAccionesAdmin(DataGridView grid)
        {
            if (grid == null || !EsAdminActivo()) return;

            if (_icoLapiz == null) _icoLapiz = Controlmedico.CrearIconoLapiz(18);
            if (_icoBasurero == null) _icoBasurero = Controlmedico.CrearIconoBasurero(18);

            if (!grid.Columns.Contains("ColAdminEditar"))
            {
                grid.Columns.Add(new DataGridViewButtonColumn
                {
                    Name = "ColAdminEditar",
                    HeaderText = "Editar",
                    UseColumnTextForButtonValue = false,
                    Width = 65,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                });
            }

            if (!grid.Columns.Contains("ColAdminEliminar"))
            {
                grid.Columns.Add(new DataGridViewButtonColumn
                {
                    Name = "ColAdminEliminar",
                    HeaderText = "Eliminar",
                    UseColumnTextForButtonValue = false,
                    Width = 70,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                });
            }

            grid.CellPainting -= GridAdmin_CellPainting;
            grid.CellPainting += GridAdmin_CellPainting;
            grid.CellClick -= GridAdmin_CellClick;
            grid.CellClick += GridAdmin_CellClick;
        }

        private void GridAdmin_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            DataGridView grid = sender as DataGridView;
            if (grid == null || !EsAdminActivo() || e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string colName = grid.Columns[e.ColumnIndex].Name;
            if (colName == "ColAdminEditar" || colName == "ColAdminEliminar")
            {
                e.PaintBackground(e.CellBounds, true);
                Image icon = colName == "ColAdminEditar" ? _icoLapiz : _icoBasurero;
                if (icon != null)
                {
                    int x = e.CellBounds.Left + (e.CellBounds.Width - icon.Width) / 2;
                    int y = e.CellBounds.Top + (e.CellBounds.Height - icon.Height) / 2;
                    e.Graphics.DrawImage(icon, x, y, icon.Width, icon.Height);
                }
                e.Handled = true;
            }
        }

        private void GridAdmin_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView grid = sender as DataGridView;
            if (grid == null || !EsAdminActivo() || e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string colName = grid.Columns[e.ColumnIndex].Name;
            DataGridViewRow fila = grid.Rows[e.RowIndex];

            if (colName == "ColAdminEditar")
            {
                EditarFilaSolicitado?.Invoke(fila);
            }
            else if (colName == "ColAdminEliminar")
            {
                EliminarFilaSolicitado?.Invoke(fila);
            }
        }
    }
}