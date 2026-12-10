using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using MySqlConnector;
using NaricesFriasUI.Controles.Datos;

namespace NaricesFriasUI.Controles
{
    public partial class InsumosControl : UserControl
    {
        private const int DiasMes = 30;
        private readonly IInsumosRepositorio _repositorio;

        private double _costoPorKilo;
        private int _poblacionActual;
        private double _demandaDiariaKg;
        private double _demandaMensualKg;

        public InsumosControl() : this(new InsumosRepositorioMySql())
        {
        }

        public InsumosControl(IInsumosRepositorio repositorio)
        {
            _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
            InitializeComponent();
            ConfigurarTabla();
            ConectarEventos();
            VisibleChanged += OnVisibleChanged;
        }

        public void RefrescarDesdeOtrasVentanas()
        {
            CargarDesdeBaseDatos();
        }

        private void OnVisibleChanged(object sender, EventArgs e)
        {
            if (Visible)
            {
                CargarDesdeBaseDatos();
            }
        }

        private void ConectarEventos()
        {
            btnCostoKilo.Click -= BtnCostoKilo_Click;
            btnCostoKilo.Click += BtnCostoKilo_Click;

            btnGuardarConsumos.Click -= BtnGuardarConsumos_Click;
            btnGuardarConsumos.Click += BtnGuardarConsumos_Click;

            btnActualizarDatos.Click -= BtnActualizarDatos_Click;
            btnActualizarDatos.Click += BtnActualizarDatos_Click;

            btnSincronizar.Click -= BtnActualizarDatos_Click;
            btnSincronizar.Click += BtnActualizarDatos_Click;
        }

        private void ConfigurarTabla()
        {
            dgvConsumoMascotas.AllowUserToAddRows = false;
            dgvConsumoMascotas.AllowUserToDeleteRows = false;
            dgvConsumoMascotas.RowHeadersVisible = false;
            dgvConsumoMascotas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvConsumoMascotas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvConsumoMascotas.BackgroundColor = Color.White;
            dgvConsumoMascotas.BorderStyle = BorderStyle.None;
            dgvConsumoMascotas.CellEndEdit -= DgvConsumoMascotas_CellEndEdit;
            dgvConsumoMascotas.CellEndEdit += DgvConsumoMascotas_CellEndEdit;
        }

