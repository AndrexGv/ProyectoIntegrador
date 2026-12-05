using System.Drawing;
using System.Windows.Forms;

namespace NaricesFriasUI.Controles
{
    partial class AdoptantesControl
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
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblDocumento;
        private TextBox txtDocumento;
        private Label lblTelefono;
        private TextBox txtTelefono;
        private Label lblDireccion;
        private TextBox txtDireccion;
        private Label lblCorreo;
        private TextBox txtCorreo;
        private Button btnLimpiar;
        private Button btnGuardar;
        private Button btnEliminar;
        private Label lblListado;
        private DataGridView dgvAdoptantes;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblTitulo = new Label();
            lblDescripcion = new Label();
            panelBusqueda = new Panel();
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            btnVerTodos = new Button();
            panelFormulario = new Panel();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblDocumento = new Label();
            txtDocumento = new TextBox();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            lblDireccion = new Label();
            txtDireccion = new TextBox();
            lblCorreo = new Label();
            txtCorreo = new TextBox();
            btnLimpiar = new Button();
            btnGuardar = new Button();
            btnEliminar = new Button();
            lblListado = new Label();
            dgvAdoptantes = new DataGridView();
            panelBusqueda.SuspendLayout();
            panelFormulario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAdoptantes).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(30, 42, 56);
            lblTitulo.Location = new Point(3, 5);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(307, 37);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Gestión de adoptantes";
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
            lblDescripcion.Text = "Registra y administra a las personas que adoptan mascotas.";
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
            lblBuscar.BackColor = Color.White;
            lblBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBuscar.ForeColor = Color.FromArgb(30, 42, 56);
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
            panelFormulario.Controls.Add(lblNombre);
            panelFormulario.Controls.Add(txtNombre);
            panelFormulario.Controls.Add(lblDocumento);
            panelFormulario.Controls.Add(txtDocumento);
            panelFormulario.Controls.Add(lblTelefono);
            panelFormulario.Controls.Add(txtTelefono);
            panelFormulario.Controls.Add(lblDireccion);
            panelFormulario.Controls.Add(txtDireccion);
            panelFormulario.Controls.Add(lblCorreo);
            panelFormulario.Controls.Add(txtCorreo);
            panelFormulario.Location = new Point(0, 140);
            panelFormulario.Name = "panelFormulario";
            panelFormulario.Size = new Size(742, 140);
            panelFormulario.TabIndex = 3;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.BackColor = Color.White;
            lblNombre.Font = new Font("Segoe UI", 8.5F);
            lblNombre.ForeColor = Color.FromArgb(30, 42, 56);
            lblNombre.Location = new Point(15, 10);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(105, 15);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre completo";
            // 
            // txtNombre
            // 
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            txtNombre.Font = new Font("Segoe UI", 9F);
            txtNombre.Location = new Point(15, 29);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(210, 23);
            txtNombre.TabIndex = 1;
            // 
            // lblDocumento
            // 
            lblDocumento.AutoSize = true;
            lblDocumento.BackColor = Color.White;
            lblDocumento.Font = new Font("Segoe UI", 8.5F);
            lblDocumento.ForeColor = Color.FromArgb(30, 42, 56);
            lblDocumento.Location = new Point(258, 10);
            lblDocumento.Name = "lblDocumento";
            lblDocumento.Size = new Size(111, 15);
            lblDocumento.TabIndex = 0;
            lblDocumento.Text = "Carnet de identidad";
            // 
            // txtDocumento
            // 
            txtDocumento.BorderStyle = BorderStyle.FixedSingle;
            txtDocumento.Font = new Font("Segoe UI", 9F);
            txtDocumento.Location = new Point(258, 29);
            txtDocumento.Name = "txtDocumento";
            txtDocumento.Size = new Size(210, 23);
            txtDocumento.TabIndex = 1;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.BackColor = Color.White;
            lblTelefono.Font = new Font("Segoe UI", 8.5F);
            lblTelefono.ForeColor = Color.FromArgb(30, 42, 56);
            lblTelefono.Location = new Point(501, 10);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(53, 15);
            lblTelefono.TabIndex = 0;
            lblTelefono.Text = "Teléfono";
            // 
            // txtTelefono
            // 
            txtTelefono.BorderStyle = BorderStyle.FixedSingle;
            txtTelefono.Font = new Font("Segoe UI", 9F);
            txtTelefono.Location = new Point(501, 29);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(210, 23);
            txtTelefono.TabIndex = 1;
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.BackColor = Color.White;
            lblDireccion.Font = new Font("Segoe UI", 8.5F);
            lblDireccion.ForeColor = Color.FromArgb(30, 42, 56);
            lblDireccion.Location = new Point(15, 68);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(57, 15);
            lblDireccion.TabIndex = 0;
            lblDireccion.Text = "Dirección";
            // 
            // txtDireccion
            // 
            txtDireccion.BorderStyle = BorderStyle.FixedSingle;
            txtDireccion.Font = new Font("Segoe UI", 9F);
            txtDireccion.Location = new Point(15, 87);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(210, 23);
            txtDireccion.TabIndex = 1;
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.BackColor = Color.White;
            lblCorreo.Font = new Font("Segoe UI", 8.5F);
            lblCorreo.ForeColor = Color.FromArgb(30, 42, 56);
            lblCorreo.Location = new Point(258, 68);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(105, 15);
            lblCorreo.TabIndex = 0;
            lblCorreo.Text = "Correo electrónico";
            // 
            // txtCorreo
            // 
            txtCorreo.BorderStyle = BorderStyle.FixedSingle;
            txtCorreo.Font = new Font("Segoe UI", 9F);
            txtCorreo.Location = new Point(258, 87);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(210, 23);
            txtCorreo.TabIndex = 1;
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
            lblListado.Click += lblListado_Click;
            // 
            // dgvAdoptantes
            // 
            dgvAdoptantes.AllowUserToAddRows = false;
            dgvAdoptantes.AllowUserToDeleteRows = false;
            dgvAdoptantes.AllowUserToResizeRows = false;
            dgvAdoptantes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAdoptantes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAdoptantes.BackgroundColor = Color.White;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dgvAdoptantes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvAdoptantes.ColumnHeadersHeight = 32;
            dgvAdoptantes.EnableHeadersVisualStyles = false;
            dgvAdoptantes.GridColor = Color.FromArgb(222, 227, 233);
            dgvAdoptantes.Location = new Point(0, 358);
            dgvAdoptantes.MultiSelect = false;
            dgvAdoptantes.Name = "dgvAdoptantes";
            dgvAdoptantes.ReadOnly = true;
            dgvAdoptantes.RowHeadersVisible = false;
            dgvAdoptantes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAdoptantes.Size = new Size(742, 130);
            dgvAdoptantes.TabIndex = 7;
            dgvAdoptantes.CellContentClick += dgvAdoptantes_CellContentClick;
            // 
            // AdoptantesControl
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
            Controls.Add(dgvAdoptantes);
            Name = "AdoptantesControl";
            Size = new Size(744, 500);
            panelBusqueda.ResumeLayout(false);
            panelBusqueda.PerformLayout();
            panelFormulario.ResumeLayout(false);
            panelFormulario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAdoptantes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}