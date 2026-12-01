using System.Drawing;
using System.Windows.Forms;

namespace NaricesFriasUI.Controles
{
    partial class CitasControl
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitulo;
        private Label lblDescripcion;
        private Panel panelBusqueda;
        private Label lblBuscar;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private Button btnVerTodos;
        private Panel panelFormulario;
        private Label lblMascota;
        private ComboBox cboMascota;
        private Label lblAdoptante;
        private ComboBox cboAdoptante;
        private Label lblFechaHora;
        private DateTimePicker dtpFechaHora;
        private Label lblMotivo;
        private TextBox txtMotivo;
        private Label lblEstado;
        private ComboBox cboEstado;
        private Button btnLimpiar;
        private Button btnGuardar;
        private Button btnEliminar;
        private Label lblListado;
        private DataGridView dgvCitas;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            lblTitulo = new Label();
            lblDescripcion = new Label();
            panelBusqueda = new Panel();
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            btnVerTodos = new Button();
            panelFormulario = new Panel();
            lblMascota = new Label();
            cboMascota = new ComboBox();
            lblAdoptante = new Label();
            cboAdoptante = new ComboBox();
            lblFechaHora = new Label();
            dtpFechaHora = new DateTimePicker();
            lblMotivo = new Label();
            txtMotivo = new TextBox();
            lblEstado = new Label();
            cboEstado = new ComboBox();
            btnLimpiar = new Button();
            btnGuardar = new Button();
            btnEliminar = new Button();
            lblListado = new Label();
            dgvCitas = new DataGridView();
            panelBusqueda.SuspendLayout();
            panelFormulario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCitas).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(30, 42, 56);
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(220, 37);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Gestión de citas";
            // 
            // lblDescripcion
            // 
            lblDescripcion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblDescripcion.Font = new Font("Segoe UI", 10F);
            lblDescripcion.ForeColor = Color.FromArgb(90, 101, 114);
            lblDescripcion.Location = new Point(3, 42);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(700, 24);
            lblDescripcion.TabIndex = 1;
            lblDescripcion.Text = "Programa y consulta las citas relacionadas con las mascotas y sus adoptantes.";
            // 
            // panelBusqueda
            // 
            panelBusqueda.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelBusqueda.BackColor = Color.FromArgb(255, 253, 251);
            panelBusqueda.BorderStyle = BorderStyle.FixedSingle;
            panelBusqueda.Controls.Add(lblBuscar);
            panelBusqueda.Controls.Add(txtBuscar);
            panelBusqueda.Controls.Add(btnBuscar);
            panelBusqueda.Controls.Add(btnVerTodos);
            panelBusqueda.Location = new Point(0, 78);
            panelBusqueda.Name = "panelBusqueda";
            panelBusqueda.Size = new Size(742, 52);
            panelBusqueda.TabIndex = 2;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBuscar.ForeColor = Color.Black;
            lblBuscar.Location = new Point(12, 16);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(47, 15);
            lblBuscar.TabIndex = 0;
            lblBuscar.Text = "Buscar:";
            // 
            // txtBuscar
            // 
            txtBuscar.Font = new Font("Segoe UI", 9F);
            txtBuscar.Location = new Point(76, 11);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(410, 23);
            txtBuscar.TabIndex = 1;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.FromArgb(232, 106, 23);
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Location = new Point(500, 9);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(94, 30);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            // 
            // btnVerTodos
            // 
            btnVerTodos.BackColor = Color.FromArgb(246, 210, 184);
            btnVerTodos.FlatAppearance.BorderSize = 0;
            btnVerTodos.FlatStyle = FlatStyle.Flat;
            btnVerTodos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVerTodos.ForeColor = Color.FromArgb(30, 42, 56);
            btnVerTodos.Location = new Point(600, 9);
            btnVerTodos.Name = "btnVerTodos";
            btnVerTodos.Size = new Size(125, 30);
            btnVerTodos.TabIndex = 3;
            btnVerTodos.Text = "Ver todos";
            btnVerTodos.UseVisualStyleBackColor = false;
            // 
            // panelFormulario
            // 
            panelFormulario.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelFormulario.BackColor = Color.FromArgb(255, 253, 251);
            panelFormulario.BorderStyle = BorderStyle.FixedSingle;
            panelFormulario.Controls.Add(lblMascota);
            panelFormulario.Controls.Add(cboMascota);
            panelFormulario.Controls.Add(lblAdoptante);
            panelFormulario.Controls.Add(cboAdoptante);
            panelFormulario.Controls.Add(lblFechaHora);
            panelFormulario.Controls.Add(dtpFechaHora);
            panelFormulario.Controls.Add(lblMotivo);
            panelFormulario.Controls.Add(txtMotivo);
            panelFormulario.Controls.Add(lblEstado);
            panelFormulario.Controls.Add(cboEstado);
            panelFormulario.Location = new Point(0, 140);
            panelFormulario.Name = "panelFormulario";
            panelFormulario.Size = new Size(742, 140);
            panelFormulario.TabIndex = 3;
            // 
            // lblMascota
            // 
            lblMascota.AutoSize = true;
            lblMascota.Font = new Font("Segoe UI", 8.5F);
            lblMascota.ForeColor = Color.FromArgb(30, 42, 56);
            lblMascota.Location = new Point(15, 10);
            lblMascota.Name = "lblMascota";
            lblMascota.Size = new Size(52, 15);
            lblMascota.TabIndex = 0;
            lblMascota.Text = "Mascota";
            // 
            // cboMascota
            // 
            cboMascota.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMascota.FlatStyle = FlatStyle.Flat;
            cboMascota.Font = new Font("Segoe UI", 9F);
            cboMascota.Location = new Point(15, 29);
            cboMascota.Name = "cboMascota";
            cboMascota.Size = new Size(210, 23);
            cboMascota.TabIndex = 1;
            // 
            // lblAdoptante
            // 
            lblAdoptante.AutoSize = true;
            lblAdoptante.Font = new Font("Segoe UI", 8.5F);
            lblAdoptante.ForeColor = Color.FromArgb(30, 42, 56);
            lblAdoptante.Location = new Point(258, 10);
            lblAdoptante.Name = "lblAdoptante";
            lblAdoptante.Size = new Size(63, 15);
            lblAdoptante.TabIndex = 0;
            lblAdoptante.Text = "Adoptante";
            // 
            // cboAdoptante
            // 
            cboAdoptante.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAdoptante.FlatStyle = FlatStyle.Flat;
            cboAdoptante.Font = new Font("Segoe UI", 9F);
            cboAdoptante.Location = new Point(258, 29);
            cboAdoptante.Name = "cboAdoptante";
            cboAdoptante.Size = new Size(210, 23);
            cboAdoptante.TabIndex = 1;
            // 
            // lblFechaHora
            // 
            lblFechaHora.AutoSize = true;
            lblFechaHora.Font = new Font("Segoe UI", 8.5F);
            lblFechaHora.ForeColor = Color.FromArgb(30, 42, 56);
            lblFechaHora.Location = new Point(501, 10);
            lblFechaHora.Name = "lblFechaHora";
            lblFechaHora.Size = new Size(74, 15);
            lblFechaHora.TabIndex = 0;
            lblFechaHora.Text = "Fecha y hora";
            // 
            // dtpFechaHora
            // 
            dtpFechaHora.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpFechaHora.Font = new Font("Segoe UI", 9F);
            dtpFechaHora.Format = DateTimePickerFormat.Custom;
            dtpFechaHora.Location = new Point(501, 29);
            dtpFechaHora.Name = "dtpFechaHora";
            dtpFechaHora.ShowUpDown = true;
            dtpFechaHora.Size = new Size(210, 23);
            dtpFechaHora.TabIndex = 1;
            // 
            // lblMotivo
            // 
            lblMotivo.AutoSize = true;
            lblMotivo.Font = new Font("Segoe UI", 8.5F);
            lblMotivo.ForeColor = Color.FromArgb(30, 42, 56);
            lblMotivo.Location = new Point(15, 68);
            lblMotivo.Name = "lblMotivo";
            lblMotivo.Size = new Size(95, 15);
            lblMotivo.TabIndex = 0;
            lblMotivo.Text = "Motivo de la cita";
            // 
            // txtMotivo
            // 
            txtMotivo.BorderStyle = BorderStyle.FixedSingle;
            txtMotivo.Font = new Font("Segoe UI", 9F);
            txtMotivo.Location = new Point(15, 87);
            txtMotivo.Name = "txtMotivo";
            txtMotivo.Size = new Size(210, 23);
            txtMotivo.TabIndex = 1;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI", 8.5F);
            lblEstado.ForeColor = Color.FromArgb(30, 42, 56);
            lblEstado.Location = new Point(258, 68);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(42, 15);
            lblEstado.TabIndex = 0;
            lblEstado.Text = "Estado";
            // 
            // cboEstado
            // 
            cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstado.FlatStyle = FlatStyle.Flat;
            cboEstado.Font = new Font("Segoe UI", 9F);
            cboEstado.Items.AddRange(new object[] { "Pendiente", "Confirmada", "Completada", "Cancelada" });
            cboEstado.Location = new Point(258, 87);
            cboEstado.Name = "cboEstado";
            cboEstado.Size = new Size(210, 23);
            cboEstado.TabIndex = 1;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(246, 210, 184);
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.FromArgb(30, 42, 56);
            btnLimpiar.Location = new Point(0, 293);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(105, 32);
            btnLimpiar.TabIndex = 3;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(232, 106, 23);
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(115, 293);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(115, 32);
            btnGuardar.TabIndex = 4;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(200, 62, 59);
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(240, 293);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(115, 32);
            btnEliminar.TabIndex = 5;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            // 
            // lblListado
            // 
            lblListado.AutoSize = true;
            lblListado.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblListado.ForeColor = Color.FromArgb(31, 58, 95);
            lblListado.Location = new Point(0, 334);
            lblListado.Name = "lblListado";
            lblListado.Size = new Size(72, 15);
            lblListado.TabIndex = 6;
            lblListado.Text = "REGISTROS";
            // 
            // dgvCitas
            // 
            dgvCitas.AllowUserToAddRows = false;
            dgvCitas.AllowUserToDeleteRows = false;
            dgvCitas.AllowUserToResizeRows = false;
            dgvCitas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCitas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCitas.BackgroundColor = Color.White;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dgvCitas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvCitas.ColumnHeadersHeight = 32;
            dgvCitas.EnableHeadersVisualStyles = false;
            dgvCitas.GridColor = Color.FromArgb(222, 227, 233);
            dgvCitas.Location = new Point(0, 358);
            dgvCitas.MultiSelect = false;
            dgvCitas.Name = "dgvCitas";
            dgvCitas.ReadOnly = true;
            dgvCitas.RowHeadersVisible = false;
            dgvCitas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCitas.Size = new Size(742, 130);
            dgvCitas.TabIndex = 7;
            // 
            // CitasControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(253, 232, 215);
            Controls.Add(lblTitulo);
            Controls.Add(lblDescripcion);
            Controls.Add(panelBusqueda);
            Controls.Add(panelFormulario);
            Controls.Add(btnLimpiar);
            Controls.Add(btnGuardar);
            Controls.Add(btnEliminar);
            Controls.Add(lblListado);
            Controls.Add(dgvCitas);
            Name = "CitasControl";
            Size = new Size(744, 500);
            panelBusqueda.ResumeLayout(false);
            panelBusqueda.PerformLayout();
            panelFormulario.ResumeLayout(false);
            panelFormulario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCitas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}