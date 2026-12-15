using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using NaricesFriasUI.Controles.Datos;
using NaricesFriasUI.Forms;

namespace NaricesFriasUI.Controles
{
    /// <summary>
    /// Pantalla principal de Donaciones: lista de lo que se dona (tipo y detalle),
    /// quién dona y en qué fecha, con el botón AÑADIR DONANTE al final.
    /// </summary>
    public class DonacionesControl : UserControl
    {
        private readonly DonacionesDatos _datos = new DonacionesDatos();
        private List<DonacionRegistro> _donaciones = new List<DonacionRegistro>();

        private ComboBox cboFiltroTipo;
        private Label lblTotal;
        private DataGridView dgvDonaciones;
        private Button btnAnadirDonante;
        private Button btnEditar;
        private Button btnEliminar;

        /// <summary>Nombre del usuario que inició sesión (se guarda como quien registró la donación).</summary>
        public string UsuarioActual { get; set; } = "";

        public DonacionesControl()
        {
            ConstruirInterfaz();
        }

        private void ConstruirInterfaz()
        {
            SuspendLayout();

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(253, 232, 215);
            Name = "DonacionesControl";
            Size = new Size(744, 500);

            Label lblTitulo = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 42, 56),
                Location = new Point(0, 0),
                Text = "Donaciones"
            };

