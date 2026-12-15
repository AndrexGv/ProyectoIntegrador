using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using NaricesFriasUI.Controles;
using NaricesFriasUI.Controles.Datos;

namespace NaricesFriasUI.Forms
{
    public partial class MainForm : Form
    {
        public static string RolActual { get; set; } = "Administrador";

        private readonly string usuario;
        private readonly string rol;

        private readonly Color colorAzul = Color.FromArgb(31, 58, 95);
        private Color colorNormal;
        private Color colorActivo;

        private readonly RefugioDatos datos = new RefugioDatos();
        private List<Adoptante> adoptantes = new List<Adoptante>();
        private List<Mascota> mascotas = new List<Mascota>();
        private List<Cita> citas = new List<Cita>();

        private readonly InicioControl vistaInicio;
        private readonly AdoptantesControl vistaAdoptantes;
        private readonly MascotasControl vistaMascotas;
        private readonly CitasControl vistaCitas;
        private readonly ReportesControl vistaReportes;
        private readonly InsumosControl vistaInsumos;
        private readonly DonacionesControl vistaDonaciones;
        private Button btnDonaciones;
        private readonly Panel panelHost;

        private Dictionary<string, Control> campos = new Dictionary<string, Control>();
        private DataGridView gridRegistros;
        private TextBox txtBuscar;
        private object registroEditando;
        private string seccionActual = "";

        public MainForm() : this("Usuario de prueba", "Administrador")
        {
        }

        public MainForm(string usuario, string rol)
        {
            InitializeComponent();
            CrearBotonDonaciones();
            this.usuario = usuario;
            this.rol = rol;
            if (!string.IsNullOrWhiteSpace(rol))
            {
                RolActual = rol;
            }

            panelContenido.Controls.Clear();
            panelHost = new Panel
            {
                Name = "panelHost",
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(244, 246, 248)
            };
            panelContenido.Controls.Add(panelHost);

            vistaInicio = new InicioControl();
            vistaAdoptantes = new AdoptantesControl();
            vistaMascotas = new MascotasControl();
            vistaCitas = new CitasControl();
            vistaReportes = new ReportesControl();
            vistaInsumos = new InsumosControl();
            vistaDonaciones = new DonacionesControl { UsuarioActual = usuario };

            RecargarDatosDesdeBD();
            ConfigurarEventosDePantallas();
            ActualizarOpcionesRelacionadas();
            vistaInicio.ConfigurarSesion(usuario, rol, DateTime.Now.ToString("HH:mm"), ObtenerSaludo(), ObtenerFechaEnTexto());
            ActualizarResumenInicio();
            vistaInsumos.RefrescarDesdeOtrasVentanas();
        }