        public void CargarDesdeBaseDatos()
        {
            try
            {
                ParametrosInsumo parametros = _repositorio.ObtenerParametros();
                _costoPorKilo = parametros.CostoPorKilo;

                DataTable tabla = _repositorio.ObtenerConsumosMascotas(parametros);
                dgvConsumoMascotas.Rows.Clear();

                int i = 0;
                bool cargando = true;
                while (cargando)
                {
                    if (tabla == null || i >= tabla.Rows.Count)
                    {
                        cargando = false;
                        continue;
                    }

                    DataRow row = tabla.Rows[i];
                    i++;

                    string nombre = row["Nombre"]?.ToString() ?? string.Empty;
                    string especie = row["Especie"]?.ToString() ?? string.Empty;
                    double racionNum = row["RacionDiariaKg"] != DBNull.Value
                        ? Convert.ToDouble(row["RacionDiariaKg"], CultureInfo.InvariantCulture)
                        : parametros.RacionPromedioKg;
                    string racion = $"{racionNum:0.##} kg";
                    string estado = row["EstadoNotas"]?.ToString() ?? string.Empty;

                    dgvConsumoMascotas.Rows.Add(nombre, especie, racion, estado);
                }

                CalcularTotales(parametros);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void CalcularTotales(ParametrosInsumo parametros = null)
        {
            try
            {
                parametros ??= _repositorio.ObtenerParametros();

                int totalMascotas = 0;
                double sumaRaciones = 0;
                int indice = 0;
                bool procesando = true;

                while (procesando)
                {
                    if (indice >= dgvConsumoMascotas.Rows.Count)
                    {
                        procesando = false;
                        continue;
                    }

                    DataGridViewRow fila = dgvConsumoMascotas.Rows[indice];
                    indice++;

                    if (fila.IsNewRow)
                    {
                        continue;
                    }

                    string nombre = fila.Cells["colNombre"]?.Value?.ToString()?.Trim();
                    if (!string.IsNullOrWhiteSpace(nombre))
                    {
                        totalMascotas++;
                    }

                    string valorRacion = fila.Cells["colRacionDiaria"]?.Value?.ToString()
                        ?.Replace("kg", "", StringComparison.OrdinalIgnoreCase)
                        .Replace(",", ".")
                        .Trim();

                    if (!string.IsNullOrWhiteSpace(valorRacion))
                    {
                        if (!double.TryParse(valorRacion, NumberStyles.Any, CultureInfo.InvariantCulture, out double kg) || kg < 0)
                        {
                            throw new FormatException($"Ración inválida en la fila {indice}.");
                        }
                        sumaRaciones += kg;
                    }
                }

                int poblacionBase = totalMascotas > 0
                    ? totalMascotas
                    : Math.Max(0, parametros.PoblacionAnterior + parametros.Rescatados - parametros.Adoptados);

                double demandaBase = sumaRaciones > 0
                    ? sumaRaciones
                    : (poblacionBase * parametros.RacionPromedioKg) + parametros.ReservaEmergenciaKg;

                double factor = parametros.FactorMultiplicador > 0 ? parametros.FactorMultiplicador : 1.0;

                _poblacionActual = poblacionBase;
                _demandaDiariaKg = demandaBase * factor;
                _demandaMensualKg = _demandaDiariaKg * DiasMes;
                _costoPorKilo = parametros.CostoPorKilo;

                lblTotalMascotas.Text = _poblacionActual.ToString();
                lblConsumoTotal.Text = $"{_demandaDiariaKg:0.##} kg";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Cálculo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvConsumoMascotas_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            CalcularTotales();
        }

        private void BtnActualizarDatos_Click(object sender, EventArgs e)
        {
            CargarDesdeBaseDatos();
        }

        private void BtnGuardarConsumos_Click(object sender, EventArgs e)
        {
            try
            {
                CalcularTotales();
                var registros = new List<ConsumoMascotaItem>();
                int i = 0;
                bool leyendo = true;

                while (leyendo)
                {
                    if (i >= dgvConsumoMascotas.Rows.Count)
                    {
                        leyendo = false;
                        continue;
                    }

                    DataGridViewRow fila = dgvConsumoMascotas.Rows[i];
                    i++;

                    if (fila.IsNewRow)
                    {
                        continue;
                    }

                    string nombre = fila.Cells["colNombre"]?.Value?.ToString()?.Trim() ?? string.Empty;
                    string especie = fila.Cells["colEspecie"]?.Value?.ToString()?.Trim() ?? string.Empty;
                    string racionStr = fila.Cells["colRacionDiaria"]?.Value?.ToString()
                        ?.Replace("kg", "", StringComparison.OrdinalIgnoreCase)
                        .Replace(",", ".")
                        .Trim() ?? "0";
                    string estado = fila.Cells["colEstadoNotas"]?.Value?.ToString()?.Trim() ?? string.Empty;

                    if (!double.TryParse(racionStr, NumberStyles.Any, CultureInfo.InvariantCulture, out double racion) || racion < 0)
                    {
                        throw new FormatException($"Valor de ración no válido para {nombre}.");
                    }

                    registros.Add(new ConsumoMascotaItem
                    {
                        Nombre = nombre,
                        Especie = especie,
                        RacionDiariaKg = racion,
                        EstadoNotas = estado
                    });
                }

                _repositorio.GuardarConsumos(registros, _demandaDiariaKg, _demandaMensualKg);
                MessageBox.Show("Consumos guardados en la base de datos.", "Insumos", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Guardar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCostoKilo_Click(object sender, EventArgs e)
        {
            try
            {
                CalcularTotales();
                using var ventana = new FormCostoAlimento(_demandaDiariaKg, _demandaMensualKg, _costoPorKilo);
                ventana.StartPosition = FormStartPosition.CenterParent;
                if (ventana.ShowDialog(this) == DialogResult.OK)
                {
                    _costoPorKilo = ventana.CostoPorKilo;
                    _repositorio.ActualizarCostoPorKilo(_costoPorKilo);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Costo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InsumosControl_Load(object sender, EventArgs e)
        {
            CargarDesdeBaseDatos();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }
    }

    public sealed class ParametrosInsumo
    {
        public int PoblacionAnterior { get; set; }
        public int Rescatados { get; set; }
        public int Adoptados { get; set; }
        public double RacionPromedioKg { get; set; } = 1.5;
        public double ReservaEmergenciaKg { get; set; }
        public double FactorMultiplicador { get; set; } = 1.0;
        public double CostoPorKilo { get; set; }
    }

    public sealed class ConsumoMascotaItem
    {
        public string Nombre { get; set; }
        public string Especie { get; set; }
        public double RacionDiariaKg { get; set; }
        public string EstadoNotas { get; set; }
    }

    public interface IInsumosRepositorio
    {
        ParametrosInsumo ObtenerParametros();
        DataTable ObtenerConsumosMascotas(ParametrosInsumo parametros);
        void GuardarConsumos(List<ConsumoMascotaItem> items, double demandaDiariaKg, double demandaMensualKg);
        void ActualizarCostoPorKilo(double costoPorKilo);
    }

    public sealed class InsumosRepositorioMySql : IInsumosRepositorio
    {
        private void AsegurarTablas(MySqlConnection conexion)
        {
            string sqlConfig = @"CREATE TABLE IF NOT EXISTS INSUMOS_CONFIG (
                                    id_config INT PRIMARY KEY,
                                    poblacion_anterior INT NOT NULL DEFAULT 0,
                                    rescatados INT NOT NULL DEFAULT 0,
                                    adoptados INT NOT NULL DEFAULT 0,
                                    racion_promedio_kg DOUBLE NOT NULL DEFAULT 1.5,
                                    reserva_emergencia_kg DOUBLE NOT NULL DEFAULT 0,
                                    factor_multiplicador DOUBLE NOT NULL DEFAULT 1.0,
                                    costo_por_kilo DOUBLE NOT NULL DEFAULT 0,
                                    demanda_diaria_kg DOUBLE NOT NULL DEFAULT 0,
                                    demanda_mensual_kg DOUBLE NOT NULL DEFAULT 0
                                );
                                INSERT IGNORE INTO INSUMOS_CONFIG (id_config) VALUES (1);";

            using (var cmd = new MySqlCommand(sqlConfig, conexion))
            {
                cmd.ExecuteNonQuery();
            }

            string sqlConsumo = @"CREATE TABLE IF NOT EXISTS INSUMO_MASCOTA (
                                    nombre_mascota VARCHAR(120) PRIMARY KEY,
                                    racion_diaria_kg DOUBLE NOT NULL DEFAULT 0,
                                    estado_notas VARCHAR(200) NOT NULL DEFAULT ''
                                );";

            using (var cmd = new MySqlCommand(sqlConsumo, conexion))
            {
                cmd.ExecuteNonQuery();
            }
        }

        public ParametrosInsumo ObtenerParametros()
        {
            var resultado = new ParametrosInsumo();

            using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                AsegurarTablas(conexion);

                string sql = @"SELECT poblacion_anterior, rescatados, adoptados, racion_promedio_kg,
                                      reserva_emergencia_kg, factor_multiplicador, costo_por_kilo
                               FROM INSUMOS_CONFIG WHERE id_config = 1 LIMIT 1;";

                using (var cmd = new MySqlCommand(sql, conexion))
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        resultado.PoblacionAnterior = reader.IsDBNull(0) ? 0 : reader.GetInt32(0);
                        resultado.Rescatados = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                        resultado.Adoptados = reader.IsDBNull(2) ? 0 : reader.GetInt32(2);
                        resultado.RacionPromedioKg = reader.IsDBNull(3) ? 1.5 : reader.GetDouble(3);
                        resultado.ReservaEmergenciaKg = reader.IsDBNull(4) ? 0 : reader.GetDouble(4);
                        resultado.FactorMultiplicador = reader.IsDBNull(5) ? 1.0 : reader.GetDouble(5);
                        resultado.CostoPorKilo = reader.IsDBNull(6) ? 0 : reader.GetDouble(6);
                    }
                }
            }

            return resultado;
        }

        public DataTable ObtenerConsumosMascotas(ParametrosInsumo parametros)
        {
            var tabla = new DataTable();
            tabla.Columns.Add("Nombre", typeof(string));
            tabla.Columns.Add("Especie", typeof(string));
            tabla.Columns.Add("RacionDiariaKg", typeof(double));
            tabla.Columns.Add("EstadoNotas", typeof(string));

            using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                AsegurarTablas(conexion);

                string sql = @"SELECT a.nombre, a.especie, a.estado_actual,
                                      im.racion_diaria_kg, im.estado_notas
                               FROM ANIMAL a
                               LEFT JOIN INSUMO_MASCOTA im ON a.nombre = im.nombre_mascota
                               ORDER BY a.id_animal DESC;";

                using (var cmd = new MySqlCommand(sql, conexion))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string nombre = reader.IsDBNull(0) ? "" : reader.GetString(0);
                        string especie = reader.IsDBNull(1) ? "" : reader.GetString(1);
                        string estadoAnimal = reader.IsDBNull(2) ? "En refugio" : reader.GetString(2);
                        double racion = reader.IsDBNull(3) ? parametros.RacionPromedioKg : reader.GetDouble(3);
                        string notas = reader.IsDBNull(4) || string.IsNullOrWhiteSpace(reader.GetString(4))
                            ? estadoAnimal
                            : reader.GetString(4);

                        tabla.Rows.Add(nombre, especie, racion, notas);
                    }
                }
            }

            return tabla;
        }

        public void GuardarConsumos(List<ConsumoMascotaItem> items, double demandaDiariaKg, double demandaMensualKg)
        {
            using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                AsegurarTablas(conexion);

                int idx = 0;
                bool guardando = true;
                while (guardando)
                {
                    if (items == null || idx >= items.Count)
                    {
                        guardando = false;
                        continue;
                    }

                    ConsumoMascotaItem item = items[idx];
                    idx++;

                    if (string.IsNullOrWhiteSpace(item.Nombre))
                    {
                        continue;
                    }

                    string sqlItem = @"INSERT INTO INSUMO_MASCOTA (nombre_mascota, racion_diaria_kg, estado_notas)
                                       VALUES (@nombre, @racion, @notas)
                                       ON DUPLICATE KEY UPDATE
                                           racion_diaria_kg = VALUES(racion_diaria_kg),
                                           estado_notas = VALUES(estado_notas);";

                    using (var cmd = new MySqlCommand(sqlItem, conexion))
                    {
                        cmd.Parameters.AddWithValue("@nombre", item.Nombre);
                        cmd.Parameters.AddWithValue("@racion", item.RacionDiariaKg);
                        cmd.Parameters.AddWithValue("@notas", item.EstadoNotas ?? "");
                        cmd.ExecuteNonQuery();
                    }
                }

                string sqlConfig = @"UPDATE INSUMOS_CONFIG
                                   SET demanda_diaria_kg = @diaria,
                                       demanda_mensual_kg = @mensual
                                   WHERE id_config = 1;";

                using (var cmdConfig = new MySqlCommand(sqlConfig, conexion))
                {
                    cmdConfig.Parameters.AddWithValue("@diaria", demandaDiariaKg);
                    cmdConfig.Parameters.AddWithValue("@mensual", demandaMensualKg);
                    cmdConfig.ExecuteNonQuery();
                }
            }
        }

