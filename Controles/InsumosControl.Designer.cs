namespace NaricesFriasUI.Controles
{
    partial class InsumosControl
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            pnlCardMascotas = new Panel();
            lblTotalMascotas = new Label();
            label1 = new Label();
            pnlCardConsumo = new Panel();
            lblPieCardConsumo = new Label();
            lblConsumoTotal = new Label();
            lblTituloCardConsumo = new Label();
            lblSeccionLista = new Label();
            btnCostoKilo = new Button();
            btnSincronizar = new Button();
            dgvConsumoMascotas = new DataGridView();
            colNombre = new DataGridViewTextBoxColumn();
            colEspecie = new DataGridViewTextBoxColumn();
            colRacionDiaria = new DataGridViewTextBoxColumn();
            colEstadoNotas = new DataGridViewTextBoxColumn();
            btnGuardarConsumos = new Button();
            btnActualizarDatos = new Button();
            pnlCardMascotas.SuspendLayout();
            pnlCardConsumo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvConsumoMascotas).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(49, 36);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(124, 37);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Insumos";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitulo.ForeColor = Color.DimGray;
            lblSubtitulo.Location = new Point(49, 88);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(392, 17);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Organiza la comida diaria y gestiona el consumo de los peluditos";
            // 
            // pnlCardMascotas
            // 
            pnlCardMascotas.BackColor = Color.FromArgb(234, 88, 12);
            pnlCardMascotas.Controls.Add(lblTotalMascotas);
            pnlCardMascotas.Controls.Add(label1);
            pnlCardMascotas.Location = new Point(49, 127);
            pnlCardMascotas.Name = "pnlCardMascotas";
            pnlCardMascotas.Size = new Size(329, 102);
            pnlCardMascotas.TabIndex = 2;
            // 
            // lblTotalMascotas
            // 
            lblTotalMascotas.AutoSize = true;
            lblTotalMascotas.Font = new Font("Segoe UI", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalMascotas.ForeColor = SystemColors.ButtonHighlight;
            lblTotalMascotas.Location = new Point(17, 38);
            lblTotalMascotas.Name = "lblTotalMascotas";
            lblTotalMascotas.Size = new Size(39, 47);
            lblTotalMascotas.TabIndex = 1;
            lblTotalMascotas.Text = "0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Cornsilk;
            label1.Location = new Point(17, 13);
            label1.Name = "label1";
            label1.Size = new Size(135, 25);
            label1.TabIndex = 0;
            label1.Text = "Total peluditos";
            // 
            // pnlCardConsumo
            // 
            pnlCardConsumo.BackColor = Color.FromArgb(234, 88, 12);
            pnlCardConsumo.Controls.Add(lblPieCardConsumo);
            pnlCardConsumo.Controls.Add(lblConsumoTotal);
            pnlCardConsumo.Controls.Add(lblTituloCardConsumo);
            pnlCardConsumo.Location = new Point(398, 127);
            pnlCardConsumo.Name = "pnlCardConsumo";
            pnlCardConsumo.Size = new Size(337, 102);
            pnlCardConsumo.TabIndex = 3;
            pnlCardConsumo.Paint += panel1_Paint;
            // 
            // lblPieCardConsumo
            // 
            lblPieCardConsumo.AutoSize = true;
            lblPieCardConsumo.Font = new Font("Segoe UI", 12F);
            lblPieCardConsumo.ForeColor = Color.Cornsilk;
            lblPieCardConsumo.Location = new Point(17, 79);
            lblPieCardConsumo.Name = "lblPieCardConsumo";
            lblPieCardConsumo.Size = new Size(155, 21);
            lblPieCardConsumo.TabIndex = 2;
            lblPieCardConsumo.Text = "Demanda total diaria";
            // 
            // lblConsumoTotal
            // 
            lblConsumoTotal.AutoSize = true;
            lblConsumoTotal.Font = new Font("Segoe UI", 20F);
            lblConsumoTotal.ForeColor = SystemColors.ButtonHighlight;
            lblConsumoTotal.Location = new Point(17, 38);
            lblConsumoTotal.Name = "lblConsumoTotal";
            lblConsumoTotal.Size = new Size(98, 37);
            lblConsumoTotal.TabIndex = 1;
            lblConsumoTotal.Text = "130 kg";
            lblConsumoTotal.Click += label2_Click;
            // 
            // lblTituloCardConsumo
            // 
            lblTituloCardConsumo.AutoSize = true;
            lblTituloCardConsumo.Font = new Font("Segoe UI", 12F);
            lblTituloCardConsumo.ForeColor = Color.Cornsilk;
            lblTituloCardConsumo.Location = new Point(17, 13);
            lblTituloCardConsumo.Name = "lblTituloCardConsumo";
            lblTituloCardConsumo.Size = new Size(180, 21);
            lblTituloCardConsumo.TabIndex = 0;
            lblTituloCardConsumo.Text = "Consumo total estimado";
            lblTituloCardConsumo.Click += label3_Click;
            // 
            // lblSeccionLista
            // 
            lblSeccionLista.AutoSize = true;
            lblSeccionLista.Location = new Point(49, 245);
            lblSeccionLista.Name = "lblSeccionLista";
            lblSeccionLista.Size = new Size(200, 15);
            lblSeccionLista.TabIndex = 4;
            lblSeccionLista.Text = "LISTA DE CONSUMO POR MASCOTA";
            // 
            // btnCostoKilo
            //
            btnCostoKilo.BackColor = Color.FromArgb(234, 88, 12);
            btnCostoKilo.FlatStyle = FlatStyle.Flat;
            btnCostoKilo.ForeColor = SystemColors.ControlLightLight;
            btnCostoKilo.Location = new Point(430, 235);
            btnCostoKilo.Name = "btnCostoKilo";
            btnCostoKilo.Size = new Size(190, 23);
            btnCostoKilo.TabIndex = 5;
            btnCostoKilo.Text = "Costo de Alimento por Kilo";
            btnCostoKilo.UseVisualStyleBackColor = false;
            // 
            // btnSincronizar
            // 
            btnSincronizar.BackColor = Color.FromArgb(255, 192, 128);
            btnSincronizar.FlatStyle = FlatStyle.Flat;
            btnSincronizar.ForeColor = Color.FromArgb(30, 30, 30);
            btnSincronizar.Location = new Point(633, 235);
            btnSincronizar.Name = "btnSincronizar";
            btnSincronizar.Size = new Size(102, 23);
            btnSincronizar.TabIndex = 6;
            btnSincronizar.Text = "Cargar datos";
            btnSincronizar.UseVisualStyleBackColor = false;
            btnSincronizar.Click += BtnActualizarDatos_Click;
            // 
            // dgvConsumoMascotas
            // 
            dgvConsumoMascotas.AllowUserToAddRows = false;
            dgvConsumoMascotas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvConsumoMascotas.BackgroundColor = SystemColors.ControlLightLight;
            dgvConsumoMascotas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvConsumoMascotas.Columns.AddRange(new DataGridViewColumn[] { colNombre, colEspecie, colRacionDiaria, colEstadoNotas });
            dgvConsumoMascotas.Location = new Point(49, 263);
            dgvConsumoMascotas.Name = "dgvConsumoMascotas";
            dgvConsumoMascotas.RowHeadersVisible = false;
            dgvConsumoMascotas.Size = new Size(686, 150);
            dgvConsumoMascotas.TabIndex = 7;
            // 
            // colNombre
            // 
            colNombre.HeaderText = "Nombre";
            colNombre.Name = "colNombre";
            // 
            // colEspecie
            // 
            colEspecie.HeaderText = "Especie";
            colEspecie.Name = "colEspecie";
            // 
            // colRacionDiaria
            // 
            colRacionDiaria.HeaderText = "Ración Diaria";
            colRacionDiaria.Name = "colRacionDiaria";
            // 
            // colEstadoNotas
            // 
            colEstadoNotas.HeaderText = "Estado /Notas";
            colEstadoNotas.Name = "colEstadoNotas";
            // 
            // btnGuardarConsumos
            // 
            btnGuardarConsumos.BackColor = Color.FromArgb(234, 88, 12);
            btnGuardarConsumos.FlatStyle = FlatStyle.Flat;
            btnGuardarConsumos.ForeColor = Color.Cornsilk;
            btnGuardarConsumos.Location = new Point(545, 430);
            btnGuardarConsumos.Name = "btnGuardarConsumos";
            btnGuardarConsumos.Size = new Size(75, 23);
            btnGuardarConsumos.TabIndex = 8;
            btnGuardarConsumos.Text = "Guardar Consumos";
            btnGuardarConsumos.UseVisualStyleBackColor = false;
            // 
            // btnActualizarDatos
            // 
            btnActualizarDatos.BackColor = Color.FromArgb(250, 212, 180);
            btnActualizarDatos.FlatStyle = FlatStyle.Flat;
            btnActualizarDatos.ForeColor = Color.Black;
            btnActualizarDatos.Location = new Point(625, 430);
            btnActualizarDatos.Name = "btnActualizarDatos";
            btnActualizarDatos.Size = new Size(110, 23);
            btnActualizarDatos.TabIndex = 9;
            btnActualizarDatos.Text = "Actualizar Datos";
            btnActualizarDatos.UseVisualStyleBackColor = false;
            // 
            // InsumosControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(253, 232, 215);
            Controls.Add(btnActualizarDatos);
            Controls.Add(btnGuardarConsumos);
            Controls.Add(dgvConsumoMascotas);
            Controls.Add(btnSincronizar);
            Controls.Add(btnCostoKilo);
            Controls.Add(lblSeccionLista);
            Controls.Add(pnlCardConsumo);
            Controls.Add(pnlCardMascotas);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblTitulo);
            Name = "InsumosControl";
            Size = new Size(819, 469);
            Load += InsumosControl_Load;
            pnlCardMascotas.ResumeLayout(false);
            pnlCardMascotas.PerformLayout();
            pnlCardConsumo.ResumeLayout(false);
            pnlCardConsumo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvConsumoMascotas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblSubtitulo;
        private Panel pnlCardMascotas;
        private Label lblTotalMascotas;
        private Label label1;
        private Panel pnlCardConsumo;
        private Label lblConsumoTotal;
        private Label lblTituloCardConsumo;
        private Label lblPieCardConsumo;
        private Label lblSeccionLista;
        private Button btnCostoKilo;
        private Button btnSincronizar;
        private DataGridView dgvConsumoMascotas;
        private DataGridViewTextBoxColumn colNombre;
        private DataGridViewTextBoxColumn colEspecie;
        private DataGridViewTextBoxColumn colRacionDiaria;
        private DataGridViewTextBoxColumn colEstadoNotas;
        private Button btnGuardarConsumos;
        private Button btnActualizarDatos;
    }
}
