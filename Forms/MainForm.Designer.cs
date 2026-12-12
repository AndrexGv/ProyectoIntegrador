using System.Drawing;
using System.Windows.Forms;

namespace NaricesFriasUI.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelEncabezado;
        private Label lblSesion;
        private Panel panelMenu;
        private Button btnInicio;
        private Button btnAdoptantes;
        private Button btnMascotas;
        private Button btnCitas;
        private Button btnReportes;
        private Button btnSalir;
        private Panel panelContenido;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            panelEncabezado = new Panel();
            pictureBox1 = new PictureBox();
            lblSesion = new Label();
            panelMenu = new Panel();
            btnControlMedico = new Button();
            button1 = new Button();
            btnSalir = new Button();
            btnReportes = new Button();
            btnCitas = new Button();
            btnMascotas = new Button();
            btnAdoptantes = new Button();
            btnInicio = new Button();
            panelContenido = new Panel();
            panelEncabezado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelMenu.SuspendLayout();
            SuspendLayout();
            // 
            // panelEncabezado
            // 
            panelEncabezado.BackColor = Color.FromArgb(250, 87, 0);
            panelEncabezado.Controls.Add(pictureBox1);
            panelEncabezado.Controls.Add(lblSesion);
            panelEncabezado.Dock = DockStyle.Top;
            panelEncabezado.Location = new Point(0, 0);
            panelEncabezado.Name = "panelEncabezado";
            panelEncabezado.Size = new Size(1000, 64);
            panelEncabezado.TabIndex = 2;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(253, 232, 215);
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(200, 64);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // lblSesion
            // 
            lblSesion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSesion.Font = new Font("Segoe UI", 10F);
            lblSesion.ForeColor = Color.White;
            lblSesion.Location = new Point(640, 20);
            lblSesion.Name = "lblSesion";
            lblSesion.Size = new Size(340, 24);
            lblSesion.TabIndex = 1;
            lblSesion.Text = "Usuario (Rol)";
            lblSesion.TextAlign = ContentAlignment.MiddleRight;
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.FromArgb(250, 87, 0);
            panelMenu.Controls.Add(btnControlMedico);
            panelMenu.Controls.Add(button1);
            panelMenu.Controls.Add(btnSalir);
            panelMenu.Controls.Add(btnReportes);
            panelMenu.Controls.Add(btnCitas);
            panelMenu.Controls.Add(btnMascotas);
            panelMenu.Controls.Add(btnAdoptantes);
            panelMenu.Controls.Add(btnInicio);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 64);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(200, 556);
            panelMenu.TabIndex = 1;
            // 
            // btnControlMedico
            // 
            btnControlMedico.BackColor = Color.FromArgb(250, 87, 0);
            btnControlMedico.Cursor = Cursors.Hand;
            btnControlMedico.Dock = DockStyle.Top;
            btnControlMedico.FlatAppearance.BorderSize = 0;
            btnControlMedico.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 78, 126);
            btnControlMedico.FlatStyle = FlatStyle.Flat;
            btnControlMedico.Font = new Font("Segoe UI", 11F);
            btnControlMedico.ForeColor = Color.White;
            btnControlMedico.Location = new Point(0, 288);
            btnControlMedico.Name = "btnControlMedico";
            btnControlMedico.Padding = new Padding(20, 0, 0, 0);
            btnControlMedico.Size = new Size(200, 48);
            btnControlMedico.TabIndex = 7;
            btnControlMedico.Text = "Control Médico";
            btnControlMedico.TextAlign = ContentAlignment.MiddleLeft;
            btnControlMedico.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(250, 87, 0);
            button1.Cursor = Cursors.Hand;
            button1.Dock = DockStyle.Top;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 78, 126);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 11F);
            button1.ForeColor = Color.White;
            button1.Location = new Point(0, 240);
            button1.Name = "button1";
            button1.Padding = new Padding(20, 0, 0, 0);
            button1.Size = new Size(200, 48);
            button1.TabIndex = 6;
            button1.Text = "Insumos";
            button1.TextAlign = ContentAlignment.MiddleLeft;
            button1.UseVisualStyleBackColor = false;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.FromArgb(192, 64, 0);
            btnSalir.Cursor = Cursors.Hand;
            btnSalir.Dock = DockStyle.Bottom;
            btnSalir.FlatAppearance.BorderSize = 0;
            btnSalir.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 78, 126);
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.Font = new Font("Segoe UI", 11F);
            btnSalir.ForeColor = Color.White;
            btnSalir.Location = new Point(0, 508);
            btnSalir.Name = "btnSalir";
            btnSalir.Padding = new Padding(20, 0, 0, 0);
            btnSalir.Size = new Size(200, 48);
            btnSalir.TabIndex = 5;
            btnSalir.Text = "Salir";
            btnSalir.TextAlign = ContentAlignment.MiddleLeft;
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnReportes
            // 
            btnReportes.BackColor = Color.FromArgb(250, 87, 0);
            btnReportes.Cursor = Cursors.Hand;
            btnReportes.Dock = DockStyle.Top;
            btnReportes.FlatAppearance.BorderSize = 0;
            btnReportes.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 78, 126);
            btnReportes.FlatStyle = FlatStyle.Flat;
            btnReportes.Font = new Font("Segoe UI", 11F);
            btnReportes.ForeColor = Color.White;
            btnReportes.Location = new Point(0, 192);
            btnReportes.Name = "btnReportes";
            btnReportes.Padding = new Padding(20, 0, 0, 0);
            btnReportes.Size = new Size(200, 48);
            btnReportes.TabIndex = 4;
            btnReportes.Text = "Reportes";
            btnReportes.TextAlign = ContentAlignment.MiddleLeft;
            btnReportes.UseVisualStyleBackColor = false;
            btnReportes.Click += BotonMenu_Click;
            // 
            // btnCitas
            // 
            btnCitas.BackColor = Color.FromArgb(250, 87, 0);
            btnCitas.Cursor = Cursors.Hand;
            btnCitas.Dock = DockStyle.Top;
            btnCitas.FlatAppearance.BorderSize = 0;
            btnCitas.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 78, 126);
            btnCitas.FlatStyle = FlatStyle.Flat;
            btnCitas.Font = new Font("Segoe UI", 11F);
            btnCitas.ForeColor = Color.White;
            btnCitas.Location = new Point(0, 144);
            btnCitas.Name = "btnCitas";
            btnCitas.Padding = new Padding(20, 0, 0, 0);
            btnCitas.Size = new Size(200, 48);
            btnCitas.TabIndex = 3;
            btnCitas.Text = "Citas";
            btnCitas.TextAlign = ContentAlignment.MiddleLeft;
            btnCitas.UseVisualStyleBackColor = false;
            btnCitas.Click += BotonMenu_Click;
            // 
            // btnMascotas
            // 
            btnMascotas.BackColor = Color.FromArgb(250, 87, 0);
            btnMascotas.Cursor = Cursors.Hand;
            btnMascotas.Dock = DockStyle.Top;
            btnMascotas.FlatAppearance.BorderSize = 0;
            btnMascotas.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 78, 126);
            btnMascotas.FlatStyle = FlatStyle.Flat;
            btnMascotas.Font = new Font("Segoe UI", 11F);
            btnMascotas.ForeColor = Color.White;
            btnMascotas.Location = new Point(0, 96);
            btnMascotas.Name = "btnMascotas";
            btnMascotas.Padding = new Padding(20, 0, 0, 0);
            btnMascotas.Size = new Size(200, 48);
            btnMascotas.TabIndex = 2;
            btnMascotas.Text = "Mascotas";
            btnMascotas.TextAlign = ContentAlignment.MiddleLeft;
            btnMascotas.UseVisualStyleBackColor = false;
            btnMascotas.Click += BotonMenu_Click;
            // 
            // btnAdoptantes
            // 
            btnAdoptantes.BackColor = Color.FromArgb(250, 87, 0);
            btnAdoptantes.Cursor = Cursors.Hand;
            btnAdoptantes.Dock = DockStyle.Top;
            btnAdoptantes.FlatAppearance.BorderSize = 0;
            btnAdoptantes.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 78, 126);
            btnAdoptantes.FlatStyle = FlatStyle.Flat;
            btnAdoptantes.Font = new Font("Segoe UI", 11F);
            btnAdoptantes.ForeColor = Color.White;
            btnAdoptantes.Location = new Point(0, 48);
            btnAdoptantes.Name = "btnAdoptantes";
            btnAdoptantes.Padding = new Padding(20, 0, 0, 0);
            btnAdoptantes.Size = new Size(200, 48);
            btnAdoptantes.TabIndex = 1;
            btnAdoptantes.Text = "Adoptantes";
            btnAdoptantes.TextAlign = ContentAlignment.MiddleLeft;
            btnAdoptantes.UseVisualStyleBackColor = false;
            btnAdoptantes.Click += BotonMenu_Click;
            // 
            // btnInicio
            // 
            btnInicio.BackColor = Color.FromArgb(250, 87, 0);
            btnInicio.Cursor = Cursors.Hand;
            btnInicio.Dock = DockStyle.Top;
            btnInicio.FlatAppearance.BorderSize = 0;
            btnInicio.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 78, 126);
            btnInicio.FlatStyle = FlatStyle.Flat;
            btnInicio.Font = new Font("Segoe UI", 11F);
            btnInicio.ForeColor = Color.White;
            btnInicio.Location = new Point(0, 0);
            btnInicio.Name = "btnInicio";
            btnInicio.Padding = new Padding(20, 0, 0, 0);
            btnInicio.Size = new Size(200, 48);
            btnInicio.TabIndex = 0;
            btnInicio.Text = "Inicio";
            btnInicio.TextAlign = ContentAlignment.MiddleLeft;
            btnInicio.UseVisualStyleBackColor = false;
            btnInicio.Click += BotonMenu_Click;
            // 
            // panelContenido
            // 
            panelContenido.BackColor = Color.FromArgb(244, 246, 248);
            panelContenido.Dock = DockStyle.Fill;
            panelContenido.Location = new Point(200, 64);
            panelContenido.Name = "panelContenido";
            panelContenido.Padding = new Padding(28);
            panelContenido.Size = new Size(800, 556);
            panelContenido.TabIndex = 0;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 620);
            Controls.Add(panelContenido);
            Controls.Add(panelMenu);
            Controls.Add(panelEncabezado);
            MinimumSize = new Size(900, 560);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Naricitas - Sistema de gestión";
            Load += MainForm_Load;
            panelEncabezado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelMenu.ResumeLayout(false);
            ResumeLayout(false);
        }

        private PictureBox pictureBox1;
        private Button button1;
        private Button btnControlMedico;
    }
}
