using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using NaricesFriasUI.Controles;
using NaricesFriasUI.Controles.Datos;

namespace NaricesFriasUI.Forms
{
    /// <summary>
    /// Ventana para añadir un donante (datos personales) y lo que está donando.
    /// </summary>
    public class FormDonante : Form
    {
        private readonly DonacionesDatos _datos = new DonacionesDatos();
        private readonly string _usuario;
        private readonly DonacionRegistro _existente;   // null = donación nueva; con valor = se está editando

        private Label _lblTitulo;
        private Label _lblNota;

        private TextBox txtNombre;
        private TextBox txtCarnet;
        private TextBox txtTelefono;
        private TextBox txtDireccion;
        private TextBox txtDetalle;
        private ComboBox cboTipo;
        private DateTimePicker dtpFecha;
        private NumericUpDown numMonto;
        private Label errNombre;
        private Label errCarnet;
        private Label errTelefono;
        private Button btnGuardar;
        private Button btnCancelar;

        public FormDonante(string usuario, DonacionRegistro existente = null)
        {
            _usuario = usuario;
            _existente = existente;
            ConstruirInterfaz();
            ConfigurarValidaciones();
            if (_existente != null) CargarDatosExistentes();
        }

        // ---------- Construcción de la ventana ----------

        private void ConstruirInterfaz()
        {
            Text = "Añadir donante";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Color.FromArgb(253, 232, 215);
            Font = new Font("Segoe UI", 9F);
            ClientSize = new Size(556, 508);

            _lblTitulo = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 42, 56),
                Location = new Point(16, 12),
                Text = "Añadir donante"
            };
            Controls.Add(_lblTitulo);

            Panel panel = new Panel
            {
                BackColor = Color.FromArgb(255, 253, 251),
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(16, 56),
                Size = new Size(524, 384)
            };
            Controls.Add(panel);

            // ----- Datos personales -----
            CrearTitulo(panel, "DATOS PERSONALES", 10);

            CrearEtiqueta(panel, "Nombre completo", 16, 34, true);
            txtNombre = CrearCaja(panel, 16, 53, 230);
            txtNombre.MaxLength = 150;
            errNombre = CrearError(panel, txtNombre, "Solo letras (se permite el punto: S.R.L.).");

            CrearEtiqueta(panel, "Carnet de identidad", 262, 34, true);
            txtCarnet = CrearCaja(panel, 262, 53, 230);
            txtCarnet.MaxLength = 20;
            txtCarnet.CharacterCasing = CharacterCasing.Upper;
            errCarnet = CrearError(panel, txtCarnet, "Solo números y 2 letras al final (ej.: CB).");

            CrearEtiqueta(panel, "Teléfono", 16, 100, true);
            txtTelefono = CrearCaja(panel, 16, 119, 230);
            txtTelefono.MaxLength = 8;
            errTelefono = CrearError(panel, txtTelefono, "Debe empezar con 6 o 7.");

            CrearEtiqueta(panel, "Dirección", 262, 100, false);
            txtDireccion = CrearCaja(panel, 262, 119, 230);
            txtDireccion.MaxLength = 150;

            // ----- Donación -----
            CrearTitulo(panel, "DONACIÓN", 172);

