using System.Drawing;
using System.Windows.Forms;

namespace NaricesFriasUI.Controles
{
    partial class MascotasControl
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
        private Label lblNombreMascota;
        private TextBox txtNombreMascota;
        private Label lblEspecie;
        private ComboBox cboEspecie;
        private Label lblRaza;
        private TextBox txtRaza;
        private Label lblEdad;
        private NumericUpDown numEdad;
        private Label lblSexo;
        private ComboBox cboSexo;
        private Label lblAdoptante;
        private ComboBox cboAdoptante;
        private Button btnLimpiar;
        private Button btnGuardar;
        private Button btnEliminar;
        private Label lblListado;
        private DataGridView dgvMascotas;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            lblTitulo = new Label();
            lblDescripcion = new Label();
            panelBusqueda = new Panel();
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            btnVerTodos = new Button();
            panelFormulario = new Panel();
            lblNombreMascota = new Label();
            txtNombreMascota = new TextBox();
            lblEspecie = new Label();
            cboEspecie = new ComboBox();
            lblRaza = new Label();
            txtRaza = new TextBox();
            lblEdad = new Label();
            numEdad = new NumericUpDown();
            lblSexo = new Label();
            cboSexo = new ComboBox();
            lblAdoptante = new Label();
            cboAdoptante = new ComboBox();
            btnLimpiar = new Button();
            btnGuardar = new Button();
            btnEliminar = new Button();
            lblListado = new Label();
            dgvMascotas = new DataGridView();
            panelBusqueda.SuspendLayout();
            panelFormulario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numEdad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMascotas).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(30, 42, 56);
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(281, 37);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Gestión de mascotas";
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
            lblDescripcion.Text = "Registra los datos de cada mascota y relaciona su información con un adoptante.";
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
            lblBuscar.ForeColor = Color.FromArgb(34, 43, 54);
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
            panelFormulario.Controls.Add(lblNombreMascota);
            panelFormulario.Controls.Add(txtNombreMascota);
            panelFormulario.Controls.Add(lblEspecie);
            panelFormulario.Controls.Add(cboEspecie);
            panelFormulario.Controls.Add(lblRaza);
            panelFormulario.Controls.Add(txtRaza);
            panelFormulario.Controls.Add(lblEdad);
            panelFormulario.Controls.Add(numEdad);
            panelFormulario.Controls.Add(lblSexo);
            panelFormulario.Controls.Add(cboSexo);
            panelFormulario.Controls.Add(lblAdoptante);
            panelFormulario.Controls.Add(cboAdoptante);
            panelFormulario.Location = new Point(0, 140);
            panelFormulario.Name = "panelFormulario";
            panelFormulario.Size = new Size(742, 140);
            panelFormulario.TabIndex = 3;
            // 
            // lblNombreMascota
            // 
            lblNombreMascota.AutoSize = true;
            lblNombreMascota.Font = new Font("Segoe UI", 8.5F);
            lblNombreMascota.ForeColor = Color.FromArgb(30, 42, 56);
            lblNombreMascota.Location = new Point(15, 10);
            lblNombreMascota.Name = "lblNombreMascota";
            lblNombreMascota.Size = new Size(127, 15);
            lblNombreMascota.TabIndex = 0;
            lblNombreMascota.Text = "Nombre de la mascota";
            // 
            // txtNombreMascota
            // 
            txtNombreMascota.BorderStyle = BorderStyle.FixedSingle;
            txtNombreMascota.Font = new Font("Segoe UI", 9F);
            txtNombreMascota.Location = new Point(15, 29);
            txtNombreMascota.Name = "txtNombreMascota";
            txtNombreMascota.Size = new Size(210, 23);
            txtNombreMascota.TabIndex = 1;
            txtNombreMascota.TextChanged += txtNombreMascota_TextChanged;
            // 
            // lblEspecie
            // 
            lblEspecie.AutoSize = true;
            lblEspecie.Font = new Font("Segoe UI", 8.5F);
            lblEspecie.ForeColor = Color.FromArgb(30, 42, 56);
            lblEspecie.Location = new Point(258, 10);
            lblEspecie.Name = "lblEspecie";
            lblEspecie.Size = new Size(46, 15);
            lblEspecie.TabIndex = 0;
            lblEspecie.Text = "Especie";
            // 
            // cboEspecie
            // 
            cboEspecie.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEspecie.FlatStyle = FlatStyle.Flat;
            cboEspecie.Font = new Font("Segoe UI", 9F);
            cboEspecie.Items.AddRange(new object[] { "Perro", "Gato", "Otro" });
            cboEspecie.Location = new Point(258, 29);
            cboEspecie.Name = "cboEspecie";
            cboEspecie.Size = new Size(210, 23);
            cboEspecie.TabIndex = 1;
            // 
            // lblRaza
            // 
            lblRaza.AutoSize = true;
            lblRaza.Font = new Font("Segoe UI", 8.5F);
            lblRaza.ForeColor = Color.FromArgb(30, 42, 56);
            lblRaza.Location = new Point(501, 10);
            lblRaza.Name = "lblRaza";
            lblRaza.Size = new Size(31, 15);
            lblRaza.TabIndex = 0;
            lblRaza.Text = "Raza";
            // 
            // txtRaza
            // 
            txtRaza.BorderStyle = BorderStyle.FixedSingle;
            txtRaza.Font = new Font("Segoe UI", 9F);
            txtRaza.Location = new Point(501, 29);
            txtRaza.Name = "txtRaza";
            txtRaza.Size = new Size(210, 23);
            txtRaza.TabIndex = 1;
            // 
            // lblEdad
            // 
            lblEdad.AutoSize = true;
            lblEdad.Font = new Font("Segoe UI", 8.5F);
            lblEdad.ForeColor = Color.FromArgb(30, 42, 56);
            lblEdad.Location = new Point(15, 68);
            lblEdad.Name = "lblEdad";
            lblEdad.Size = new Size(69, 15);
            lblEdad.TabIndex = 0;
            lblEdad.Text = "Edad (años)";
            // 
            // numEdad
            // 
            numEdad.Font = new Font("Segoe UI", 9F);
            numEdad.Location = new Point(15, 87);
            numEdad.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            numEdad.Name = "numEdad";
            numEdad.Size = new Size(210, 23);
            numEdad.TabIndex = 1;
            // 
            // lblSexo
            // 
            lblSexo.AutoSize = true;
            lblSexo.Font = new Font("Segoe UI", 8.5F);
            lblSexo.ForeColor = Color.FromArgb(30, 42, 56);
            lblSexo.Location = new Point(258, 68);
            lblSexo.Name = "lblSexo";
            lblSexo.Size = new Size(31, 15);
            lblSexo.TabIndex = 0;
            lblSexo.Text = "Sexo";
            // 
            // cboSexo
            // 
            cboSexo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSexo.FlatStyle = FlatStyle.Flat;
            cboSexo.Font = new Font("Segoe UI", 9F);
            cboSexo.Items.AddRange(new object[] { "Hembra", "Macho" });
            cboSexo.Location = new Point(258, 87);
            cboSexo.Name = "cboSexo";
            cboSexo.Size = new Size(210, 23);
            cboSexo.TabIndex = 1;
            // 
            // lblAdoptante
            // 
            lblAdoptante.AutoSize = true;
            lblAdoptante.Font = new Font("Segoe UI", 8.5F);
            lblAdoptante.ForeColor = Color.FromArgb(30, 42, 56);
            lblAdoptante.Location = new Point(501, 68);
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
            cboAdoptante.Location = new Point(501, 87);
            cboAdoptante.Name = "cboAdoptante";
            cboAdoptante.Size = new Size(210, 23);
            cboAdoptante.TabIndex = 1;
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
            // dgvMascotas
            // 
            dgvMascotas.AllowUserToAddRows = false;
            dgvMascotas.AllowUserToDeleteRows = false;
            dgvMascotas.AllowUserToResizeRows = false;
            dgvMascotas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMascotas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMascotas.BackgroundColor = Color.White;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dgvMascotas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvMascotas.ColumnHeadersHeight = 32;
            dgvMascotas.EnableHeadersVisualStyles = false;
            dgvMascotas.GridColor = Color.FromArgb(222, 227, 233);
            dgvMascotas.Location = new Point(0, 358);
            dgvMascotas.MultiSelect = false;
            dgvMascotas.Name = "dgvMascotas";
            dgvMascotas.ReadOnly = true;
            dgvMascotas.RowHeadersVisible = false;
            dgvMascotas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMascotas.Size = new Size(742, 130);
            dgvMascotas.TabIndex = 7;
            // 
            // MascotasControl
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
            Controls.Add(dgvMascotas);
            Name = "MascotasControl";
            Size = new Size(744, 500);
            panelBusqueda.ResumeLayout(false);
            panelBusqueda.PerformLayout();
            panelFormulario.ResumeLayout(false);
            panelFormulario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numEdad).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMascotas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}