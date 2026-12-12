namespace NaricesFriasUI.Controles
{
    partial class Controlmedico
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            lblResumenSalud = new Label();
            label1 = new Label();
            pnlCuidado = new Panel();
            panel2 = new Panel();
            panel3 = new Panel();
            lblTitCuidado = new Label();
            lblEnfermosHoy = new Label();
            lblSubEnfermos = new Label();
            lblDetalleCuidado = new Label();
            btnRegistrarAtencion = new Button();
            lblTitTratamiento = new Label();
            lblDiasEvaluados = new Label();
            lblSubEvaluacion = new Label();
            lblPromedioConsultas = new Label();
            btnVerMedicinas = new Button();
            lblTitEstado = new Label();
            lblEstadoGeneral = new Label();
            lblSubEmergencias = new Label();
            lblDetalleEstado = new Label();
            btnVerHistorial = new Button();
            btnActualizar = new Button();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlCuidado.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._5fb968d1_ee0e_4be9_b8ba_a51037b10230;
            pictureBox1.Location = new Point(12, 20);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(76, 79);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.FromArgb(31, 58, 95);
            lblTitulo.Location = new Point(101, 20);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(282, 32);
            lblTitulo.TabIndex = 2;
            lblTitulo.Text = "Control Médico y Salud";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.ForeColor = Color.FromArgb(80, 80, 80);
            lblSubtitulo.Location = new Point(101, 52);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(337, 15);
            lblSubtitulo.TabIndex = 3;
            lblSubtitulo.Text = "Saber cómo están los peluditos en tratamiento y qué necesitan";
            // 
            // lblResumenSalud
            // 
            lblResumenSalud.AutoSize = true;
            lblResumenSalud.BackColor = Color.FromArgb(255, 240, 225);
            lblResumenSalud.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResumenSalud.Location = new Point(101, 84);
            lblResumenSalud.Name = "lblResumenSalud";
            lblResumenSalud.Size = new Size(194, 15);
            lblResumenSalud.TabIndex = 0;
            lblResumenSalud.Text = "5 peluditos en tratamiento hoy  |  ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(255, 240, 225);
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Green;
            label1.Location = new Point(291, 84);
            label1.Name = "label1";
            label1.Size = new Size(92, 15);
            label1.TabIndex = 4;
            label1.Text = "¡Pico superado!";
            // 
            // pnlCuidado
            // 
            pnlCuidado.BackColor = Color.White;
            pnlCuidado.Controls.Add(pictureBox2);
            pnlCuidado.Controls.Add(btnRegistrarAtencion);
            pnlCuidado.Controls.Add(lblDetalleCuidado);
            pnlCuidado.Controls.Add(lblSubEnfermos);
            pnlCuidado.Controls.Add(lblEnfermosHoy);
            pnlCuidado.Controls.Add(lblTitCuidado);
            pnlCuidado.Location = new Point(12, 122);
            pnlCuidado.Name = "pnlCuidado";
            pnlCuidado.Size = new Size(230, 290);
            pnlCuidado.TabIndex = 5;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(pictureBox3);
            panel2.Controls.Add(btnVerMedicinas);
            panel2.Controls.Add(lblPromedioConsultas);
            panel2.Controls.Add(lblSubEvaluacion);
            panel2.Controls.Add(lblDiasEvaluados);
            panel2.Controls.Add(lblTitTratamiento);
            panel2.Location = new Point(279, 122);
            panel2.Name = "panel2";
            panel2.Size = new Size(230, 290);
            panel2.TabIndex = 6;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(pictureBox4);
            panel3.Controls.Add(btnVerHistorial);
            panel3.Controls.Add(lblDetalleEstado);
            panel3.Controls.Add(lblSubEmergencias);
            panel3.Controls.Add(lblEstadoGeneral);
            panel3.Controls.Add(lblTitEstado);
            panel3.Location = new Point(539, 122);
            panel3.Name = "panel3";
            panel3.Size = new Size(230, 290);
            panel3.TabIndex = 6;
            // 
            // lblTitCuidado
            // 
            lblTitCuidado.AutoSize = true;
            lblTitCuidado.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitCuidado.ForeColor = Color.FromArgb(31, 58, 95);
            lblTitCuidado.Location = new Point(44, 15);
            lblTitCuidado.Name = "lblTitCuidado";
            lblTitCuidado.Size = new Size(147, 15);
            lblTitCuidado.TabIndex = 0;
            lblTitCuidado.Text = "PELUDITOS EN CUIDADO";
            // 
            // lblEnfermosHoy
            // 
            lblEnfermosHoy.AutoSize = true;
            lblEnfermosHoy.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            lblEnfermosHoy.ForeColor = Color.FromArgb(31, 58, 95);
            lblEnfermosHoy.Location = new Point(89, 110);
            lblEnfermosHoy.Name = "lblEnfermosHoy";
            lblEnfermosHoy.Size = new Size(50, 59);
            lblEnfermosHoy.TabIndex = 1;
            lblEnfermosHoy.Text = "5";
            // 
            // lblSubEnfermos
            // 
            lblSubEnfermos.AutoSize = true;
            lblSubEnfermos.Font = new Font("Segoe UI", 10F);
            lblSubEnfermos.ForeColor = Color.FromArgb(60, 60, 60);
            lblSubEnfermos.Location = new Point(38, 184);
            lblSubEnfermos.Name = "lblSubEnfermos";
            lblSubEnfermos.Size = new Size(153, 19);
            lblSubEnfermos.TabIndex = 2;
            lblSubEnfermos.Text = "peluditos enfermos hoy";
            // 
            // lblDetalleCuidado
            // 
            lblDetalleCuidado.AutoSize = true;
            lblDetalleCuidado.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDetalleCuidado.ForeColor = Color.FromArgb(110, 110, 110);
            lblDetalleCuidado.Location = new Point(18, 213);
            lblDetalleCuidado.Name = "lblDetalleCuidado";
            lblDetalleCuidado.Size = new Size(195, 13);
            lblDetalleCuidado.TabIndex = 3;
            lblDetalleCuidado.Text = "3 en recuperación · 2 en observación";
            // 
            // btnRegistrarAtencion
            // 
            btnRegistrarAtencion.BackColor = Color.FromArgb(250, 87, 0);
            btnRegistrarAtencion.FlatStyle = FlatStyle.Flat;
            btnRegistrarAtencion.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrarAtencion.ForeColor = Color.White;
            btnRegistrarAtencion.Location = new Point(18, 239);
            btnRegistrarAtencion.Name = "btnRegistrarAtencion";
            btnRegistrarAtencion.Size = new Size(195, 38);
            btnRegistrarAtencion.TabIndex = 4;
            btnRegistrarAtencion.Text = "+ Registrar atención";
            btnRegistrarAtencion.UseVisualStyleBackColor = false;
            // 
            // lblTitTratamiento
            // 
            lblTitTratamiento.AutoSize = true;
            lblTitTratamiento.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitTratamiento.ForeColor = Color.FromArgb(31, 58, 95);
            lblTitTratamiento.Location = new Point(40, 15);
            lblTitTratamiento.Name = "lblTitTratamiento";
            lblTitTratamiento.Size = new Size(167, 15);
            lblTitTratamiento.TabIndex = 5;
            lblTitTratamiento.Text = "TRATAMIENTO Y MEDICINAS";
            // 
            // lblDiasEvaluados
            // 
            lblDiasEvaluados.AutoSize = true;
            lblDiasEvaluados.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            lblDiasEvaluados.ForeColor = Color.FromArgb(31, 58, 95);
            lblDiasEvaluados.Location = new Point(44, 110);
            lblDiasEvaluados.Name = "lblDiasEvaluados";
            lblDiasEvaluados.Size = new Size(143, 59);
            lblDiasEvaluados.TabIndex = 5;
            lblDiasEvaluados.Text = "4 días";
            // 
            // lblSubEvaluacion
            // 
            lblSubEvaluacion.AutoSize = true;
            lblSubEvaluacion.Font = new Font("Segoe UI", 10F);
            lblSubEvaluacion.ForeColor = Color.FromArgb(60, 60, 60);
            lblSubEvaluacion.Location = new Point(44, 184);
            lblSubEvaluacion.Name = "lblSubEvaluacion";
            lblSubEvaluacion.Size = new Size(139, 19);
            lblSubEvaluacion.TabIndex = 5;
            lblSubEvaluacion.Text = "en evaluación médica";
            // 
            // lblPromedioConsultas
            // 
            lblPromedioConsultas.AutoSize = true;
            lblPromedioConsultas.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPromedioConsultas.ForeColor = Color.FromArgb(110, 110, 110);
            lblPromedioConsultas.Location = new Point(27, 213);
            lblPromedioConsultas.Name = "lblPromedioConsultas";
            lblPromedioConsultas.Size = new Size(160, 13);
            lblPromedioConsultas.TabIndex = 5;
            lblPromedioConsultas.Text = "Promedio: 1.5 consultas al día";
            // 
            // btnVerMedicinas
            // 
            btnVerMedicinas.BackColor = Color.FromArgb(250, 87, 0);
            btnVerMedicinas.FlatStyle = FlatStyle.Flat;
            btnVerMedicinas.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVerMedicinas.ForeColor = Color.White;
            btnVerMedicinas.Location = new Point(12, 239);
            btnVerMedicinas.Name = "btnVerMedicinas";
            btnVerMedicinas.Size = new Size(195, 38);
            btnVerMedicinas.TabIndex = 5;
            btnVerMedicinas.Text = "Ver medicinas y recetas";
            btnVerMedicinas.UseVisualStyleBackColor = false;
            // 
            // lblTitEstado
            // 
            lblTitEstado.AutoSize = true;
            lblTitEstado.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitEstado.ForeColor = Color.FromArgb(31, 58, 95);
            lblTitEstado.Location = new Point(62, 15);
            lblTitEstado.Name = "lblTitEstado";
            lblTitEstado.Size = new Size(107, 15);
            lblTitEstado.TabIndex = 6;
            lblTitEstado.Text = "ESTADO GENERAL";
            // 
            // lblEstadoGeneral
            // 
            lblEstadoGeneral.AutoSize = true;
            lblEstadoGeneral.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblEstadoGeneral.ForeColor = Color.FromArgb(31, 58, 95);
            lblEstadoGeneral.Location = new Point(23, 122);
            lblEstadoGeneral.Name = "lblEstadoGeneral";
            lblEstadoGeneral.Size = new Size(180, 32);
            lblEstadoGeneral.TabIndex = 6;
            lblEstadoGeneral.Text = "CONTROLADO";
            // 
            // lblSubEmergencias
            // 
            lblSubEmergencias.AutoSize = true;
            lblSubEmergencias.Font = new Font("Segoe UI", 10F);
            lblSubEmergencias.ForeColor = Color.FromArgb(60, 60, 60);
            lblSubEmergencias.Location = new Point(43, 184);
            lblSubEmergencias.Name = "lblSubEmergencias";
            lblSubEmergencias.Size = new Size(151, 19);
            lblSubEmergencias.TabIndex = 6;
            lblSubEmergencias.Text = "Sin emergencias graves";
            // 
            // lblDetalleEstado
            // 
            lblDetalleEstado.AutoSize = true;
            lblDetalleEstado.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDetalleEstado.ForeColor = Color.FromArgb(110, 110, 110);
            lblDetalleEstado.Location = new Point(44, 213);
            lblDetalleEstado.Name = "lblDetalleEstado";
            lblDetalleEstado.Size = new Size(150, 13);
            lblDetalleEstado.TabIndex = 6;
            lblDetalleEstado.Text = "Pico de contagios superado";
            // 
            // btnVerHistorial
            // 
            btnVerHistorial.BackColor = Color.FromArgb(250, 87, 0);
            btnVerHistorial.FlatStyle = FlatStyle.Flat;
            btnVerHistorial.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVerHistorial.ForeColor = Color.White;
            btnVerHistorial.Location = new Point(23, 239);
            btnVerHistorial.Name = "btnVerHistorial";
            btnVerHistorial.Size = new Size(195, 38);
            btnVerHistorial.TabIndex = 6;
            btnVerHistorial.Text = "Ver historial clínico";
            btnVerHistorial.UseVisualStyleBackColor = false;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.White;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("Segoe UI", 9.5F);
            btnActualizar.Location = new Point(674, 418);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(95, 32);
            btnActualizar.TabIndex = 7;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.Gemini_Generated_Image_h4hwzgh4hwzgh4hw;
            pictureBox2.Location = new Point(57, 53);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(106, 63);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 5;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.Gemini_Generated_Image_h4hwzgh4hwzgh4hw__1_;
            pictureBox3.Location = new Point(65, 53);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(106, 63);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 6;
            pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.Gemini_Generated_Image_h4hwzgh4hwzgh4hw__2_;
            pictureBox4.Location = new Point(63, 53);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(106, 63);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 7;
            pictureBox4.TabStop = false;
            // 
            // Controlmedico
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(253, 232, 215);
            ClientSize = new Size(913, 450);
            Controls.Add(btnActualizar);
            Controls.Add(panel2);
            Controls.Add(panel3);
            Controls.Add(pnlCuidado);
            Controls.Add(label1);
            Controls.Add(lblResumenSalud);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblTitulo);
            Controls.Add(pictureBox1);
            ForeColor = Color.FromArgb(31, 58, 95);
            Name = "Controlmedico";
            Text = "Controlmedico";
            Load += Controlmedico_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlCuidado.ResumeLayout(false);
            pnlCuidado.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private PictureBox pictureBox1;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblResumenSalud;
        private Label label1;
        private Panel pnlCuidado;
        private Panel panel2;
        private Panel panel3;
        private Label lblSubEnfermos;
        private Label lblEnfermosHoy;
        private Label lblTitCuidado;
        private Label lblDetalleCuidado;
        private Button btnRegistrarAtencion;
        private Label lblDiasEvaluados;
        private Label lblTitTratamiento;
        private Button btnVerMedicinas;
        private Label lblPromedioConsultas;
        private Label lblSubEvaluacion;
        private Label lblTitEstado;
        private Button btnVerHistorial;
        private Label lblDetalleEstado;
        private Label lblSubEmergencias;
        private Label lblEstadoGeneral;
        private Button btnActualizar;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
    }
}