        private void RecargarDatosDesdeBD()
        {
            try
            {
                adoptantes = datos.ObtenerAdoptantes();
                mascotas = datos.ObtenerMascotas();
                citas = datos.ObtenerCitas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos de MySQL: " + ex.Message, "Narices Frías", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            colorNormal = btnInicio.BackColor;
            colorActivo = Color.FromArgb(
                Math.Min(255, colorNormal.R + 35),
                Math.Min(255, colorNormal.G + 35),
                Math.Min(255, colorNormal.B + 35));

            lblSesion.Text = usuario + " (" + rol + ")";
            btnReportes.Visible = (rol == "Administrador");
            MostrarSeccion(btnInicio);
        }

        private void ConfigurarEventosDePantallas()
        {
            button1.Click -= BotonMenu_Click;
            button1.Click += BotonMenu_Click;

            foreach (Control control in panelMenu.Controls)
            {
                if (control is Button boton && boton != btnSalir)
                {
                    boton.Click -= BotonMenu_Click;
                    boton.Click += BotonMenu_Click;
                }
            }

            vistaAdoptantes.BotonBuscar.Click += (s, e) => FiltrarRegistros();
            vistaAdoptantes.BotonVerTodos.Click += (s, e) => { txtBuscar.Clear(); CargarRegistrosEnTabla(); };
            vistaAdoptantes.BotonLimpiar.Click += (s, e) => LimpiarFormulario();
            vistaAdoptantes.BotonGuardar.Click += (s, e) => GuardarRegistro();
            vistaAdoptantes.BotonEliminar.Click += (s, e) => EliminarRegistro();
            vistaAdoptantes.Tabla.CellClick += GridRegistros_CellClick;
            vistaAdoptantes.EditarFilaSolicitado += fila =>
            {
                if (fila.DataBoundItem is Adoptante adoptanteEditar)
                {
                    registroEditando = adoptanteEditar;
                    CargarRegistroEnFormulario(registroEditando);
                    vistaAdoptantes.EntrarModoEdicion(adoptanteEditar.Nombre);
                }
            };
            vistaAdoptantes.EliminarFilaSolicitado += fila =>
            {
                if (fila.DataBoundItem != null)
                {
                    EliminarRegistroObjeto(fila.DataBoundItem);
                }
            };

            vistaMascotas.BotonBuscar.Click += (s, e) => FiltrarRegistros();
            vistaMascotas.BotonVerTodos.Click += (s, e) => { txtBuscar.Clear(); CargarRegistrosEnTabla(); };
            vistaMascotas.BotonLimpiar.Click += (s, e) => LimpiarFormulario();
            vistaMascotas.BotonGuardar.Click += (s, e) => GuardarRegistro();
            vistaMascotas.BotonEliminar.Click += (s, e) => EliminarRegistro();
            vistaMascotas.Tabla.CellClick += GridRegistros_CellClick;
            vistaMascotas.EditarFilaSolicitado += fila =>
            {
                if (fila.DataBoundItem is Mascota mascotaEditar)
                {
                    registroEditando = mascotaEditar;
                    CargarRegistroEnFormulario(registroEditando);
                    vistaMascotas.EntrarModoEdicion(mascotaEditar.Nombre);
                }
            };
            vistaMascotas.EliminarFilaSolicitado += fila =>
            {
                if (fila.DataBoundItem != null)
                {
                    EliminarRegistroObjeto(fila.DataBoundItem);
                }
            };

            vistaCitas.BotonBuscar.Click += (s, e) => FiltrarRegistros();
            vistaCitas.BotonVerTodos.Click += (s, e) => { txtBuscar.Clear(); CargarRegistrosEnTabla(); };
            vistaCitas.BotonLimpiar.Click += (s, e) => LimpiarFormulario();
            vistaCitas.BotonGuardar.Click += (s, e) => GuardarRegistro();
            vistaCitas.BotonEliminar.Click += (s, e) => EliminarRegistro();
            vistaCitas.Tabla.CellClick += GridRegistros_CellClick;
            vistaCitas.MascotaClic += (nombre, fila) => MostrarDetalleMascota(fila);

            vistaReportes.BotonActualizar.Click += (s, e) => { RecargarDatosDesdeBD(); CargarDatosReporte(); };
            vistaReportes.BotonExportar.Click += (s, e) => ExportarReporte();
        }

        private void BotonMenu_Click(object sender, EventArgs e)
        {
            if (sender is Button boton)
            {
                MostrarSeccion(boton);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Quieres cerrar el sistema?",
                "Salir",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Close();
            }
        }

        private void AbrirControlMedico()
        {
            try
            {
                using (Controlmedico ventanaMedico = new Controlmedico())
                {
                    ventanaMedico.ShowDialog(this);
                }

                RecargarDatosDesdeBD();
                ActualizarOpcionesRelacionadas();
                ActualizarResumenInicio();
                ActualizarResumenReportes();
                vistaInsumos.RefrescarDesdeOtrasVentanas();

                if (seccionActual == "Adoptantes" || seccionActual == "Mascotas" || seccionActual == "Citas")
                {
                    CargarRegistrosEnTabla();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir Control Médico: " + ex.Message, "Narices Frías", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarSeccion(Button boton)
        {
            MarcarActivo(boton);

            if (boton == btnInicio)
            {
                seccionActual = "Inicio";
                MostrarVista(vistaInicio);
                ActualizarResumenInicio();
                return;
            }

            if (boton == button1)
            {
                seccionActual = "Insumos";
                MostrarVista(vistaInsumos);
                vistaInsumos.RefrescarDesdeOtrasVentanas();
                return;
            }

            if (boton == btnDonaciones)
            {
                seccionActual = "Donaciones";
                MostrarVista(vistaDonaciones);
                vistaDonaciones.Recargar();
                return;
            }

            string textoBoton = boton.Text.Trim();
            if (string.Equals(textoBoton, "Control Médico", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(textoBoton, "Control Medico", StringComparison.OrdinalIgnoreCase))
            {
                AbrirControlMedico();
                return;
            }

            seccionActual = textoBoton;
            switch (seccionActual)
            {
                case "Adoptantes":
                    PrepararVistaAdoptantes();
                    MostrarVista(vistaAdoptantes);
                    CargarRegistrosEnTabla();
                    break;
                case "Mascotas":
                    PrepararVistaMascotas();
                    MostrarVista(vistaMascotas);
                    CargarRegistrosEnTabla();
                    break;
                case "Citas":
                    PrepararVistaCitas();
                    MostrarVista(vistaCitas);
                    CargarRegistrosEnTabla();
                    break;
                case "Reportes":
                    MostrarVista(vistaReportes);
                    CargarDatosReporte();
                    break;
                case "Insumos":
                    MostrarVista(vistaInsumos);
                    vistaInsumos.RefrescarDesdeOtrasVentanas();
                    break;
            }
        }

        // Crea el botón DONACIONES del menú lateral, justo debajo de Control Médico
        private void CrearBotonDonaciones()
        {
            btnDonaciones = new Button
            {
                BackColor = btnControlMedico.BackColor,
                Cursor = Cursors.Hand,
                Dock = DockStyle.Top,
                FlatStyle = FlatStyle.Flat,
                Font = btnControlMedico.Font,
                ForeColor = Color.White,
                Name = "btnDonaciones",
                Padding = new Padding(20, 0, 0, 0),
                Size = new Size(200, 48),
                Text = "Donaciones",
                TextAlign = ContentAlignment.MiddleLeft,
                UseVisualStyleBackColor = false
            };
            btnDonaciones.FlatAppearance.BorderSize = 0;
            btnDonaciones.FlatAppearance.MouseOverBackColor = btnControlMedico.FlatAppearance.MouseOverBackColor;
            btnDonaciones.Click += BotonMenu_Click;

            panelMenu.Controls.Add(btnDonaciones);
            panelMenu.Controls.SetChildIndex(btnDonaciones, 0);
        }

        private void MostrarVista(UserControl vista)
        {
            if (!panelHost.Controls.Contains(vista))
            {
                vista.Dock = DockStyle.Fill;
                panelHost.Controls.Add(vista);
            }

            foreach (Control control in panelHost.Controls)
                control.Visible = (control == vista);

            vista.BringToFront();
        }

        private void MarcarActivo(Button activo)
        {
            foreach (Control control in panelMenu.Controls)
            {
                if (control is Button boton && boton != btnSalir)
                {
                    boton.BackColor = (boton == activo) ? colorActivo : colorNormal;
                }
            }
        }

        private void ActualizarResumenInicio()
        {
            vistaInicio.ActualizarResumen(adoptantes.Count, mascotas.Count, citas.Count);
        }

        private void PrepararVistaAdoptantes()
        {
            campos = new Dictionary<string, Control>
            {
                ["Nombre"] = vistaAdoptantes.Nombre,
                ["Documento"] = vistaAdoptantes.Documento,
                ["Telefono"] = vistaAdoptantes.Telefono,
                ["Direccion"] = vistaAdoptantes.Direccion,
                ["Correo"] = vistaAdoptantes.Correo
            };
            txtBuscar = vistaAdoptantes.Buscar;
            gridRegistros = vistaAdoptantes.Tabla;
            registroEditando = null;
            vistaAdoptantes.SalirModoEdicion();
        }

        private void PrepararVistaMascotas()
        {
            campos = new Dictionary<string, Control>
            {
                ["Nombre"] = vistaMascotas.Nombre,
                ["Especie"] = vistaMascotas.Especie,
                ["Raza"] = vistaMascotas.Raza,
                ["Edad"] = vistaMascotas.Edad,
                ["Sexo"] = vistaMascotas.Sexo,
                ["Adoptante"] = vistaMascotas.Adoptante
            };
            txtBuscar = vistaMascotas.Buscar;
            gridRegistros = vistaMascotas.Tabla;
            registroEditando = null;
            vistaMascotas.SalirModoEdicion();
        }

        private void PrepararVistaCitas()
        {
            campos = new Dictionary<string, Control>
            {
                ["Mascota"] = vistaCitas.Mascota,
                ["Adoptante"] = vistaCitas.Adoptante,
                ["FechaHora"] = vistaCitas.FechaHora,
                ["Motivo"] = vistaCitas.Motivo,
                ["Estado"] = vistaCitas.Estado
            };
            if (vistaCitas.FechaHora is DateTimePicker dtp)
            {
                dtp.ShowUpDown = false;
                dtp.Format = DateTimePickerFormat.Short;
            }
            txtBuscar = vistaCitas.Buscar;
            gridRegistros = vistaCitas.Tabla;
            registroEditando = null;
        }

        private void ActualizarOpcionesRelacionadas()
        {
            List<string> nombresAdoptantes = new List<string> { "Sin adoptante" };
            nombresAdoptantes.AddRange(adoptantes.Select(a => a.Nombre).Distinct());

            vistaMascotas.CargarAdoptantes(nombresAdoptantes);
            vistaCitas.CargarMascotas(mascotas.Select(m => m.Nombre).Distinct());
            vistaCitas.CargarAdoptantes(adoptantes.Select(a => a.Nombre).Distinct());
        }

        private void CargarRegistrosEnTabla()
        {
            if (gridRegistros == null) return;

            gridRegistros.DataSource = null;
            switch (seccionActual)
            {
                case "Adoptantes":
                    gridRegistros.DataSource = adoptantes.ToList();
                    break;
                case "Mascotas":
                    gridRegistros.DataSource = mascotas.ToList();
                    break;
                case "Citas":
                    gridRegistros.DataSource = citas.OrderByDescending(c => c.FechaHora).ToList();
                    break;
            }

            ConfigurarColumnasTabla();
            gridRegistros.ClearSelection();
            registroEditando = null;
        }

        private void ConfigurarColumnasTabla()
        {
            if (gridRegistros == null || gridRegistros.Columns.Count == 0) return;

            if (gridRegistros.Columns.Contains("Id")) gridRegistros.Columns["Id"].Visible = false;

            CambiarTituloColumna("Nombre", "Nombre");
            CambiarTituloColumna("Documento", "C.I.");
            CambiarTituloColumna("Telefono", "Teléfono");
            CambiarTituloColumna("Direccion", "Dirección");
            CambiarTituloColumna("Correo", "Correo");
            CambiarTituloColumna("Especie", "Especie");
            CambiarTituloColumna("Raza", "Raza");
            CambiarTituloColumna("Edad", "Edad");
            CambiarTituloColumna("Sexo", "Estado");
            CambiarTituloColumna("Adoptante", "Adoptante");
            CambiarTituloColumna("Mascota", "Mascota");
            CambiarTituloColumna("FechaHora", "Fecha");
            CambiarTituloColumna("Motivo", "Observaciones");
            CambiarTituloColumna("Estado", "Estado");

            if (gridRegistros.Columns.Contains("FechaHora"))
                gridRegistros.Columns["FechaHora"].DefaultCellStyle.Format = "dd/MM/yyyy";

            if (seccionActual == "Adoptantes")
            {
                vistaAdoptantes.ConfigurarAccionesAdmin(vistaAdoptantes.Tabla);
            }
            else if (seccionActual == "Mascotas")
            {
                vistaMascotas.ConfigurarAccionesAdmin(vistaMascotas.Tabla);
            }
        }

        private void CambiarTituloColumna(string nombre, string titulo)
        {
            if (gridRegistros.Columns.Contains(nombre))
                gridRegistros.Columns[nombre].HeaderText = titulo;
        }

        private void FiltrarRegistros()
        {
            if (gridRegistros == null || txtBuscar == null) return;
            string texto = txtBuscar.Text.Trim().ToLowerInvariant();
            if (texto == "")
            {
                CargarRegistrosEnTabla();
                return;
            }

            gridRegistros.DataSource = null;
            if (seccionActual == "Adoptantes")
            {
                gridRegistros.DataSource = adoptantes.Where(a =>
                    (a.Nombre + " " + a.Documento + " " + a.Telefono + " " + a.Direccion + " " + a.Correo)
                    .ToLowerInvariant().Contains(texto)).ToList();
            }
            else if (seccionActual == "Mascotas")
            {
                gridRegistros.DataSource = mascotas.Where(m =>
                    (m.Nombre + " " + m.Especie + " " + m.Raza + " " + m.Adoptante)
                    .ToLowerInvariant().Contains(texto)).ToList();
            }
            else if (seccionActual == "Citas")
            {
                gridRegistros.DataSource = citas.Where(c =>
                    (c.Mascota + " " + c.Adoptante + " " + c.Motivo + " " + c.Estado)
                    .ToLowerInvariant().Contains(texto)).ToList();
            }

            ConfigurarColumnasTabla();
            gridRegistros.ClearSelection();
            registroEditando = null;
        }

        private void GridRegistros_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView tabla = sender as DataGridView;
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || tabla == null || tabla.Rows[e.RowIndex].DataBoundItem == null)
                return;

            string nombreCol = tabla.Columns[e.ColumnIndex].Name;
            if (nombreCol == "ColAdminEditar" || nombreCol == "ColAdminEliminar")
                return;

            registroEditando = tabla.Rows[e.RowIndex].DataBoundItem;
            CargarRegistroEnFormulario(registroEditando);
        }

        private void MostrarDetalleMascota(int fila)
        {
            Cita cita = vistaCitas.Tabla.Rows[fila].DataBoundItem as Cita;
            if (cita == null) return;

            var mascota = mascotas.FirstOrDefault(m =>
                string.Equals(m.Nombre, cita.Mascota, StringComparison.OrdinalIgnoreCase));

            using (var detalle = new FormDetalleCita(
                cita.Mascota,
                mascota?.Especie ?? "",
                mascota?.Raza ?? "",
                mascota != null ? mascota.Edad.ToString() : "",
                mascota?.Sexo ?? "",
                cita.Adoptante,
                cita.FechaHora.ToString("dd/MM/yyyy HH:mm"),
                cita.Motivo,
                cita.Estado,
                FotosMascotas.ObtenerRuta(cita.Mascota)))
            {
                detalle.ShowDialog(this);
            }
        }

        private void CargarRegistroEnFormulario(object registro)
        {
            if (registro is Adoptante adoptante)
            {
                EstablecerTexto("Nombre", adoptante.Nombre);
                EstablecerTexto("Documento", adoptante.Documento);
                EstablecerTexto("Telefono", adoptante.Telefono);
                EstablecerTexto("Direccion", adoptante.Direccion);
                EstablecerTexto("Correo", adoptante.Correo);
            }
            else if (registro is Mascota mascota)
            {
                EstablecerTexto("Nombre", mascota.Nombre);
                EstablecerTexto("Especie", mascota.Especie);
                EstablecerTexto("Raza", mascota.Raza);
                EstablecerTexto("Edad", mascota.Edad.ToString());
                EstablecerTexto("Sexo", mascota.Sexo);
                EstablecerTexto("Adoptante", string.IsNullOrWhiteSpace(mascota.Adoptante) ? "Sin adoptante" : mascota.Adoptante);
            }
            else if (registro is Cita cita)
            {
                EstablecerTexto("Mascota", cita.Mascota);
                EstablecerTexto("Adoptante", cita.Adoptante);
                EstablecerTexto("Motivo", cita.Motivo);
                EstablecerTexto("Estado", cita.Estado);
                EstablecerFecha(cita.FechaHora);
            }
        }

        private void EstablecerTexto(string clave, string valor)
        {
            if (!campos.ContainsKey(clave)) return;

            if (campos[clave] is ComboBox combo)
            {
                int indice = -1;
                for (int i = 0; i < combo.Items.Count; i++)
                {
                    if (string.Equals(combo.Items[i]?.ToString(), valor, StringComparison.OrdinalIgnoreCase))
                    {
                        indice = i;
                        break;
                    }
                }
                if (indice >= 0) combo.SelectedIndex = indice;
                else if (clave == "Sexo") combo.SelectedIndex = -1;
            }
            else if (campos[clave] is NumericUpDown numero && decimal.TryParse(valor, out decimal valorNumero))
            {
                numero.Value = Math.Max(numero.Minimum, Math.Min(numero.Maximum, valorNumero));
            }
            else
            {
                campos[clave].Text = valor ?? "";
            }
        }

        private void EstablecerFecha(DateTime fecha)
        {
            if (campos.ContainsKey("FechaHora") && campos["FechaHora"] is DateTimePicker selector)
                selector.Value = fecha;
        }

        private string LeerTexto(string clave)
        {
            if (!campos.ContainsKey(clave)) return "";
            if (campos[clave] is ComboBox combo) return combo.SelectedItem?.ToString() ?? "";
            if (campos[clave] is NumericUpDown numero) return numero.Value.ToString(CultureInfo.InvariantCulture);
            return campos[clave].Text.Trim();
        }

        private DateTime LeerFecha()
        {
            if (campos.ContainsKey("FechaHora") && campos["FechaHora"] is DateTimePicker selector)
                return selector.Value;
            return DateTime.Now;
        }

        private void GuardarRegistro()
        {
            try
            {
                if (seccionActual == "Adoptantes")
                {
                    string nombre = LeerTexto("Nombre");
                    string documentoTxt = LeerTexto("Documento");
                    string telefonoTxt = LeerTexto("Telefono");
                    string correoTxt = LeerTexto("Correo");

                    if (nombre == "")
                    {
                        MostrarError("Escribe el nombre completo del adoptante (campo obligatorio).");
                        return;
                    }
                    if (!MascotasControl.EsSoloLetras(nombre))
                    {
                        MostrarError("El nombre solo puede contener letras.");
                        return;
                    }
                    if (documentoTxt == "")
                    {
                        MostrarError("Escribe el carnet de identidad (campo obligatorio).");
                        return;
                    }
                    if (!AdoptantesControl.EsCarnetValido(documentoTxt))
                    {
                        MostrarError("El carnet debe tener números y, al final, 2 letras opcionales. Ejemplo: 7894561 CB");
                        return;
                    }
                    if (telefonoTxt == "")
                    {
                        MostrarError("Escribe el teléfono (campo obligatorio).");
                        return;
                    }
                    if (!AdoptantesControl.EsTelefonoValido(telefonoTxt))
                    {
                        MostrarError("El teléfono debe tener 8 números y empezar con 6 o 7.");
                        return;
                    }
                    if (correoTxt == "")
                    {
                        MostrarError("Escribe el correo electrónico (campo obligatorio).");
                        return;
                    }
                    if (!AdoptantesControl.EsCorreoValido(correoTxt))
                    {
                        MostrarError("El correo electrónico no es válido. Ejemplo: nombre@gmail.com");
                        return;
                    }

                    Adoptante adoptante = registroEditando as Adoptante ?? new Adoptante();
                    adoptante.Nombre = nombre;
                    adoptante.Documento = LeerTexto("Documento");
                    adoptante.Telefono = LeerTexto("Telefono");
                    adoptante.Direccion = LeerTexto("Direccion");
                    adoptante.Correo = LeerTexto("Correo");

                    datos.GuardarAdoptante(adoptante);
                }
                else if (seccionActual == "Mascotas")
                {
                    string nombre = LeerTexto("Nombre");
                    string especieTxt = LeerTexto("Especie");
                    string razaTxt = LeerTexto("Raza");
                    int edad;
                    if (nombre == "")
                    {
                        MostrarError("Escribe el nombre de la mascota (campo obligatorio).");
                        return;
                    }
                    if (!MascotasControl.EsSoloLetras(nombre))
                    {
                        MostrarError("El nombre de la mascota solo puede contener letras.");
                        return;
                    }
                    if (especieTxt == "")
                    {
                        MostrarError("Selecciona la especie de la mascota (campo obligatorio).");
                        return;
                    }
                    if (razaTxt == "")
                    {
                        MostrarError("Escribe la raza de la mascota (campo obligatorio).");
                        return;
                    }
                    if (!MascotasControl.EsSoloLetras(razaTxt))
                    {
                        MostrarError("La raza solo puede contener letras.");
                        return;
                    }
                    if (!int.TryParse(LeerTexto("Edad"), out edad) || edad < 0)
                    {
                        MostrarError("La edad debe ser un número entero igual o mayor que cero.");
                        return;
                    }

                    Mascota mascota = registroEditando as Mascota ?? new Mascota();
                    mascota.Nombre = nombre;
                    mascota.Especie = LeerTexto("Especie");
                    mascota.Raza = LeerTexto("Raza");
                    mascota.Edad = edad;
                    mascota.Sexo = LeerTexto("Sexo");
                    mascota.Adoptante = LeerTexto("Adoptante");

                    datos.GuardarMascota(mascota);
                }
                else if (seccionActual == "Citas")
                {
                    string mascotaNombre = LeerTexto("Mascota");
                    string adoptanteNombre = LeerTexto("Adoptante");
                    if (mascotaNombre == "" || adoptanteNombre == "")
                    {
                        MostrarError("Primero registra una mascota y un adoptante para programar la cita.");
                        return;
                    }
                    if (LeerTexto("Motivo") == "")
                    {
                        MostrarError("Escribe el motivo de la cita.");
                        return;
                    }

                    Cita cita = registroEditando as Cita ?? new Cita();
                    cita.Mascota = mascotaNombre;
                    cita.Adoptante = adoptanteNombre;
                    cita.FechaHora = LeerFecha();
                    cita.Motivo = LeerTexto("Motivo");
                    cita.Estado = LeerTexto("Estado");

                    datos.GuardarCita(cita);
                }

                RecargarDatosDesdeBD();
                ActualizarOpcionesRelacionadas();
                CargarRegistrosEnTabla();
                LimpiarFormulario();
                ActualizarResumenInicio();
                ActualizarResumenReportes();
                vistaInsumos.RefrescarDesdeOtrasVentanas();
                MessageBox.Show("Registro guardado en MySQL correctamente.", "Narices Frías", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar en MySQL: " + ex.Message, "Narices Frías", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EliminarRegistro()
        {
            if (registroEditando == null)
            {
                MostrarError("Selecciona un registro de la tabla para eliminarlo.");
                return;
            }

            EliminarRegistroObjeto(registroEditando);
        }

        private void EliminarRegistroObjeto(object objetivo)
        {
            if (objetivo == null) return;

            DialogResult respuesta = MessageBox.Show(
                "¿Estás seguro de eliminar el registro seleccionado de la base de datos?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (respuesta != DialogResult.Yes) return;

            try
            {
                if (objetivo is Adoptante adoptante) datos.EliminarAdoptante(adoptante.Id);
                else if (objetivo is Mascota mascota) datos.EliminarMascota(mascota.Id);
                else if (objetivo is Cita cita) datos.EliminarCita(cita.Id);

                RecargarDatosDesdeBD();
                ActualizarOpcionesRelacionadas();
                CargarRegistrosEnTabla();
                LimpiarFormulario();
                ActualizarResumenInicio();
                ActualizarResumenReportes();
                vistaInsumos.RefrescarDesdeOtrasVentanas();
            }
            catch (Exception)
            {
                MessageBox.Show("No se puede eliminar este registro porque está asociado a una adopción o historial en la base de datos.", "Narices Frías", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LimpiarFormulario()
        {
            registroEditando = null;
            foreach (KeyValuePair<string, Control> campo in campos)
            {
                if (campo.Value is ComboBox combo)
                {
                    if (combo.Items.Count > 0) combo.SelectedIndex = 0;
                }
                else if (campo.Value is DateTimePicker fecha)
                {
                    fecha.Value = DateTime.Now;
                }
                else if (campo.Value is NumericUpDown numero)
                {
                    numero.Value = numero.Minimum;
                }
                else
                {
                    campo.Value.Text = "";
                }
            }
            if (gridRegistros != null) gridRegistros.ClearSelection();
            if (seccionActual == "Mascotas") vistaMascotas.SalirModoEdicion();
            if (seccionActual == "Adoptantes") vistaAdoptantes.SalirModoEdicion();
        }

        private void MostrarError(string mensaje)
        {
            MessageBox.Show(mensaje, "Narices Frías", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ActualizarResumenReportes()
        {
            vistaReportes.ActualizarContadores(adoptantes.Count, mascotas.Count, citas.Count);
        }

        private void CargarDatosReporte()
        {
            List<ReporteFila> filas = new List<ReporteFila>
            {
                new ReporteFila { Indicador = "Adoptantes registrados", Valor = adoptantes.Count.ToString(), Detalle = "Personas registradas en MySQL" },
                new ReporteFila { Indicador = "Mascotas registradas", Valor = mascotas.Count.ToString(), Detalle = "Mascotas registradas en MySQL" },
                new ReporteFila { Indicador = "Citas / Seguimientos registrados", Valor = citas.Count.ToString(), Detalle = "Total de visitas registradas" },
                new ReporteFila { Indicador = "En refugio", Valor = mascotas.Count(m => m.Sexo == "En refugio").ToString(), Detalle = "Mascotas disponibles en el refugio" },
                new ReporteFila { Indicador = "Adoptados", Valor = mascotas.Count(m => m.Sexo == "Adoptado").ToString(), Detalle = "Mascotas ya adoptadas" }
            };

            filas.AddRange(mascotas
                .GroupBy(m => string.IsNullOrWhiteSpace(m.Especie) ? "Sin especie" : m.Especie)
                .Select(g => new ReporteFila
                {
                    Indicador = "Mascotas - " + g.Key,
                    Valor = g.Count().ToString(),
                    Detalle = "Cantidad de mascotas por especie"
                }));

            DataGridView grid = vistaReportes.Tabla;
            grid.DataSource = null;
            grid.DataSource = filas;
            if (grid.Columns.Contains("Indicador")) grid.Columns["Indicador"].HeaderText = "Indicador";
            if (grid.Columns.Contains("Valor")) grid.Columns["Valor"].HeaderText = "Cantidad";
            if (grid.Columns.Contains("Detalle")) grid.Columns["Detalle"].HeaderText = "Detalle";
            ActualizarResumenReportes();
        }

        private void ExportarReporte()
        {
            DataGridView grid = vistaReportes.Tabla;
            using (SaveFileDialog dialogo = new SaveFileDialog
            {
                Title = "Guardar reporte",
                Filter = "Archivo CSV (*.csv)|*.csv",
                FileName = "reporte_narices_frias.csv"
            })
            {
                if (dialogo.ShowDialog() != DialogResult.OK) return;

                StringBuilder contenido = new StringBuilder();
                contenido.AppendLine("Indicador;Cantidad;Detalle");
                foreach (DataGridViewRow fila in grid.Rows)
                {
                    if (fila.IsNewRow) continue;
                    contenido.AppendLine(
                        EscaparCsv(Convert.ToString(fila.Cells["Indicador"].Value)) + ";" +
                        EscaparCsv(Convert.ToString(fila.Cells["Valor"].Value)) + ";" +
                        EscaparCsv(Convert.ToString(fila.Cells["Detalle"].Value)));
                }

                try
                {
                    File.WriteAllText(dialogo.FileName, contenido.ToString(), Encoding.UTF8);
                    MessageBox.Show("El reporte se guardó correctamente.", "Narices Frías", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se pudo guardar el reporte: " + ex.Message, "Narices Frías", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private string EscaparCsv(string valor)
        {
            valor = valor ?? "";
            return "\"" + valor.Replace("\"", "\"\"") + "\"";
        }

        private string ObtenerSaludo()
        {
            int hora = DateTime.Now.Hour;
            if (hora < 12) return "Buenos días";
            if (hora < 19) return "Buenas tardes";
            return "Buenas noches";
        }

        private string ObtenerFechaEnTexto()
        {
            CultureInfo espanol = new CultureInfo("es-ES");
            string texto = DateTime.Now.ToString("dddd, d 'de' MMMM 'de' yyyy", espanol);
            return char.ToUpper(texto[0]) + texto.Substring(1);
        }
    }

    internal class Adoptante
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string Documento { get; set; } = "";
        public string Telefono { get; set; } = "";
        public string Direccion { get; set; } = "";
        public string Correo { get; set; } = "";
    }

    internal class Mascota
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string Especie { get; set; } = "";
        public string Raza { get; set; } = "";
        public int Edad { get; set; }
        public string Sexo { get; set; } = "";
        public string Adoptante { get; set; } = "";
    }

    internal class Cita
    {
        public int Id { get; set; }
        public string Mascota { get; set; } = "";
        public string Adoptante { get; set; } = "";
        public DateTime FechaHora { get; set; }
        public string Motivo { get; set; } = "";
        public string Estado { get; set; } = "";
    }

    internal class ReporteFila
    {
        public string Indicador { get; set; } = "";
        public string Valor { get; set; } = "";
        public string Detalle { get; set; } = "";
    }
}