            CrearEtiqueta(panel, "Tipo de donación", 16, 196, true);
            cboTipo = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9F),
                Location = new Point(16, 215),
                Size = new Size(230, 23)
            };
            cboTipo.Items.AddRange(DonacionesDatos.TiposDonacion);
            panel.Controls.Add(cboTipo);

            CrearEtiqueta(panel, "Fecha de la donación", 262, 196, true);
            dtpFecha = new DateTimePicker
            {
                Font = new Font("Segoe UI", 9F),
                Format = DateTimePickerFormat.Short,
                Location = new Point(262, 215),
                MaxDate = DateTime.Today,
                Size = new Size(230, 23),
                Value = DateTime.Today
            };
            panel.Controls.Add(dtpFecha);

            CrearEtiqueta(panel, "Detalle (qué dona y cuánto)", 16, 248, true);
            txtDetalle = CrearCaja(panel, 16, 267, 476);
            txtDetalle.MaxLength = 150;
            txtDetalle.PlaceholderText = "Ej.: 10 bolsas de 20 kg de alimento para perro";

            CrearEtiqueta(panel, "Monto (Bs)", 16, 300, false);
            numMonto = new NumericUpDown
            {
                DecimalPlaces = 2,
                Enabled = false,
                Font = new Font("Segoe UI", 9F),
                Location = new Point(16, 319),
                Maximum = 1000000,
                Minimum = 0,
                Size = new Size(230, 23)
            };
            panel.Controls.Add(numMonto);

            panel.Controls.Add(new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Italic),
                ForeColor = Color.FromArgb(90, 101, 114),
                Location = new Point(262, 323),
                Text = "Solo para donaciones en dinero."
            });

            _lblNota = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = Color.Firebrick,
                Location = new Point(16, 356),
                Text = "* Campos obligatorios"
            };
            panel.Controls.Add(_lblNota);

            // ----- Botones -----
            btnGuardar = new Button
            {
                BackColor = Color.FromArgb(250, 87, 0),
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(300, 456),
                Size = new Size(120, 36),
                Text = "Guardar",
                UseVisualStyleBackColor = false
            };
            btnGuardar.FlatAppearance.BorderSize = 0;

            btnCancelar = new Button
            {
                BackColor = Color.FromArgb(246, 210, 184),
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.Cancel,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 42, 56),
                Location = new Point(426, 456),
                Size = new Size(114, 36),
                Text = "Cancelar",
                UseVisualStyleBackColor = false
            };
            btnCancelar.FlatAppearance.BorderSize = 0;

            Controls.Add(btnGuardar);
            Controls.Add(btnCancelar);
            AcceptButton = btnGuardar;
            CancelButton = btnCancelar;
        }

        private static void CrearTitulo(Control padre, string texto, int y)
        {
            padre.Controls.Add(new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 58, 95),
                Location = new Point(16, y),
                Text = texto
            });
        }

        private static Label CrearEtiqueta(Control padre, string texto, int x, int y, bool obligatorio)
        {
            Label etiqueta = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(30, 42, 56),
                Location = new Point(x, y),
                Text = texto
            };
            padre.Controls.Add(etiqueta);

            if (obligatorio)
            {
                Label asterisco = new Label
                {
                    AutoSize = true,
                    BackColor = Color.Transparent,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    ForeColor = Color.Red,
                    Location = new Point(x + etiqueta.PreferredWidth - 4, y),
                    Text = "*"
                };
                padre.Controls.Add(asterisco);
                asterisco.BringToFront();
            }

            return etiqueta;
        }

        private static TextBox CrearCaja(Control padre, int x, int y, int ancho)
        {
            TextBox caja = new TextBox
            {
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9F),
                Location = new Point(x, y),
                Size = new Size(ancho, 23)
            };
            padre.Controls.Add(caja);
            return caja;
        }

        private static Label CrearError(Control padre, TextBox caja, string mensaje)
        {
            Label error = new Label
            {
                AutoSize = true,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.Red,
                Location = new Point(caja.Left, caja.Bottom + 1),
                Text = mensaje,
                Visible = false
            };
            padre.Controls.Add(error);
            error.BringToFront();
            return error;
        }

        // ---------- Validaciones en pantalla ----------

        private static bool NombreValido(string texto)
        {
            return !string.IsNullOrWhiteSpace(texto) && Regex.IsMatch(texto.Trim(), @"^[\p{L}][\p{L} .]*$");
        }

        private bool EsDinero()
        {
            return string.Equals(cboTipo.SelectedItem as string, "Dinero", StringComparison.OrdinalIgnoreCase);
        }

        private void ConfigurarValidaciones()
        {
            // Monto: solo se activa cuando el tipo es "Dinero"
            cboTipo.SelectedIndexChanged += (s, e) =>
            {
                bool dinero = EsDinero();
                numMonto.Enabled = dinero;
                if (!dinero) numMonto.Value = 0;
            };

            // Nombre: solo letras (y punto para siglas)
            txtNombre.KeyPress += (s, e) =>
            {
                if (char.IsControl(e.KeyChar) || char.IsLetter(e.KeyChar) || e.KeyChar == ' ' || e.KeyChar == '.') return;
                e.Handled = true;
                errNombre.Visible = true;
                System.Media.SystemSounds.Beep.Play();
            };
            txtNombre.TextChanged += (s, e) =>
                errNombre.Visible = txtNombre.Text.Length > 0 && !NombreValido(txtNombre.Text);

            // Carnet: números y, al final, 2 letras opcionales
            txtCarnet.KeyPress += (s, e) =>
            {
                if (char.IsControl(e.KeyChar)) return;

                string texto = txtCarnet.Text;
                bool hayNumeros = false;
                int letras = 0;
                foreach (char c in texto)
                {
                    if (c >= '0' && c <= '9') hayNumeros = true;
                    else if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z')) letras++;
                }

                bool permitido;
                if (e.KeyChar >= '0' && e.KeyChar <= '9') permitido = letras == 0;
                else if (e.KeyChar == ' ') permitido = hayNumeros && letras == 0 && !texto.Contains(' ');
                else if ((e.KeyChar >= 'A' && e.KeyChar <= 'Z') || (e.KeyChar >= 'a' && e.KeyChar <= 'z')) permitido = hayNumeros && letras < 2;
                else permitido = false;

                if (!permitido)
                {
                    e.Handled = true;
                    errCarnet.Visible = true;
                    System.Media.SystemSounds.Beep.Play();
                }
            };
            txtCarnet.TextChanged += (s, e) =>
            {
                bool aMedias = Regex.IsMatch(txtCarnet.Text, @"^[0-9]*( ?[A-Za-z]{0,2})?$");
                errCarnet.Visible = txtCarnet.Text.Length > 0 && !aMedias;
            };

            // Teléfono: 8 números, empieza con 6 o 7
            txtTelefono.KeyPress += (s, e) =>
            {
                if (char.IsControl(e.KeyChar)) return;

                if (e.KeyChar < '0' || e.KeyChar > '9')
                {
                    e.Handled = true;
                    MostrarErrorTelefono("Solo se permiten números.");
                }
                else if (txtTelefono.SelectionStart == 0 && e.KeyChar != '6' && e.KeyChar != '7')
                {
                    e.Handled = true;
                    MostrarErrorTelefono("Debe empezar con 6 o 7.");
                }
                else if (txtTelefono.Text.Length >= 8 && txtTelefono.SelectionLength == 0)
                {
                    e.Handled = true;
                    MostrarErrorTelefono("El teléfono tiene 8 dígitos.");
                }
            };
            txtTelefono.TextChanged += (s, e) =>
            {
                string t = txtTelefono.Text;
                if (t.Length == 0) { errTelefono.Visible = false; return; }
                if (!AdoptantesControl.EsSoloNumeros(t)) MostrarErrorTelefono("Solo se permiten números.");
                else if (t[0] != '6' && t[0] != '7') MostrarErrorTelefono("Debe empezar con 6 o 7.");
                else errTelefono.Visible = false;
            };

            btnGuardar.Click += (s, e) => Guardar();
        }

        private void MostrarErrorTelefono(string mensaje)
        {
            errTelefono.Text = mensaje;
            errTelefono.Visible = true;
            System.Media.SystemSounds.Beep.Play();
        }

        // ---------- Modo edición: llena el formulario con los datos de la fila elegida ----------

        private void CargarDatosExistentes()
        {
            Text = "Editar donante";
            _lblTitulo.Text = "Editar donante";
            _lblNota.Text = "* Campos obligatorios. Los datos del donante cambian en todas sus donaciones.";

            txtNombre.Text = _existente.NombreDonante;
            txtCarnet.Text = _existente.Carnet;
            txtTelefono.Text = _existente.Telefono;
            txtDireccion.Text = _existente.Direccion;

            cboTipo.SelectedIndex = cboTipo.Items.IndexOf(_existente.Tipo);   // -1 si el tipo no está en la lista
            txtDetalle.Text = _existente.Detalle;
            if (EsDinero()) numMonto.Value = Math.Min(numMonto.Maximum, _existente.Monto);

            if (_existente.Fecha.HasValue)
            {
                DateTime fecha = _existente.Fecha.Value.Date;
                dtpFecha.Value = fecha > dtpFecha.MaxDate ? dtpFecha.MaxDate : fecha;
            }
        }

        // ---------- Guardar ----------

        private void Aviso(string mensaje, Control campo)
        {
            MessageBox.Show(this, mensaje, "Narices Frías", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            campo.Focus();
        }

        private void Guardar()
        {
            string nombre = txtNombre.Text.Trim();
            string carnet = txtCarnet.Text.Trim();
            string telefono = txtTelefono.Text.Trim();
            string detalle = txtDetalle.Text.Trim();
            string tipo = (cboTipo.SelectedItem as string) ?? "";

            if (nombre == "") { Aviso("Escribe el nombre del donante (campo obligatorio).", txtNombre); return; }
            if (!NombreValido(nombre)) { Aviso("El nombre solo puede contener letras.", txtNombre); return; }

            if (carnet == "") { Aviso("Escribe el carnet de identidad (campo obligatorio).", txtCarnet); return; }
            if (!AdoptantesControl.EsCarnetValido(carnet)) { Aviso("El carnet debe tener números y, al final, 2 letras opcionales. Ejemplo: 7894561 CB", txtCarnet); return; }

            if (telefono == "") { Aviso("Escribe el teléfono (campo obligatorio).", txtTelefono); return; }
            if (!AdoptantesControl.EsTelefonoValido(telefono)) { Aviso("El teléfono debe tener 8 números y empezar con 6 o 7.", txtTelefono); return; }

            if (tipo == "") { Aviso("Selecciona el tipo de donación (campo obligatorio).", cboTipo); return; }
            if (detalle == "") { Aviso("Escribe el detalle de lo que dona (campo obligatorio).", txtDetalle); return; }
            if (EsDinero() && numMonto.Value <= 0) { Aviso("Escribe el monto donado en Bs.", numMonto); return; }

            try
            {
                Donante donante = new Donante
                {
                    Id = _existente != null ? _existente.IdDonante : 0,
                    Nombre = nombre,
                    Carnet = DonacionesDatos.NormalizarCarnet(carnet),
                    Telefono = telefono,
                    Direccion = txtDireccion.Text.Trim()
                };

                if (_existente == null)
                {
                    _datos.GuardarDonacion(donante, tipo, detalle, numMonto.Value, dtpFecha.Value.Date, _usuario);
                    MessageBox.Show(this, "Donante y donación registrados correctamente.", "Narices Frías", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _datos.ActualizarDonacion(_existente.Id, donante, tipo, detalle, numMonto.Value, dtpFecha.Value.Date);
                    MessageBox.Show(this, "Donación actualizada correctamente.", "Narices Frías", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Error al guardar la donación: " + ex.Message, "Narices Frías", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}