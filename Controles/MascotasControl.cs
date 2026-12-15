
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using NaricesFriasUI.Forms;
 
namespace NaricesFriasUI.Controles
{
    public partial class MascotasControl : UserControl
    {
        private Bitmap _icoLapiz;
        private Bitmap _icoBasurero;

        public event Action<DataGridViewRow> EditarFilaSolicitado;
        public event Action<DataGridViewRow> EliminarFilaSolicitado;

        private Label _lblErrorNombre;
        private Label _lblErrorRaza;
        private Label _lblModoEdicion;

        public MascotasControl()
        {
            InitializeComponent();
            ConfigurarMejoras();
        }

        // ---------- Validación y mejoras visuales ----------

        /// <summary>True si el texto tiene solo letras (con tildes y ñ) y espacios.</summary>
        public static bool EsSoloLetras(string texto)
        {
            return !string.IsNullOrWhiteSpace(texto) && Regex.IsMatch(texto.Trim(), @"^[\p{L} ]+$");
        }

        private void ConfigurarMejoras()
        {
            // 1) Mensaje de ayuda dentro del campo Buscar
            txtBuscar.PlaceholderText = "Escribe el nombre, la especie o la raza de la mascota...";

            // 2) Asteriscos rojos en los campos obligatorios
            AgregarAsterisco(lblNombreMascota);
            AgregarAsterisco(lblEspecie);
            AgregarAsterisco(lblRaza);
            AgregarAsterisco(lblEdad);

            Label nota = new Label
            {
                Text = "* Campos obligatorios",
                AutoSize = true,
                ForeColor = Color.Firebrick,
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                Location = new Point(380, 301)
            };
            Controls.Add(nota);

            // 3) Solo letras en Nombre y Raza
            _lblErrorNombre = CrearEtiquetaError(txtNombreMascota);
            _lblErrorRaza = CrearEtiquetaError(txtRaza);

            txtNombreMascota.KeyPress += SoloLetras_KeyPress;
            txtRaza.KeyPress += SoloLetras_KeyPress;
            txtNombreMascota.TextChanged += SoloLetras_TextChanged;
            txtRaza.TextChanged += SoloLetras_TextChanged;

            // 4) Indicador de "modo edición"
            _lblModoEdicion = new Label
            {
                AutoSize = true,
                Visible = false,
                ForeColor = Color.FromArgb(255, 87, 0),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(90, 335)
            };
            Controls.Add(_lblModoEdicion);
        }

        private void AgregarAsterisco(Label etiqueta)
        {
            Label asterisco = new Label
            {
                Text = "*",
                AutoSize = true,
                ForeColor = Color.Red,
                BackColor = Color.Transparent,
                Font = new Font(etiqueta.Font, FontStyle.Bold),
                Location = new Point(etiqueta.Left + etiqueta.PreferredWidth - 4, etiqueta.Top)
            };
            etiqueta.Parent.Controls.Add(asterisco);
            asterisco.BringToFront();
        }

        private Label CrearEtiquetaError(TextBox caja)
        {
            Label error = new Label
            {
                Text = "Solo se permiten letras.",
                AutoSize = true,
                Visible = false,
                ForeColor = Color.Red,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 8F),
                Location = new Point(caja.Left, caja.Bottom + 1)
            };
            caja.Parent.Controls.Add(error);
            error.BringToFront();
            return error;
        }

        private Label ErrorDe(TextBox caja)
        {
            return caja == txtNombreMascota ? _lblErrorNombre : _lblErrorRaza;
        }

        private void SoloLetras_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar) || char.IsLetter(e.KeyChar) || e.KeyChar == ' ') return;

            // Número o símbolo: se bloquea y se muestra el mensaje
            e.Handled = true;
            ErrorDe((TextBox)sender).Visible = true;
            System.Media.SystemSounds.Beep.Play();
        }

        private void SoloLetras_TextChanged(object sender, EventArgs e)
        {
            TextBox caja = (TextBox)sender;
            // Cubre también el caso de pegar texto con números
            bool invalido = caja.Text.Length > 0 && !EsSoloLetras(caja.Text);
            ErrorDe(caja).Visible = invalido;
        }

        // ---------- Modo edición (botón Editar) ----------

        public void EntrarModoEdicion(string nombre)
        {
            btnGuardar.Text = "Actualizar";
            _lblModoEdicion.Text = "Editando: " + nombre;
            _lblModoEdicion.Visible = true;
            _lblErrorNombre.Visible = false;
            _lblErrorRaza.Visible = false;
            txtNombreMascota.Focus();
            txtNombreMascota.SelectAll();
        }

        public void SalirModoEdicion()
        {
            if (btnGuardar == null) return;
            btnGuardar.Text = "Guardar";
            _lblModoEdicion.Visible = false;
            _lblErrorNombre.Visible = false;
            _lblErrorRaza.Visible = false;
        }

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