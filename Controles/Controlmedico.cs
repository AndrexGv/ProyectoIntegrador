using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using NaricesFriasUI.Controles.Datos;
using NaricesFriasUI.Forms;

namespace NaricesFriasUI.Controles
{
    public partial class Controlmedico : Form
    {
        private readonly ControlMedicoCalculo _calculo = new ControlMedicoCalculo();
        private readonly RefugioDatos _refugioDatos = new RefugioDatos();
        private readonly Color _colorNormal = Color.FromArgb(31, 58, 95);
        private readonly Color _colorRojo = Color.FromArgb(198, 40, 40);

        public Controlmedico()
        {
            InitializeComponent();

            this.Activated += Controlmedico_Activated;
            btnActualizar.Click += btnActualizar_Click;
            btnRegistrarAtencion.Click += btnRegistrarAtencion_Click;
            btnVerMedicinas.Click += btnVerMedicinas_Click;
            btnVerHistorial.Click += btnVerHistorial_Click;
        }

        internal static bool EsAdministradorActual()
        {
            try
            {
                foreach (Assembly asm in AppDomain.CurrentDomain.GetAssemblies())
                {
                    if (!asm.GetName().Name!.StartsWith("NaricesFriasUI", StringComparison.OrdinalIgnoreCase))
                        continue;

                    foreach (Type t in asm.GetTypes())
                    {
                        foreach (string propName in new[] { "RolActual", "RolUsuario", "Rol", "TipoUsuario", "Perfil" })
                        {
                            PropertyInfo? prop = t.GetProperty(propName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                            if (prop != null)
                            {
                                object? val = prop.GetValue(null);
                                if (val != null && val.ToString()!.ToLowerInvariant().Contains("admin"))
                                    return true;
                            }

                            FieldInfo? field = t.GetField(propName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                            if (field != null)
                            {
                                object? val = field.GetValue(null);
                                if (val != null && val.ToString()!.ToLowerInvariant().Contains("admin"))
                                    return true;
                            }
                        }

                        PropertyInfo? boolProp = t.GetProperty("EsAdmin", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                        if (boolProp != null && boolProp.PropertyType == typeof(bool) && (bool)boolProp.GetValue(null)!)
                            return true;
                    }
                }
            }
            catch
            {
            }

            return true;
        }

        internal static Bitmap CrearIconoLapiz(int size = 18)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (Pen lapizPen = new Pen(Color.FromArgb(31, 58, 95), 2f))
                {
                    g.DrawLine(lapizPen, 4, size - 4, size - 5, 4);
                    g.DrawLine(lapizPen, size - 7, 2, size - 3, 6);
                }

                using (SolidBrush punta = new SolidBrush(Color.FromArgb(230, 81, 0)))
                {
                    Point[] tri =
                    {
                        new Point(3, size - 3),
                        new Point(7, size - 4),
                        new Point(4, size - 7)
                    };
                    g.FillPolygon(punta, tri);
                }
            }
            return bmp;
        }

        internal static Bitmap CrearIconoBasurero(int size = 18)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (Pen rojoPen = new Pen(Color.FromArgb(198, 40, 40), 2f))
                {
                    g.DrawLine(rojoPen, 3, 5, size - 3, 5);
                    g.DrawLine(rojoPen, 7, 3, size - 7, 3);
                    g.DrawRectangle(rojoPen, 5, 5, size - 10, size - 8);
                    g.DrawLine(rojoPen, 8, 8, 8, size - 5);
                    g.DrawLine(rojoPen, size - 8, 8, size - 8, size - 5);
                }
            }
            return bmp;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void Controlmedico_Load(object sender, EventArgs e)
        {
            ActualizarVista();
        }

        private void Controlmedico_Activated(object sender, EventArgs e)
        {
            ActualizarVista();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            ActualizarVista();
        }

        public void ActualizarVista()
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                ResumenMedicoCalculado datos = _calculo.Calcular();

                if (lblResumenSalud != null)
                {
                    string palabraPeluditos = datos.PeluditosEnCuidado == 1 ? "peludito" : "peluditos";
                    lblResumenSalud.Text = datos.PeluditosEnCuidado + " " + palabraPeluditos + " en tratamiento hoy";
                }

                lblEnfermosHoy.Text = datos.PeluditosEnCuidado.ToString();
                lblDetalleCuidado.Text = datos.EnRecuperacion + " en recuperación · " + datos.EnObservacion + " en observación" + datos.NombresCuidadoTexto;

                lblDiasEvaluados.Text = datos.DiasEvaluacion + (datos.DiasEvaluacion == 1 ? " día" : " días");
                lblPromedioConsultas.Text = "Promedio: " + datos.PromedioConsultasDia.ToString("0.0") + " consultas al día";