            Label lblDescripcion = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(90, 101, 114),
                Location = new Point(3, 42),
                Text = "Consulta lo que recibe el refugio y registra a cada persona que dona."
            };

            // ----- Filtro por tipo de donación -----
            Panel panelFiltro = new Panel
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.FromArgb(255, 253, 251),
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(0, 78),
                Size = new Size(742, 52)
            };

            Label lblFiltro = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(34, 43, 54),
                Location = new Point(12, 16),
                Text = "Tipo de donación:"
            };

            cboFiltroTipo = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9F),
                Location = new Point(135, 12),
                Size = new Size(230, 23)
            };
            cboFiltroTipo.Items.Add("Todos los tipos");
            cboFiltroTipo.Items.AddRange(DonacionesDatos.TiposDonacion);
            cboFiltroTipo.SelectedIndex = 0;
            cboFiltroTipo.SelectedIndexChanged += (s, e) => MostrarEnTabla();

            lblTotal = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 58, 95),
                Location = new Point(400, 16),
                Text = "Total: 0 donaciones"
            };

            panelFiltro.Controls.Add(lblFiltro);
            panelFiltro.Controls.Add(cboFiltroTipo);
            panelFiltro.Controls.Add(lblTotal);

            Label lblListado = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 58, 95),
                Location = new Point(0, 144),
                Text = "DONACIONES RECIBIDAS"
            };

            // ----- Tabla: Donación | Detalle | Donante | Teléfono | Fecha -----
            dgvDonaciones = new DataGridView
            {
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                ColumnHeadersHeight = 32,
                EnableHeadersVisualStyles = false,
                GridColor = Color.FromArgb(222, 227, 233),
                Location = new Point(0, 168),
                MultiSelect = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Size = new Size(742, 266)
            };

            dgvDonaciones.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(31, 58, 95),
                SelectionBackColor = Color.FromArgb(31, 58, 95),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
            };

            dgvDonaciones.Columns.Add("colDetalle", "Detalle");
            dgvDonaciones.Columns.Add("colDonante", "Donante");
            dgvDonaciones.Columns.Add("colTelefono", "Teléfono");
            dgvDonaciones.Columns.Add("colFecha", "Fecha");
            dgvDonaciones.Columns["colDetalle"].FillWeight = 230;
            dgvDonaciones.Columns["colDonante"].FillWeight = 160;
            dgvDonaciones.Columns["colTelefono"].FillWeight = 80;
            dgvDonaciones.Columns["colFecha"].FillWeight = 80;

            // ----- Botón AÑADIR DONANTE -----
            btnAnadirDonante = new Button
            {
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                BackColor = Color.FromArgb(250, 87, 0),
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(0, 448),
                Size = new Size(190, 38),
                Text = "AÑADIR DONANTE",
                UseVisualStyleBackColor = false
            };
            btnAnadirDonante.FlatAppearance.BorderSize = 0;
            btnAnadirDonante.Click += (s, e) => AbrirFormularioDonante();

            // ----- Botones EDITAR y ELIMINAR (actúan sobre la fila seleccionada) -----
            btnEditar = new Button
            {
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                BackColor = Color.FromArgb(246, 210, 184),
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 42, 56),
                Location = new Point(200, 448),
                Size = new Size(120, 38),
                Text = "EDITAR",
                UseVisualStyleBackColor = false
            };
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.Click += (s, e) => EditarSeleccionada();

            btnEliminar = new Button
            {
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                BackColor = Color.FromArgb(200, 64, 64),
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(330, 448),
                Size = new Size(120, 38),
                Text = "ELIMINAR",
                UseVisualStyleBackColor = false
            };
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.Click += (s, e) => EliminarSeleccionada();

            Controls.Add(lblTitulo);
            Controls.Add(lblDescripcion);
            Controls.Add(panelFiltro);
            Controls.Add(lblListado);
            Controls.Add(dgvDonaciones);
            Controls.Add(btnAnadirDonante);
            Controls.Add(btnEditar);
            Controls.Add(btnEliminar);

            ResumeLayout(false);
            PerformLayout();
        }

        /// <summary>Vuelve a leer las donaciones de la base de datos y refresca la tabla.</summary>
        public void Recargar()
        {
            try
            {
                _donaciones = _datos.ObtenerDonaciones();
                MostrarEnTabla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar las donaciones: " + ex.Message, "Narices Frías", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarEnTabla()
        {
            string filtro = cboFiltroTipo.SelectedIndex > 0 ? cboFiltroTipo.SelectedItem.ToString() : null;
            int total = 0;

            dgvDonaciones.Rows.Clear();

            foreach (DonacionRegistro d in _donaciones)
            {
                if (filtro != null && !string.Equals(d.Tipo, filtro, StringComparison.OrdinalIgnoreCase)) continue;

                string detalle = d.Detalle;
                if (d.Monto > 0)
                {
                    detalle = (detalle + " (Bs " + d.Monto.ToString("0.00", CultureInfo.InvariantCulture) + ")").Trim();
                }

                string fecha = d.Fecha.HasValue ? d.Fecha.Value.ToString("dd/MM/yyyy") : "";
                int indiceFila = dgvDonaciones.Rows.Add(detalle, d.NombreDonante, d.Telefono, fecha);
                dgvDonaciones.Rows[indiceFila].Tag = d;   // guarda el registro completo en la fila
                total++;
            }

            lblTotal.Text = "Total: " + total + (total == 1 ? " donación" : " donaciones");
            dgvDonaciones.ClearSelection();
        }

        // Devuelve la donación de la fila elegida, o null (con aviso) si no hay ninguna.
        private DonacionRegistro ObtenerSeleccionada()
        {
            if (dgvDonaciones.SelectedRows.Count > 0 && dgvDonaciones.SelectedRows[0].Tag is DonacionRegistro registro)
            {
                return registro;
            }

            MessageBox.Show("Primero selecciona una donación de la tabla.", "Narices Frías", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return null;
        }

        private void EditarSeleccionada()
        {
            DonacionRegistro registro = ObtenerSeleccionada();
            if (registro == null) return;

            using (FormDonante formulario = new FormDonante(UsuarioActual, registro))
            {
                if (formulario.ShowDialog(FindForm()) == DialogResult.OK)
                {
                    Recargar();
                }
            }
        }

        private void EliminarSeleccionada()
        {
            DonacionRegistro registro = ObtenerSeleccionada();
            if (registro == null) return;

            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que quieres eliminar la donación de " + registro.NombreDonante + "?\n\n" + registro.Detalle,
                "Eliminar donación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (respuesta != DialogResult.Yes) return;

            try
            {
                _datos.EliminarDonacion(registro.Id);
                Recargar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo eliminar la donación: " + ex.Message, "Narices Frías", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AbrirFormularioDonante()
        {
            using (FormDonante formulario = new FormDonante(UsuarioActual))
            {
                if (formulario.ShowDialog(FindForm()) == DialogResult.OK)
                {
                    Recargar();
                }
            }
        }
    }
}