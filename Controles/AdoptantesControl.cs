using System;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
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

        private Label _lblErrNombre;
        private Label _lblErrDocumento;
        private Label _lblErrTelefono;
        private Label _lblErrCorreo;
        private Label _lblModoEdicion;

        public AdoptantesControl()
        {
            InitializeComponent();
            ConfigurarMejoras();
        }

        // ---------- Reglas de validación (también las usa MainForm al guardar) ----------

        public static bool EsSoloNumeros(string texto)
        {
            return !string.IsNullOrWhiteSpace(texto) && Regex.IsMatch(texto.Trim(), @"^[0-9]+$");
        }

        /// <summary>Números y, opcionalmente, 2 letras al final (ej.: 7894561 CB).</summary>
        public static bool EsCarnetValido(string texto)
        {
            return !string.IsNullOrWhiteSpace(texto) && Regex.IsMatch(texto.Trim(), @"^[0-9]+( ?[A-Za-z]{2})?$");
        }

        /// <summary>8 dígitos y empieza con 6 o 7.</summary>
        public static bool EsTelefonoValido(string texto)
        {
            return !string.IsNullOrWhiteSpace(texto) && Regex.IsMatch(texto.Trim(), @"^[67][0-9]{7}$");
        }

        public static bool EsCorreoValido(string texto)
        {
            return !string.IsNullOrWhiteSpace(texto) && Regex.IsMatch(texto.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$");
        }

        // ---------- Mejoras visuales y validación en pantalla ----------

        private void ConfigurarMejoras()
        {
            // Mensaje de ayuda en Buscar
            txtBuscar.PlaceholderText = "Ingrese el nombre, carnet o teléfono del adoptante...";

            // Asteriscos rojos en campos obligatorios
            AgregarAsterisco(lblNombre);
            AgregarAsterisco(lblDocumento);
            AgregarAsterisco(lblTelefono);
            AgregarAsterisco(lblCorreo);

            Controls.Add(new Label
            {
                Text = "* Campos obligatorios",
                AutoSize = true,
                ForeColor = Color.Firebrick,
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                Location = new Point(380, 301)
            });

            // Etiquetas de error (rojas, debajo de cada campo)
            _lblErrNombre = CrearEtiquetaError(txtNombre, "Solo se permiten letras.");
            _lblErrDocumento = CrearEtiquetaError(txtDocumento, "Solo números y 2 letras al final (ej.: CB).");
            _lblErrTelefono = CrearEtiquetaError(txtTelefono, "Debe empezar con 6 o 7.");
            _lblErrCorreo = CrearEtiquetaError(txtCorreo, "Correo no válido (ej.: nombre@gmail.com).");

            // Nombre: solo letras
            txtNombre.KeyPress += Nombre_KeyPress;
            txtNombre.TextChanged += (s, e) =>
                _lblErrNombre.Visible = txtNombre.Text.Length > 0 && !MascotasControl.EsSoloLetras(txtNombre.Text);

            // Carnet: números y, al final, 2 letras opcionales (ej.: 7894561 CB)
            txtDocumento.CharacterCasing = CharacterCasing.Upper;
            txtDocumento.KeyPress += Documento_KeyPress;
            txtDocumento.TextChanged += (s, e) =>
            {
                // Mientras se escribe se acepta un carnet "a medias" (ej.: "7894561 C")
                bool aMedias = Regex.IsMatch(txtDocumento.Text, @"^[0-9]*( ?[A-Za-z]{0,2})?$");
                _lblErrDocumento.Visible = txtDocumento.Text.Length > 0 && !aMedias;
            };

            // Teléfono: solo números, 8 dígitos, empieza con 6 o 7
            txtTelefono.MaxLength = 8;
            txtTelefono.KeyPress += Telefono_KeyPress;
            txtTelefono.TextChanged += (s, e) =>
            {
                string t = txtTelefono.Text;
                if (t.Length == 0) { _lblErrTelefono.Visible = false; return; }
                if (!EsSoloNumeros(t)) MostrarError(_lblErrTelefono, "Solo se permiten números.");
                else if (t[0] != '6' && t[0] != '7') MostrarError(_lblErrTelefono, "Debe empezar con 6 o 7.");
                else _lblErrTelefono.Visible = false;
            };

            // Correo: se revisa al salir del campo
            txtCorreo.Leave += (s, e) =>
                _lblErrCorreo.Visible = txtCorreo.Text.Trim().Length > 0 && !EsCorreoValido(txtCorreo.Text);
            txtCorreo.TextChanged += (s, e) =>
            {
                if (_lblErrCorreo.Visible && EsCorreoValido(txtCorreo.Text)) _lblErrCorreo.Visible = false;
            };

            // Indicador de modo edición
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

        private Label CrearEtiquetaError(TextBox caja, string mensaje)
        {
            Label error = new Label
            {
                Text = mensaje,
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

        private void MostrarError(Label etiqueta, string mensaje)
        {
            etiqueta.Text = mensaje;
            etiqueta.Visible = true;
        }

        private void Nombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar) || char.IsLetter(e.KeyChar) || e.KeyChar == ' ') return;
            e.Handled = true;
            _lblErrNombre.Visible = true;
            System.Media.SystemSounds.Beep.Play();
        }

        private void Documento_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;

            string texto = txtDocumento.Text;
            bool hayNumeros = texto.Any(c => c >= '0' && c <= '9');
            int letras = texto.Count(c => (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z'));
            bool permitido;

            if (e.KeyChar >= '0' && e.KeyChar <= '9')
                permitido = letras == 0;                                    // números solo antes de las letras
            else if (e.KeyChar == ' ')
                permitido = hayNumeros && letras == 0 && !texto.Contains(' ');
            else if ((e.KeyChar >= 'A' && e.KeyChar <= 'Z') || (e.KeyChar >= 'a' && e.KeyChar <= 'z'))
                permitido = hayNumeros && letras < 2;                       // máximo 2 letras, después de los números
            else
                permitido = false;

            if (!permitido)
            {
                e.Handled = true;
                _lblErrDocumento.Visible = true;
                System.Media.SystemSounds.Beep.Play();
            }
        }

        private void Telefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;

            if (e.KeyChar < '0' || e.KeyChar > '9')
            {
                e.Handled = true;
                MostrarError(_lblErrTelefono, "Solo se permiten números.");
                System.Media.SystemSounds.Beep.Play();
                return;
            }

            // El primer dígito debe ser 6 o 7
            if (txtTelefono.SelectionStart == 0 && e.KeyChar != '6' && e.KeyChar != '7')
            {
                e.Handled = true;
                MostrarError(_lblErrTelefono, "Debe empezar con 6 o 7.");
                System.Media.SystemSounds.Beep.Play();
                return;
            }

            // Máximo 8 dígitos
            if (txtTelefono.Text.Length >= 8 && txtTelefono.SelectionLength == 0)
            {
                e.Handled = true;
                MostrarError(_lblErrTelefono, "El teléfono tiene 8 dígitos.");
                System.Media.SystemSounds.Beep.Play();
            }
        }

        // ---------- Modo edición (botón Editar) ----------

        public void EntrarModoEdicion(string nombre)
        {
            btnGuardar.Text = "Actualizar";
            _lblModoEdicion.Text = "Editando: " + nombre;
            _lblModoEdicion.Visible = true;
            OcultarErrores();
            txtNombre.Focus();
            txtNombre.SelectAll();
        }

        public void SalirModoEdicion()
        {
            if (btnGuardar == null) return;
            btnGuardar.Text = "Guardar";
            _lblModoEdicion.Visible = false;
            OcultarErrores();
        }

        private void OcultarErrores()
        {
            _lblErrNombre.Visible = false;
            _lblErrDocumento.Visible = false;
            _lblErrTelefono.Visible = false;
            _lblErrCorreo.Visible = false;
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