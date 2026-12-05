using System.Drawing;
using System.Windows.Forms;

namespace NaricesFriasUI.Controles
{
    partial class ReportesControl
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitulo;
        private Label lblDescripcion;
        private Panel panelAdoptantes;
        private Panel panelMascotas;
        private Panel panelCitas;
        private Label lblTituloAdoptantes;
        private Label lblTituloMascotas;
        private Label lblTituloCitas;
        private Label lblTotalAdoptantes;
        private Label lblTotalMascotas;
        private Label lblTotalCitas;
        private Label lblListado;
        private DataGridView dgvReportes;
        private Button btnActualizar;
        private Button btnExportar;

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
            panelAdoptantes = new Panel();
            lblTotalAdoptantes = new Label();
            lblTituloAdoptantes = new Label();
            panelMascotas = new Panel();
            lblTotalMascotas = new Label();
            lblTituloMascotas = new Label();
            panelCitas = new Panel();
            lblTotalCitas = new Label();
            lblTituloCitas = new Label();
            lblListado = new Label();
            dgvReportes = new DataGridView();
            btnActualizar = new Button();
            btnExportar = new Button();
            panelAdoptantes.SuspendLayout();
            panelMascotas.SuspendLayout();
            panelCitas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReportes).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(30, 42, 56);
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(133, 37);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Reportes";
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Font = new Font("Segoe UI", 10F);
            lblDescripcion.ForeColor = Color.FromArgb(90, 101, 114);
            lblDescripcion.Location = new Point(3, 42);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(440, 19);
            lblDescripcion.TabIndex = 1;
            lblDescripcion.Text = "Consulta las cantidades generales y exporta la información del sistema.";
            // 
            // panelAdoptantes
            // 
            panelAdoptantes.BackColor = Color.FromArgb(232, 106, 23);
            panelAdoptantes.BorderStyle = BorderStyle.FixedSingle;
            panelAdoptantes.Controls.Add(lblTotalAdoptantes);
            panelAdoptantes.Controls.Add(lblTituloAdoptantes);
            panelAdoptantes.Location = new Point(0, 82);
            panelAdoptantes.Name = "panelAdoptantes";
            panelAdoptantes.Size = new Size(225, 88);
            panelAdoptantes.TabIndex = 2;
            // 
            // lblTotalAdoptantes
            // 
            lblTotalAdoptantes.AutoSize = true;
            lblTotalAdoptantes.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTotalAdoptantes.ForeColor = Color.White;
            lblTotalAdoptantes.Location = new Point(12, 32);
            lblTotalAdoptantes.Name = "lblTotalAdoptantes";
            lblTotalAdoptantes.Size = new Size(35, 41);
            lblTotalAdoptantes.TabIndex = 1;
            lblTotalAdoptantes.Text = "0";
            // 
            // lblTituloAdoptantes
            // 
            lblTituloAdoptantes.AutoSize = true;
            lblTituloAdoptantes.Font = new Font("Segoe UI", 9F);
            lblTituloAdoptantes.ForeColor = Color.FromArgb(255, 234, 216);
            lblTituloAdoptantes.Location = new Point(12, 10);
            lblTituloAdoptantes.Name = "lblTituloAdoptantes";
            lblTituloAdoptantes.Size = new Size(129, 15);
            lblTituloAdoptantes.TabIndex = 0;
            lblTituloAdoptantes.Text = "Adoptantes registrados";
            // 
            // panelMascotas
            // 
            panelMascotas.BackColor = Color.FromArgb(232, 106, 23);
            panelMascotas.BorderStyle = BorderStyle.FixedSingle;
            panelMascotas.Controls.Add(lblTotalMascotas);
            panelMascotas.Controls.Add(lblTituloMascotas);
            panelMascotas.Location = new Point(250, 82);
            panelMascotas.Name = "panelMascotas";
            panelMascotas.Size = new Size(225, 88);
            panelMascotas.TabIndex = 3;
            // 
            // lblTotalMascotas
            // 
            lblTotalMascotas.AutoSize = true;
            lblTotalMascotas.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTotalMascotas.ForeColor = Color.White;
            lblTotalMascotas.Location = new Point(12, 32);
            lblTotalMascotas.Name = "lblTotalMascotas";
            lblTotalMascotas.Size = new Size(35, 41);
            lblTotalMascotas.TabIndex = 1;
            lblTotalMascotas.Text = "0";
            // 
            // lblTituloMascotas
            // 
            lblTituloMascotas.AutoSize = true;
            lblTituloMascotas.Font = new Font("Segoe UI", 9F);
            lblTituloMascotas.ForeColor = Color.FromArgb(255, 234, 216);
            lblTituloMascotas.Location = new Point(12, 10);
            lblTituloMascotas.Name = "lblTituloMascotas";
            lblTituloMascotas.Size = new Size(117, 15);
            lblTituloMascotas.TabIndex = 0;
            lblTituloMascotas.Text = "Mascotas registradas";
            // 
            // panelCitas
            // 
            panelCitas.BackColor = Color.FromArgb(232, 106, 23);
            panelCitas.BorderStyle = BorderStyle.FixedSingle;
            panelCitas.Controls.Add(lblTotalCitas);
            panelCitas.Controls.Add(lblTituloCitas);
            panelCitas.Location = new Point(500, 82);
            panelCitas.Name = "panelCitas";
            panelCitas.Size = new Size(225, 88);
            panelCitas.TabIndex = 4;
            // 
            // lblTotalCitas
            // 
            lblTotalCitas.AutoSize = true;
            lblTotalCitas.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTotalCitas.ForeColor = Color.White;
            lblTotalCitas.Location = new Point(12, 32);
            lblTotalCitas.Name = "lblTotalCitas";
            lblTotalCitas.Size = new Size(35, 41);
            lblTotalCitas.TabIndex = 1;
            lblTotalCitas.Text = "0";
            // 
            // lblTituloCitas
            // 
            lblTituloCitas.AutoSize = true;
            lblTituloCitas.Font = new Font("Segoe UI", 9F);
            lblTituloCitas.ForeColor = Color.FromArgb(255, 234, 216);
            lblTituloCitas.Location = new Point(12, 10);
            lblTituloCitas.Name = "lblTituloCitas";
            lblTituloCitas.Size = new Size(93, 15);
            lblTituloCitas.TabIndex = 0;
            lblTituloCitas.Text = "Citas registradas";
            // 
            // lblListado
            // 
            lblListado.AutoSize = true;
            lblListado.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblListado.ForeColor = Color.FromArgb(31, 58, 95);
            lblListado.Location = new Point(0, 188);
            lblListado.Name = "lblListado";
            lblListado.Size = new Size(118, 15);
            lblListado.TabIndex = 5;
            lblListado.Text = "RESUMEN GENERAL";
            // 
            // dgvReportes
            // 
            dgvReportes.AllowUserToAddRows = false;
            dgvReportes.AllowUserToDeleteRows = false;
            dgvReportes.AllowUserToResizeRows = false;
            dgvReportes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvReportes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReportes.BackgroundColor = Color.White;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dgvReportes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvReportes.ColumnHeadersHeight = 32;
            dgvReportes.EnableHeadersVisualStyles = false;
            dgvReportes.GridColor = Color.FromArgb(222, 227, 233);
            dgvReportes.Location = new Point(0, 212);
            dgvReportes.MultiSelect = false;
            dgvReportes.Name = "dgvReportes";
            dgvReportes.ReadOnly = true;
            dgvReportes.RowHeadersVisible = false;
            dgvReportes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReportes.Size = new Size(742, 230);
            dgvReportes.TabIndex = 6;
            dgvReportes.CellContentClick += dgvReportes_CellContentClick;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(232, 106, 23);
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnActualizar.ForeColor = Color.White;
            btnActualizar.Location = new Point(0, 454);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(110, 32);
            btnActualizar.TabIndex = 7;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            // 
            // btnExportar
            // 
            btnExportar.BackColor = Color.FromArgb(246, 210, 184);
            btnExportar.FlatAppearance.BorderSize = 0;
            btnExportar.FlatStyle = FlatStyle.Flat;
            btnExportar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExportar.ForeColor = Color.FromArgb(30, 42, 56);
            btnExportar.Location = new Point(120, 454);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(125, 32);
            btnExportar.TabIndex = 8;
            btnExportar.Text = "Exportar CSV";
            btnExportar.UseVisualStyleBackColor = false;
            // 
            // ReportesControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(253, 232, 215);
            Controls.Add(btnExportar);
            Controls.Add(btnActualizar);
            Controls.Add(dgvReportes);
            Controls.Add(lblListado);
            Controls.Add(panelCitas);
            Controls.Add(panelMascotas);
            Controls.Add(panelAdoptantes);
            Controls.Add(lblDescripcion);
            Controls.Add(lblTitulo);
            Name = "ReportesControl";
            Size = new Size(744, 500);
            panelAdoptantes.ResumeLayout(false);
            panelAdoptantes.PerformLayout();
            panelMascotas.ResumeLayout(false);
            panelMascotas.PerformLayout();
            panelCitas.ResumeLayout(false);
            panelCitas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReportes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