        public void ActualizarCostoPorKilo(double costoPorKilo)
        {
            using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                AsegurarTablas(conexion);

                string sql = @"UPDATE INSUMOS_CONFIG
                               SET costo_por_kilo = @costo
                               WHERE id_config = 1;";

                using (var cmd = new MySqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@costo", costoPorKilo);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }

    public sealed class FormCostoAlimento : Form
    {
        private readonly double _racionDiariaKg;
        private readonly double _racionMensualKg;
        private TextBox txtCostoKilo;
        private Label lblDiaria;
        private Label lblMensual;
        private Button btnCalcular;
        private Button btnAceptar;
        private Button btnCancelar;

        public double CostoPorKilo { get; private set; }
        public double CostoDiario => _racionDiariaKg * CostoPorKilo;
        public double CostoMensual => _racionMensualKg * CostoPorKilo;

        public FormCostoAlimento(double racionDiariaKg, double racionMensualKg, double costoInicial = 0)
        {
            _racionDiariaKg = racionDiariaKg;
            _racionMensualKg = racionMensualKg;
            CostoPorKilo = costoInicial;
            ConstruirInterfaz();
            if (costoInicial > 0)
            {
                txtCostoKilo.Text = costoInicial.ToString("0.##", CultureInfo.InvariantCulture);
                Calcular();
            }
        }

        private void ConstruirInterfaz()
        {
            Text = "Costo de Alimento por Kilo";
            Size = new Size(420, 290);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(253, 232, 215);
            Font = new Font("Segoe UI", 10F);

            var lblTitulo = new Label
            {
                Text = "Ración y Costo de Alimento",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Location = new Point(24, 18),
                AutoSize = true
            };

            var lblRaciones = new Label
            {
                Text = $"Ración diaria: {_racionDiariaKg:0.##} kg | Mensual: {_racionMensualKg:0.##} kg",
                ForeColor = Color.DimGray,
                Location = new Point(24, 52),
                AutoSize = true
            };

            var lblPrecio = new Label
            {
                Text = "Costo por kg:",
                Location = new Point(24, 90),
                AutoSize = true
            };

            txtCostoKilo = new TextBox
            {
                Location = new Point(140, 87),
                Size = new Size(120, 28),
                BackColor = Color.White
            };

            btnCalcular = new Button
            {
                Text = "Calcular",
                Location = new Point(272, 86),
                Size = new Size(105, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(234, 88, 12),
                ForeColor = Color.White
            };
            btnCalcular.FlatAppearance.BorderSize = 0;
            btnCalcular.Click += (s, e) => Calcular();

            lblDiaria = new Label
            {
                Text = "Costo diario: 0.00",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Location = new Point(24, 132),
                AutoSize = true
            };

            lblMensual = new Label
            {
                Text = "Costo mensual (30 días): 0.00",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Location = new Point(24, 160),
                AutoSize = true
            };

            btnAceptar = new Button
            {
                Text = "Aceptar",
                Location = new Point(172, 205),
                Size = new Size(98, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(234, 88, 12),
                ForeColor = Color.White
            };
            btnAceptar.FlatAppearance.BorderSize = 0;
            btnAceptar.Click += (s, e) =>
            {
                if (Calcular())
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
            };

            btnCancelar = new Button
            {
                Text = "Cancelar",
                Location = new Point(280, 205),
                Size = new Size(98, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(250, 212, 180)
            };
            btnCancelar.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            Controls.AddRange(new Control[]
            {
                lblTitulo, lblRaciones, lblPrecio, txtCostoKilo,
                btnCalcular, lblDiaria, lblMensual, btnAceptar, btnCancelar
            });
        }

        private bool Calcular()
        {
            try
            {
                string texto = txtCostoKilo.Text.Replace(",", ".").Trim();
                if (!double.TryParse(texto, NumberStyles.Any, CultureInfo.InvariantCulture, out double precio) || precio < 0)
                {
                    throw new ArgumentException("Ingresa un costo por kilo válido mayor o igual a cero.");
                }

                CostoPorKilo = precio;
                lblDiaria.Text = $"Costo diario: {CostoDiario:0.00}";
                lblMensual.Text = $"Costo mensual (30 días): {CostoMensual:0.00}";
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }
    }
}