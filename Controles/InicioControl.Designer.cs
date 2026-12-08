using System.Drawing;
using System.Windows.Forms;

namespace NaricesFriasUI.Controles
{
    partial class InicioControl
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblSaludo;
        private Label lblFecha;
        private Label lblIntro;
        private GroupBox grpSesion;
        private Label lblUsuarioTitulo;
        private Label lblUsuarioValor;
        private Label lblRolTitulo;
        private Label lblRolValor;
        private Label lblIngresoTitulo;
        private Label lblIngresoValor;
        private Panel panelAdoptantes;
        private Panel panelMascotas;
        private Panel panelCitas;
        private Label lblTituloAdoptantes;
        private Label lblTituloMascotas;
        private Label lblTituloCitas;
        private Label lblTotalAdoptantes;
        private Label lblTotalMascotas;
        private Label lblTotalCitas;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InicioControl));
            lblSaludo = new Label();
            lblFecha = new Label();
            lblIntro = new Label();
            grpSesion = new GroupBox();
            lblIngresoValor = new Label();
            lblIngresoTitulo = new Label();
            lblRolValor = new Label();
            lblRolTitulo = new Label();
            lblUsuarioValor = new Label();
            lblUsuarioTitulo = new Label();
            panelAdoptantes = new Panel();
            pictureBox1 = new PictureBox();
            lblTotalAdoptantes = new Label();
            lblTituloAdoptantes = new Label();
            panelMascotas = new Panel();
            pictureBox2 = new PictureBox();
            lblTotalMascotas = new Label();
            lblTituloMascotas = new Label();
            panelCitas = new Panel();
            pictureBox3 = new PictureBox();
            lblTotalCitas = new Label();
            lblTituloCitas = new Label();
            grpSesion.SuspendLayout();
            panelAdoptantes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelMascotas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panelCitas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // lblSaludo
            // 
            lblSaludo.AutoSize = true;
            lblSaludo.BackColor = Color.FromArgb(253, 232, 215);
            lblSaludo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblSaludo.ForeColor = Color.FromArgb(30, 42, 56);
            lblSaludo.Location = new Point(0, 0);
            lblSaludo.Name = "lblSaludo";
            lblSaludo.Size = new Size(179, 37);
            lblSaludo.TabIndex = 0;
            lblSaludo.Text = "¡Bienvenido!";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Segoe UI", 10.5F);
            lblFecha.ForeColor = Color.FromArgb(30, 42, 56);
            lblFecha.Location = new Point(3, 46);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(44, 19);
            lblFecha.TabIndex = 1;
            lblFecha.Text = "Fecha";
            // 
            // lblIntro
            // 
            lblIntro.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblIntro.Font = new Font("Segoe UI", 10.5F);
            lblIntro.ForeColor = Color.FromArgb(34, 43, 54);
            lblIntro.Location = new Point(3, 82);
            lblIntro.Name = "lblIntro";
            lblIntro.Size = new Size(700, 48);
            lblIntro.TabIndex = 2;
            lblIntro.Text = "Administra adoptantes, mascotas y citas desde un solo lugar. Usa el menú lateral para navegar por el sistema.";
            // 
            // grpSesion
            // 
            grpSesion.BackColor = Color.White;
            grpSesion.Controls.Add(lblIngresoValor);
            grpSesion.Controls.Add(lblIngresoTitulo);
            grpSesion.Controls.Add(lblRolValor);
            grpSesion.Controls.Add(lblRolTitulo);
            grpSesion.Controls.Add(lblUsuarioValor);
            grpSesion.Controls.Add(lblUsuarioTitulo);
            grpSesion.Font = new Font("Segoe UI", 10F);
            grpSesion.ForeColor = Color.FromArgb(31, 58, 95);
            grpSesion.Location = new Point(3, 145);
            grpSesion.Name = "grpSesion";
            grpSesion.Size = new Size(355, 145);
            grpSesion.TabIndex = 3;
            grpSesion.TabStop = false;
            grpSesion.Text = "Tu sesión";
            grpSesion.Enter += grpSesion_Enter;
            // 
            // lblIngresoValor
            // 
            lblIngresoValor.AutoSize = true;
            lblIngresoValor.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblIngresoValor.ForeColor = Color.FromArgb(34, 43, 54);
            lblIngresoValor.Location = new Point(145, 105);
            lblIngresoValor.Name = "lblIngresoValor";
            lblIngresoValor.Size = new Size(45, 19);
            lblIngresoValor.TabIndex = 5;
            lblIngresoValor.Text = "00:00";
            // 
            // lblIngresoTitulo
            // 
            lblIngresoTitulo.AutoSize = true;
            lblIngresoTitulo.ForeColor = Color.FromArgb(92, 102, 114);
            lblIngresoTitulo.Location = new Point(18, 105);
            lblIngresoTitulo.Name = "lblIngresoTitulo";
            lblIngresoTitulo.Size = new Size(110, 19);
            lblIngresoTitulo.TabIndex = 4;
            lblIngresoTitulo.Text = "Hora de ingreso:";
            // 
            // lblRolValor
            // 
            lblRolValor.AutoSize = true;
            lblRolValor.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRolValor.ForeColor = Color.FromArgb(34, 43, 54);
            lblRolValor.Location = new Point(145, 70);
            lblRolValor.Name = "lblRolValor";
            lblRolValor.Size = new Size(31, 19);
            lblRolValor.TabIndex = 3;
            lblRolValor.Text = "Rol";
            // 
            // lblRolTitulo
            // 
            lblRolTitulo.AutoSize = true;
            lblRolTitulo.ForeColor = Color.FromArgb(92, 102, 114);
            lblRolTitulo.Location = new Point(18, 70);
            lblRolTitulo.Name = "lblRolTitulo";
            lblRolTitulo.Size = new Size(31, 19);
            lblRolTitulo.TabIndex = 2;
            lblRolTitulo.Text = "Rol:";
            // 
            // lblUsuarioValor
            // 
            lblUsuarioValor.AutoSize = true;
            lblUsuarioValor.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUsuarioValor.ForeColor = Color.FromArgb(34, 43, 54);
            lblUsuarioValor.Location = new Point(145, 35);
            lblUsuarioValor.Name = "lblUsuarioValor";
            lblUsuarioValor.Size = new Size(60, 19);
            lblUsuarioValor.TabIndex = 1;
            lblUsuarioValor.Text = "Usuario";
            // 
            // lblUsuarioTitulo
            // 
            lblUsuarioTitulo.AutoSize = true;
            lblUsuarioTitulo.ForeColor = Color.FromArgb(92, 102, 114);
            lblUsuarioTitulo.Location = new Point(18, 35);
            lblUsuarioTitulo.Name = "lblUsuarioTitulo";
            lblUsuarioTitulo.Size = new Size(59, 19);
            lblUsuarioTitulo.TabIndex = 0;
            lblUsuarioTitulo.Text = "Usuario:";
            // 
            // panelAdoptantes
            // 
            panelAdoptantes.BackColor = Color.FromArgb(250, 87, 0);
            panelAdoptantes.BorderStyle = BorderStyle.FixedSingle;
            panelAdoptantes.Controls.Add(pictureBox1);
            panelAdoptantes.Controls.Add(lblTotalAdoptantes);
            panelAdoptantes.Controls.Add(lblTituloAdoptantes);
            panelAdoptantes.Location = new Point(3, 325);
            panelAdoptantes.Name = "panelAdoptantes";
            panelAdoptantes.Size = new Size(220, 105);
            panelAdoptantes.TabIndex = 4;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(250, 87, 0);
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(111, 16);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(108, 88);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // lblTotalAdoptantes
            // 
            lblTotalAdoptantes.AutoSize = true;
            lblTotalAdoptantes.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTotalAdoptantes.ForeColor = Color.White;
            lblTotalAdoptantes.Location = new Point(12, 42);
            lblTotalAdoptantes.Name = "lblTotalAdoptantes";
            lblTotalAdoptantes.Size = new Size(38, 45);
            lblTotalAdoptantes.TabIndex = 1;
            lblTotalAdoptantes.Text = "0";
            // 
            // lblTituloAdoptantes
            // 
            lblTituloAdoptantes.AutoSize = true;
            lblTituloAdoptantes.Font = new Font("Segoe UI", 9.5F);
            lblTituloAdoptantes.ForeColor = Color.FromArgb(255, 234, 216);
            lblTituloAdoptantes.Location = new Point(12, 13);
            lblTituloAdoptantes.Name = "lblTituloAdoptantes";
            lblTituloAdoptantes.Size = new Size(102, 17);
            lblTituloAdoptantes.TabIndex = 0;
            lblTituloAdoptantes.Text = "Nro Adoptantes";
            // 
            // panelMascotas
            // 
            panelMascotas.BackColor = Color.FromArgb(250, 87, 0);
            panelMascotas.BorderStyle = BorderStyle.FixedSingle;
            panelMascotas.Controls.Add(pictureBox2);
            panelMascotas.Controls.Add(lblTotalMascotas);
            panelMascotas.Controls.Add(lblTituloMascotas);
            panelMascotas.Location = new Point(245, 325);
            panelMascotas.Name = "panelMascotas";
            panelMascotas.Size = new Size(220, 105);
            panelMascotas.TabIndex = 5;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.FromArgb(250, 87, 0);
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(109, 16);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(110, 88);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // lblTotalMascotas
            // 
            lblTotalMascotas.AutoSize = true;
            lblTotalMascotas.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTotalMascotas.ForeColor = Color.White;
            lblTotalMascotas.Location = new Point(12, 42);
            lblTotalMascotas.Name = "lblTotalMascotas";
            lblTotalMascotas.Size = new Size(38, 45);
            lblTotalMascotas.TabIndex = 1;
            lblTotalMascotas.Text = "0";
            // 
            // lblTituloMascotas
            // 
            lblTituloMascotas.AutoSize = true;
            lblTituloMascotas.Font = new Font("Segoe UI", 9.5F);
            lblTituloMascotas.ForeColor = Color.FromArgb(255, 234, 216);
            lblTituloMascotas.Location = new Point(12, 13);
            lblTituloMascotas.Name = "lblTituloMascotas";
            lblTituloMascotas.Size = new Size(91, 17);
            lblTituloMascotas.TabIndex = 0;
            lblTituloMascotas.Text = "Nro Mascotas";
            // 
            // panelCitas
            // 
            panelCitas.BackColor = Color.FromArgb(250, 87, 0);
            panelCitas.BorderStyle = BorderStyle.FixedSingle;
            panelCitas.Controls.Add(pictureBox3);
            panelCitas.Controls.Add(lblTotalCitas);
            panelCitas.Controls.Add(lblTituloCitas);
            panelCitas.Location = new Point(487, 325);
            panelCitas.Name = "panelCitas";
            panelCitas.Size = new Size(220, 105);
            panelCitas.TabIndex = 6;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.FromArgb(250, 87, 0);
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(110, 16);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(109, 88);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 4;
            pictureBox3.TabStop = false;
            pictureBox3.Click += pictureBox3_Click;
            // 
            // lblTotalCitas
            // 
            lblTotalCitas.AutoSize = true;
            lblTotalCitas.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTotalCitas.ForeColor = Color.White;
            lblTotalCitas.Location = new Point(12, 42);
            lblTotalCitas.Name = "lblTotalCitas";
            lblTotalCitas.Size = new Size(38, 45);
            lblTotalCitas.TabIndex = 1;
            lblTotalCitas.Text = "0";
            // 
            // lblTituloCitas
            // 
            lblTituloCitas.AutoSize = true;
            lblTituloCitas.Font = new Font("Segoe UI", 9.5F);
            lblTituloCitas.ForeColor = Color.FromArgb(255, 234, 216);
            lblTituloCitas.Location = new Point(12, 13);
            lblTituloCitas.Name = "lblTituloCitas";
            lblTituloCitas.Size = new Size(106, 17);
            lblTituloCitas.TabIndex = 0;
            lblTituloCitas.Text = "Citas registradas";
            // 
            // InicioControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(253, 232, 215);
            Controls.Add(panelCitas);
            Controls.Add(panelMascotas);
            Controls.Add(panelAdoptantes);
            Controls.Add(grpSesion);
            Controls.Add(lblIntro);
            Controls.Add(lblFecha);
            Controls.Add(lblSaludo);
            Name = "InicioControl";
            Size = new Size(744, 500);
            grpSesion.ResumeLayout(false);
            grpSesion.PerformLayout();
            panelAdoptantes.ResumeLayout(false);
            panelAdoptantes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelMascotas.ResumeLayout(false);
            panelMascotas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panelCitas.ResumeLayout(false);
            panelCitas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
    }
}