                lblEstadoGeneral.Text = datos.EstadoGeneral;
                lblDetalleEstado.Text = datos.DetalleEstado;

                if (datos.HayVirusEmergencia)
                {
                    lblEstadoGeneral.ForeColor = _colorRojo;
                    lblDetalleEstado.ForeColor = _colorRojo;
                }
                else
                {
                    lblEstadoGeneral.ForeColor = _colorNormal;
                    lblDetalleEstado.ForeColor = Color.FromArgb(110, 110, 110);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron actualizar los datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnRegistrarAtencion_Click(object sender, EventArgs e)
        {
            try
            {
                using (VentanaAnimalesTratamiento ventana = new VentanaAnimalesTratamiento(_refugioDatos))
                {
                    ventana.ShowDialog(this);
                }
                ActualizarVista();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir animales en tratamiento: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVerMedicinas_Click(object sender, EventArgs e)
        {
            try
            {
                using (VentanaRecetasMedicinas ventana = new VentanaRecetasMedicinas(_refugioDatos))
                {
                    ventana.ShowDialog(this);
                }
                ActualizarVista();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir medicinas y recetas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVerHistorial_Click(object sender, EventArgs e)
        {
            try
            {
                using (VentanaFichaClinicaAnimal ventana = new VentanaFichaClinicaAnimal(_refugioDatos))
                {
                    ventana.ShowDialog(this);
                }
                ActualizarVista();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir la ficha clínica: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    internal class VentanaAnimalesTratamiento : Form
    {
        private readonly RefugioDatos _datos;
        private readonly bool _esAdmin;
        private readonly DataGridView _tabla = new DataGridView();
        private readonly ComboBox _cmbMascota = new ComboBox();
        private readonly ComboBox _cmbEstado = new ComboBox();
        private readonly TextBox _txtMotivo = new TextBox();
        private readonly DateTimePicker _dtpFecha = new DateTimePicker();
        private readonly Button _btnGuardar = new Button();
        private readonly Button _btnCancelarEdicion = new Button();
        private readonly Bitmap _iconoLapiz = Controlmedico.CrearIconoLapiz(18);
        private readonly Bitmap _iconoBasurero = Controlmedico.CrearIconoBasurero(18);

        private int _idCitaEditando = 0;

        public VentanaAnimalesTratamiento(RefugioDatos datos)
        {
            _datos = datos;
            _esAdmin = Controlmedico.EsAdministradorActual();
            Text = "Animales en Tratamiento y Motivo";
            Size = new Size(960, 630);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(253, 236, 224);
            Font = new Font("Segoe UI", 10F);

            ConstruirInterfaz();
            CargarDatos();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _iconoLapiz.Dispose();
                _iconoBasurero.Dispose();
            }
            base.Dispose(disposing);
        }

        private void ConstruirInterfaz()
        {
            Label lblTitulo = new Label
            {
                Text = "Animales en Tratamiento y Motivo",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 58, 95),
                Location = new Point(24, 18),
                AutoSize = true
            };

            Label lblSub = new Label
            {
                Text = "Revisa qué peluditos están en tratamiento, por qué están siendo tratados y registra nueva atención.",
                ForeColor = Color.FromArgb(90, 90, 90),
                Location = new Point(26, 52),
                AutoSize = true
            };

            Panel pnlForm = new Panel
            {
                BackColor = Color.White,
                Location = new Point(24, 86),
                Size = new Size(896, 150)
            };

            Label l1 = new Label { Text = "Peludito:", Location = new Point(16, 16), AutoSize = true };
            _cmbMascota.Location = new Point(16, 40);
            _cmbMascota.Size = new Size(210, 28);
            _cmbMascota.DropDownStyle = ComboBoxStyle.DropDownList;

            Label l2 = new Label { Text = "Estado médico:", Location = new Point(246, 16), AutoSize = true };
            _cmbEstado.Location = new Point(246, 40);
            _cmbEstado.Size = new Size(200, 28);
            _cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbEstado.Items.AddRange(new object[] { "En observación", "En recuperación", "En tratamiento", "En refugio", "Emergencia / Virus" });

            Label l3 = new Label { Text = "Fecha (calendario):", Location = new Point(466, 16), AutoSize = true };
            _dtpFecha.Location = new Point(466, 40);
            _dtpFecha.Size = new Size(160, 28);
            _dtpFecha.ShowUpDown = false;
            _dtpFecha.Format = DateTimePickerFormat.Short;

            Label l4 = new Label { Text = "Por qué está siendo tratado / Motivo:", Location = new Point(16, 80), AutoSize = true };
            _txtMotivo.Location = new Point(16, 104);
            _txtMotivo.Size = new Size(560, 28);

            _btnGuardar.Text = "Guardar atención";
            _btnGuardar.BackColor = Color.FromArgb(230, 81, 0);
            _btnGuardar.ForeColor = Color.White;
            _btnGuardar.FlatStyle = FlatStyle.Flat;
            _btnGuardar.FlatAppearance.BorderSize = 0;
            _btnGuardar.Location = new Point(590, 98);
            _btnGuardar.Size = new Size(180, 36);
            _btnGuardar.Click += BtnGuardar_Click;

            _btnCancelarEdicion.Text = "Cancelar";
            _btnCancelarEdicion.BackColor = Color.FromArgb(220, 220, 220);
            _btnCancelarEdicion.ForeColor = Color.FromArgb(40, 40, 40);
            _btnCancelarEdicion.FlatStyle = FlatStyle.Flat;
            _btnCancelarEdicion.FlatAppearance.BorderSize = 0;
            _btnCancelarEdicion.Location = new Point(780, 98);
            _btnCancelarEdicion.Size = new Size(100, 36);
            _btnCancelarEdicion.Visible = false;
            _btnCancelarEdicion.Click += (s, e) => LimpiarModoEdicion();

            pnlForm.Controls.AddRange(new Control[] { l1, _cmbMascota, l2, _cmbEstado, l3, _dtpFecha, l4, _txtMotivo, _btnGuardar, _btnCancelarEdicion });

            _tabla.Location = new Point(24, 254);
            _tabla.Size = new Size(896, 316);
            _tabla.ReadOnly = true;
            _tabla.AllowUserToAddRows = false;
            _tabla.AutoGenerateColumns = false;
            _tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _tabla.BackgroundColor = Color.White;
            _tabla.RowTemplate.Height = 30;
            _tabla.CellPainting += Tabla_CellPainting;
            _tabla.CellClick += Tabla_CellClick;

            ConfigurarColumnasTabla();

            Controls.AddRange(new Control[] { lblTitulo, lblSub, pnlForm, _tabla });
        }

        private void ConfigurarColumnasTabla()
        {
            _tabla.Columns.Clear();

            _tabla.Columns.Add(new DataGridViewTextBoxColumn { Name = "CitaId", DataPropertyName = "CitaId", Visible = false });
            _tabla.Columns.Add(new DataGridViewTextBoxColumn { Name = "Animal", HeaderText = "Animal", DataPropertyName = "Animal", FillWeight = 18 });
            _tabla.Columns.Add(new DataGridViewTextBoxColumn { Name = "Especie", HeaderText = "Especie", DataPropertyName = "Especie", FillWeight = 14 });
            _tabla.Columns.Add(new DataGridViewTextBoxColumn { Name = "Estado", HeaderText = "Estado", DataPropertyName = "Estado", FillWeight = 18 });
            _tabla.Columns.Add(new DataGridViewTextBoxColumn { Name = "MotivoTratamiento", HeaderText = "MotivoTratamiento", DataPropertyName = "MotivoTratamiento", FillWeight = 34 });
            _tabla.Columns.Add(new DataGridViewTextBoxColumn { Name = "UltimaFecha", HeaderText = "UltimaFecha", DataPropertyName = "UltimaFecha", FillWeight = 16 });

            if (_esAdmin)
            {
                DataGridViewButtonColumn colEditar = new DataGridViewButtonColumn
                {
                    Name = "ColEditar",
                    HeaderText = "Editar",
                    UseColumnTextForButtonValue = false,
                    Width = 65,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                };

                DataGridViewButtonColumn colEliminar = new DataGridViewButtonColumn
                {
                    Name = "ColEliminar",
                    HeaderText = "Eliminar",
                    UseColumnTextForButtonValue = false,
                    Width = 70,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                };

                _tabla.Columns.Add(colEditar);
                _tabla.Columns.Add(colEliminar);
            }
        }

        private void Tabla_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (!_esAdmin || e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string colName = _tabla.Columns[e.ColumnIndex].Name;
            if (colName == "ColEditar" || colName == "ColEliminar")
            {
                e.PaintBackground(e.CellBounds, true);
                Image icon = colName == "ColEditar" ? _iconoLapiz : _iconoBasurero;
                int x = e.CellBounds.Left + (e.CellBounds.Width - icon.Width) / 2;
                int y = e.CellBounds.Top + (e.CellBounds.Height - icon.Height) / 2;
                e.Graphics.DrawImage(icon, x, y, icon.Width, icon.Height);
                e.Handled = true;
            }
        }

        private void Tabla_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (!_esAdmin || e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string colName = _tabla.Columns[e.ColumnIndex].Name;
            object? rawId = _tabla.Rows[e.RowIndex].Cells["CitaId"].Value;
            int citaId = rawId != null && int.TryParse(rawId.ToString(), out int parsedId) ? parsedId : 0;
            string animal = _tabla.Rows[e.RowIndex].Cells["Animal"].Value?.ToString() ?? "";
            string estado = _tabla.Rows[e.RowIndex].Cells["Estado"].Value?.ToString() ?? "En tratamiento";
            string motivo = _tabla.Rows[e.RowIndex].Cells["MotivoTratamiento"].Value?.ToString() ?? "";
            string fechaStr = _tabla.Rows[e.RowIndex].Cells["UltimaFecha"].Value?.ToString() ?? "";

            if (colName == "ColEditar")
            {
                if (_cmbMascota.Items.Contains(animal))
                    _cmbMascota.SelectedItem = animal;

                if (_cmbEstado.Items.Contains(estado))
                    _cmbEstado.SelectedItem = estado;
                else
                    _cmbEstado.SelectedIndex = 0;

                _txtMotivo.Text = motivo;
                if (DateTime.TryParse(fechaStr, out DateTime dt))
                    _dtpFecha.Value = dt;

                _idCitaEditando = citaId;
                _btnGuardar.Text = "Actualizar atención";
                _btnCancelarEdicion.Visible = true;
            }
            else if (colName == "ColEliminar")
            {
                DialogResult res = MessageBox.Show(
                    $"¿Deseas eliminar este registro de '{animal}'?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (res == DialogResult.Yes)
                {
                    try
                    {
                        if (citaId > 0)
                        {
                            _datos.EliminarCita(citaId);
                        }
                        else
                        {
                            Mascota? m = _datos.ObtenerMascotas().FirstOrDefault(x => string.Equals(x.Nombre, animal, StringComparison.OrdinalIgnoreCase));
                            if (m != null)
                            {
                                m.Sexo = "En refugio";
                                _datos.GuardarMascota(m);
                            }
                        }

                        LimpiarModoEdicion();
                        CargarDatos();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("No se pudo eliminar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void LimpiarModoEdicion()
        {
            _idCitaEditando = 0;
            _txtMotivo.Clear();
            _btnGuardar.Text = "Guardar atención";
            _btnCancelarEdicion.Visible = false;
        }

        private void CargarDatos()
        {
            List<Mascota> mascotas = _datos.ObtenerMascotas();
            List<Cita> citas = _datos.ObtenerCitas()
                .OrderByDescending(c => c.FechaHora)
                .ThenByDescending(c => c.Id)
                .ToList();

            string mascotaPrevia = _cmbMascota.SelectedItem?.ToString() ?? "";

            _cmbMascota.DataSource = null;
            _cmbMascota.DataSource = mascotas.Select(m => m.Nombre).Distinct().ToList();
            if (!string.IsNullOrWhiteSpace(mascotaPrevia) && _cmbMascota.Items.Contains(mascotaPrevia))
            {
                _cmbMascota.SelectedItem = mascotaPrevia;
            }

            if (_cmbEstado.Items.Count > 0 && _cmbEstado.SelectedIndex < 0) _cmbEstado.SelectedIndex = 0;

            var filas = mascotas
                .Where(m =>
                {
                    string est = (m.Sexo ?? "").ToLowerInvariant();
                    return est.Contains("trat") || est.Contains("observ") || est.Contains("recuper") || est.Contains("enferm") || est.Contains("virus");
                })
                .Select(m =>
                {
                    var ultimaCita = citas.FirstOrDefault(c => string.Equals(c.Mascota, m.Nombre, StringComparison.OrdinalIgnoreCase));
                    string motivo = !string.IsNullOrWhiteSpace(ultimaCita?.Motivo)
                        ? ultimaCita.Motivo
                        : "En seguimiento médico (" + m.Sexo + ")";
                    string fechaTxt = ultimaCita != null ? ultimaCita.FechaHora.ToString("dd/MM/yyyy") : DateTime.Today.ToString("dd/MM/yyyy");

                    return new
                    {
                        CitaId = ultimaCita?.Id ?? 0,
                        Animal = m.Nombre,
                        Especie = m.Especie,
                        Estado = m.Sexo,
                        MotivoTratamiento = motivo,
                        UltimaFecha = fechaTxt
                    };
                })
                .ToList();

            _tabla.DataSource = null;
            _tabla.DataSource = filas;
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            string nombreAnimal = _cmbMascota.SelectedItem?.ToString() ?? "";
            string estadoElegido = _cmbEstado.SelectedItem?.ToString() ?? "En tratamiento";
            string motivo = _txtMotivo.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombreAnimal))
            {
                MessageBox.Show("Selecciona un peludito.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(motivo))
            {
                MessageBox.Show("Escribe el motivo o razón del tratamiento.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Mascota? mascota = _datos.ObtenerMascotas().FirstOrDefault(m => string.Equals(m.Nombre, nombreAnimal, StringComparison.OrdinalIgnoreCase));
                if (mascota != null)
                {
                    mascota.Sexo = estadoElegido;
                    _datos.GuardarMascota(mascota);
                }

                string adoptante = !string.IsNullOrWhiteSpace(mascota?.Adoptante) && mascota.Adoptante != "Sin adoptante"
                    ? mascota.Adoptante
                    : (_datos.ObtenerAdoptantes().FirstOrDefault()?.Nombre ?? "Refugio Narices Frías");

                if (_idCitaEditando > 0)
                {
                    _datos.ActualizarCita(new Cita
                    {
                        Id = _idCitaEditando,
                        Mascota = nombreAnimal,
                        Adoptante = adoptante,
                        FechaHora = _dtpFecha.Value,
                        Motivo = motivo,
                        Estado = estadoElegido
                    });
                }
                else
                {
                    _datos.GuardarCita(new Cita
                    {
                        Mascota = nombreAnimal,
                        Adoptante = adoptante,
                        FechaHora = _dtpFecha.Value,
                        Motivo = motivo,
                        Estado = estadoElegido
                    });
                }

                LimpiarModoEdicion();
                CargarDatos();
                MessageBox.Show("Atención y motivo guardados.", "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    internal class VentanaRecetasMedicinas : Form
    {
        private readonly RefugioDatos _datos;
        private readonly bool _esAdmin;
        private readonly ComboBox _cmbMascota = new ComboBox();
        private readonly TextBox _txtMedicina = new TextBox();
        private readonly TextBox _txtDosis = new TextBox();
        private readonly DateTimePicker _dtpFecha = new DateTimePicker();
        private readonly DataGridView _tabla = new DataGridView();
        private readonly Button _btnAgregar = new Button();
        private readonly Button _btnCancelarEdicion = new Button();
        private readonly Bitmap _iconoLapiz = Controlmedico.CrearIconoLapiz(18);
        private readonly Bitmap _iconoBasurero = Controlmedico.CrearIconoBasurero(18);

        private int _idRecetaEditando = 0;

        public VentanaRecetasMedicinas(RefugioDatos datos)
        {
            _datos = datos;
            _esAdmin = Controlmedico.EsAdministradorActual();
            Text = "Recetas Médicas y Medicinas por Animal";
            Size = new Size(960, 630);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(253, 236, 224);
            Font = new Font("Segoe UI", 10F);

            ConstruirInterfaz();
            CargarDatos();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _iconoLapiz.Dispose();
                _iconoBasurero.Dispose();
            }
            base.Dispose(disposing);
        }

        private void ConstruirInterfaz()
        {
            Label lblTitulo = new Label
            {
                Text = "Recetas Médicas y Medicinas",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 58, 95),
                Location = new Point(24, 18),
                AutoSize = true
            };

            Label lblSub = new Label
            {
                Text = "Solo se muestran los peluditos con medicina o receta indicada por el veterinario.",
                ForeColor = Color.FromArgb(90, 90, 90),
                Location = new Point(26, 52),
                AutoSize = true
            };

            Panel pnl = new Panel
            {
                BackColor = Color.White,
                Location = new Point(24, 86),
                Size = new Size(896, 150)
            };

            Label l1 = new Label { Text = "Peludito:", Location = new Point(16, 16), AutoSize = true };
            _cmbMascota.Location = new Point(16, 40);
            _cmbMascota.Size = new Size(200, 28);
            _cmbMascota.DropDownStyle = ComboBoxStyle.DropDownList;

            Label l2 = new Label { Text = "Medicina / Receta:", Location = new Point(232, 16), AutoSize = true };
            _txtMedicina.Location = new Point(232, 40);
            _txtMedicina.Size = new Size(230, 28);

            Label l3 = new Label { Text = "Dosis / Indicaciones:", Location = new Point(478, 16), AutoSize = true };
            _txtDosis.Location = new Point(478, 40);
            _txtDosis.Size = new Size(200, 28);

            Label l4 = new Label { Text = "Fecha:", Location = new Point(694, 16), AutoSize = true };
            _dtpFecha.Location = new Point(694, 40);
            _dtpFecha.Size = new Size(140, 28);
            _dtpFecha.ShowUpDown = false;
            _dtpFecha.Format = DateTimePickerFormat.Short;

            _btnAgregar.Text = "Registrar receta / medicina";
            _btnAgregar.BackColor = Color.FromArgb(230, 81, 0);
            _btnAgregar.ForeColor = Color.White;
            _btnAgregar.FlatStyle = FlatStyle.Flat;
            _btnAgregar.FlatAppearance.BorderSize = 0;
            _btnAgregar.Location = new Point(580, 94);
            _btnAgregar.Size = new Size(218, 36);
            _btnAgregar.Click += BtnAgregar_Click;

            _btnCancelarEdicion.Text = "Cancelar";
            _btnCancelarEdicion.BackColor = Color.FromArgb(220, 220, 220);
            _btnCancelarEdicion.ForeColor = Color.FromArgb(40, 40, 40);
            _btnCancelarEdicion.FlatStyle = FlatStyle.Flat;
            _btnCancelarEdicion.FlatAppearance.BorderSize = 0;
            _btnCancelarEdicion.Location = new Point(806, 94);
            _btnCancelarEdicion.Size = new Size(76, 36);
            _btnCancelarEdicion.Visible = false;
            _btnCancelarEdicion.Click += (s, e) => LimpiarModoEdicion();

            pnl.Controls.AddRange(new Control[] { l1, _cmbMascota, l2, _txtMedicina, l3, _txtDosis, l4, _dtpFecha, _btnAgregar, _btnCancelarEdicion });

            _tabla.Location = new Point(24, 254);
            _tabla.Size = new Size(896, 316);
            _tabla.ReadOnly = true;
            _tabla.AllowUserToAddRows = false;
            _tabla.AutoGenerateColumns = false;
            _tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _tabla.BackgroundColor = Color.White;
            _tabla.RowTemplate.Height = 30;
            _tabla.CellPainting += Tabla_CellPainting;
            _tabla.CellClick += Tabla_CellClick;

            ConfigurarColumnasTabla();

            Controls.AddRange(new Control[] { lblTitulo, lblSub, pnl, _tabla });
        }

        private void ConfigurarColumnasTabla()
        {
            _tabla.Columns.Clear();

            _tabla.Columns.Add(new DataGridViewTextBoxColumn { Name = "CitaId", DataPropertyName = "CitaId", Visible = false });
            _tabla.Columns.Add(new DataGridViewTextBoxColumn { Name = "Animal", HeaderText = "Animal", DataPropertyName = "Animal", FillWeight = 18 });
            _tabla.Columns.Add(new DataGridViewTextBoxColumn { Name = "RecetaMedicina", HeaderText = "RecetaMedicina", DataPropertyName = "RecetaMedicina", FillWeight = 46 });
            _tabla.Columns.Add(new DataGridViewTextBoxColumn { Name = "Estado", HeaderText = "Estado", DataPropertyName = "Estado", FillWeight = 18 });
            _tabla.Columns.Add(new DataGridViewTextBoxColumn { Name = "Fecha", HeaderText = "Fecha", DataPropertyName = "Fecha", FillWeight = 18 });

            if (_esAdmin)
            {
                DataGridViewButtonColumn colEditar = new DataGridViewButtonColumn
                {
                    Name = "ColEditar",
                    HeaderText = "Editar",
                    UseColumnTextForButtonValue = false,
                    Width = 65,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                };

                DataGridViewButtonColumn colEliminar = new DataGridViewButtonColumn
                {
                    Name = "ColEliminar",
                    HeaderText = "Eliminar",
                    UseColumnTextForButtonValue = false,
                    Width = 70,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                };

                _tabla.Columns.Add(colEditar);
                _tabla.Columns.Add(colEliminar);
            }
        }

        private void Tabla_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (!_esAdmin || e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string colName = _tabla.Columns[e.ColumnIndex].Name;
            if (colName == "ColEditar" || colName == "ColEliminar")
            {
                e.PaintBackground(e.CellBounds, true);
                Image icon = colName == "ColEditar" ? _iconoLapiz : _iconoBasurero;
                int x = e.CellBounds.Left + (e.CellBounds.Width - icon.Width) / 2;
                int y = e.CellBounds.Top + (e.CellBounds.Height - icon.Height) / 2;
                e.Graphics.DrawImage(icon, x, y, icon.Width, icon.Height);
                e.Handled = true;
            }
        }

        private void Tabla_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (!_esAdmin || e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string colName = _tabla.Columns[e.ColumnIndex].Name;
            object? rawId = _tabla.Rows[e.RowIndex].Cells["CitaId"].Value;
            int citaId = rawId != null && int.TryParse(rawId.ToString(), out int parsedId) ? parsedId : 0;
            string animal = _tabla.Rows[e.RowIndex].Cells["Animal"].Value?.ToString() ?? "";
            string textoReceta = _tabla.Rows[e.RowIndex].Cells["RecetaMedicina"].Value?.ToString() ?? "";
            string fechaStr = _tabla.Rows[e.RowIndex].Cells["Fecha"].Value?.ToString() ?? "";

            if (colName == "ColEditar")
            {
                if (_cmbMascota.Items.Contains(animal))
                    _cmbMascota.SelectedItem = animal;

                string limpio = textoReceta.StartsWith("Receta/Medicina:", StringComparison.OrdinalIgnoreCase)
                    ? textoReceta.Substring("Receta/Medicina:".Length).Trim()
                    : textoReceta;

                int idxParentesis = limpio.IndexOf('(');
                if (idxParentesis > 0 && limpio.EndsWith(")"))
                {
                    _txtMedicina.Text = limpio.Substring(0, idxParentesis).Trim();
                    _txtDosis.Text = limpio.Substring(idxParentesis + 1, limpio.Length - idxParentesis - 2).Trim();
                }
                else
                {
                    _txtMedicina.Text = limpio;
                    _txtDosis.Clear();
                }

                if (DateTime.TryParse(fechaStr, out DateTime dt))
                    _dtpFecha.Value = dt;

                _idRecetaEditando = citaId;
                _btnAgregar.Text = "Actualizar receta";
                _btnCancelarEdicion.Visible = true;
            }
            else if (colName == "ColEliminar")
            {
                DialogResult res = MessageBox.Show(
                    $"¿Deseas eliminar esta receta/medicina de '{animal}'?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (res == DialogResult.Yes && citaId > 0)
                {
                    try
                    {
                        _datos.EliminarCita(citaId);
                        LimpiarModoEdicion();
                        CargarDatos();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("No se pudo eliminar la receta: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void LimpiarModoEdicion()
        {
            _idRecetaEditando = 0;
            _txtMedicina.Clear();
            _txtDosis.Clear();
            _btnAgregar.Text = "Registrar receta / medicina";
            _btnCancelarEdicion.Visible = false;
        }

        private static bool EsRegistroDeMedicina(Cita c)
        {
            if (c == null) return false;
            string estado = (c.Estado ?? "").ToLowerInvariant();
            string motivo = (c.Motivo ?? "").ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(motivo)) return false;
            if (estado.Contains("receta") || estado.Contains("medicina")) return true;
            if (motivo.Contains("receta/medicina:") || motivo.Contains("medicina") || motivo.Contains("receta") ||
                motivo.Contains("dosis") || motivo.Contains("vacuna") || motivo.Contains("jarabe") ||
                motivo.Contains("pastilla") || motivo.Contains("tableta") || motivo.Contains("gota") ||
                motivo.Contains("antibiótico") || motivo.Contains("antibiotico") || motivo.Contains("antiparasitario"))
            {
                return true;
            }

            return false;
        }

        private void CargarDatos()
        {
            List<Mascota> mascotas = _datos.ObtenerMascotas();
            List<Cita> citas = _datos.ObtenerCitas()
                .OrderByDescending(c => c.FechaHora)
                .ThenByDescending(c => c.Id)
                .ToList();

            string mascotaPrevia = _cmbMascota.SelectedItem?.ToString() ?? "";

            _cmbMascota.DataSource = null;
            _cmbMascota.DataSource = mascotas.Select(m => m.Nombre).Distinct().ToList();
            if (!string.IsNullOrWhiteSpace(mascotaPrevia) && _cmbMascota.Items.Contains(mascotaPrevia))
            {
                _cmbMascota.SelectedItem = mascotaPrevia;
            }

            var recetas = citas
                .Where(EsRegistroDeMedicina)
                .Select(c => new
                {
                    CitaId = c.Id,
                    Animal = c.Mascota,
                    RecetaMedicina = c.Motivo,
                    Estado = string.IsNullOrWhiteSpace(c.Estado) ? "Receta activa" : c.Estado,
                    Fecha = c.FechaHora.ToString("dd/MM/yyyy")
                })
                .ToList();

            _tabla.DataSource = null;
            _tabla.DataSource = recetas;
        }

        private void BtnAgregar_Click(object? sender, EventArgs e)
        {
            string animal = _cmbMascota.SelectedItem?.ToString() ?? "";
            string medicina = _txtMedicina.Text.Trim();
            string dosis = _txtDosis.Text.Trim();

            if (string.IsNullOrWhiteSpace(animal) || string.IsNullOrWhiteSpace(medicina))
            {
                MessageBox.Show("Selecciona un peludito y escribe la medicina o receta.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string detalle = string.IsNullOrWhiteSpace(dosis)
                ? "Receta/Medicina: " + medicina
                : "Receta/Medicina: " + medicina + " (" + dosis + ")";

            try
            {
                string adoptante = _datos.ObtenerAdoptantes().FirstOrDefault()?.Nombre ?? "Refugio Narices Frías";

                if (_idRecetaEditando > 0)
                {
                    _datos.ActualizarCita(new Cita
                    {
                        Id = _idRecetaEditando,
                        Mascota = animal,
                        Adoptante = adoptante,
                        FechaHora = _dtpFecha.Value,
                        Motivo = detalle,
                        Estado = "Receta activa"
                    });
                }
                else
                {
                    _datos.GuardarCita(new Cita
                    {
                        Mascota = animal,
                        Adoptante = adoptante,
                        FechaHora = _dtpFecha.Value,
                        Motivo = detalle,
                        Estado = "Receta activa"
                    });
                }

                LimpiarModoEdicion();
                CargarDatos();
                MessageBox.Show("Receta / medicina registrada.", "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar receta: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    internal class VentanaFichaClinicaAnimal : Form
    {
        private readonly RefugioDatos _datos;
        private readonly ComboBox _cmbAnimal = new ComboBox();
        private readonly Label _lblResumenFicha = new Label();
        private readonly DataGridView _tablaHistorial = new DataGridView();

        public VentanaFichaClinicaAnimal(RefugioDatos datos)
        {
            _datos = datos;
            Text = "Ficha Clínica por Animal";
            Size = new Size(940, 640);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(253, 236, 224);
            Font = new Font("Segoe UI", 10F);

            ConstruirInterfaz();
            CargarAnimales();
        }

        private void ConstruirInterfaz()
        {
            Label lblTitulo = new Label
            {
                Text = "Ficha Clínica por Peludito",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 58, 95),
                Location = new Point(24, 18),
                AutoSize = true
            };

            Label lblSel = new Label
            {
                Text = "Elige un peludito para ver su hoja clínica y vacunas:",
                Location = new Point(24, 62),
                AutoSize = true
            };

            _cmbAnimal.Location = new Point(360, 58);
            _cmbAnimal.Size = new Size(250, 28);
            _cmbAnimal.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbAnimal.SelectedIndexChanged += (s, e) => MostrarFichaSeleccionada();

            Panel pnlFicha = new Panel
            {
                BackColor = Color.White,
                Location = new Point(24, 100),
                Size = new Size(876, 86)
            };

            _lblResumenFicha.Location = new Point(16, 14);
            _lblResumenFicha.Size = new Size(840, 58);
            _lblResumenFicha.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            _lblResumenFicha.ForeColor = Color.FromArgb(31, 58, 95);
            pnlFicha.Controls.Add(_lblResumenFicha);

            _tablaHistorial.Location = new Point(24, 200);
            _tablaHistorial.Size = new Size(876, 380);
            _tablaHistorial.ReadOnly = true;
            _tablaHistorial.AllowUserToAddRows = false;
            _tablaHistorial.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _tablaHistorial.BackgroundColor = Color.White;

            Controls.AddRange(new Control[] { lblTitulo, lblSel, _cmbAnimal, pnlFicha, _tablaHistorial });
        }

        private void CargarAnimales()
        {
            List<Mascota> mascotas = _datos.ObtenerMascotas();
            List<string> nombres = mascotas.Select(m => m.Nombre).Where(n => !string.IsNullOrWhiteSpace(n)).Distinct().ToList();

            _cmbAnimal.DataSource = null;
            _cmbAnimal.DataSource = nombres;
            if (nombres.Count > 0)
            {
                _cmbAnimal.SelectedIndex = 0;
                MostrarFichaSeleccionada();
            }
        }

        private void MostrarFichaSeleccionada()
        {
            string nombre = _cmbAnimal.SelectedItem?.ToString() ?? "";
            if (string.IsNullOrWhiteSpace(nombre)) return;

            Mascota? mascota = _datos.ObtenerMascotas().FirstOrDefault(m => string.Equals(m.Nombre, nombre, StringComparison.OrdinalIgnoreCase));
            List<Cita> registros = _datos.ObtenerCitas()
                .Where(c => string.Equals(c.Mascota, nombre, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(c => c.FechaHora)
                .ThenByDescending(c => c.Id)
                .ToList();

            string especie = mascota?.Especie ?? "-";
            string raza = mascota?.Raza ?? "-";
            string edad = mascota != null ? mascota.Edad + " años" : "-";
            string estado = mascota?.Sexo ?? "-";

            _lblResumenFicha.Text = $"Peludito: {nombre}   |   Especie: {especie} ({raza})   |   Edad: {edad}   |   Estado: {estado}\nTotal de registros clínicos / vacunas / controles: {registros.Count}";

            var hoja = registros.Select(r => new
            {
                Fecha = r.FechaHora.ToString("dd/MM/yyyy"),
                RegistroClinicoVacunaAtencion = r.Motivo,
                Estado = r.Estado,
                Responsable = r.Adoptante
            }).ToList();

            _tablaHistorial.DataSource = null;
            _tablaHistorial.DataSource = hoja;
        }
    }
}