using System.Drawing;
using System.Windows.Forms;

namespace NaricesFriasUI.Forms
{
    partial class LoginForm
    {
        /// <summary>
        ///  Variable del diseñador.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Libera los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si se deben liberar los recursos administrados; si no, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        ///  Este método lo genera el Diseñador. Los colores, tamaños y textos se cambian
        ///  desde la ventana Propiedades; si el Diseñador no abre, también se pueden
        ///  editar aquí a mano (el color de fondo está en la sección "LoginForm", abajo).
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            lblLema = new Label();
            panelTarjeta = new Panel();
            btnIngresar = new Button();
            lblMensaje = new Label();
            cboRol = new ComboBox();
            lblRol = new Label();
            chkMostrar = new CheckBox();
            txtClave = new TextBox();
            lblClave = new Label();
            txtUsuario = new TextBox();
            lblUsuario = new Label();
            lblBienvenida = new Label();
            lblAyuda = new Label();
            pictureBox1 = new PictureBox();
            panelTarjeta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblLema
            // 
            lblLema.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLema.ForeColor = Color.FromArgb(250, 87, 0);
            lblLema.Location = new Point(0, 85);
            lblLema.Name = "lblLema";
            lblLema.Size = new Size(420, 24);
            lblLema.TabIndex = 1;
            lblLema.Text = "Sistema de gestión";
            lblLema.TextAlign = ContentAlignment.MiddleCenter;
            lblLema.Click += lblLema_Click;
            // 
            // panelTarjeta
            // 
            panelTarjeta.BackColor = Color.White;
            panelTarjeta.Controls.Add(btnIngresar);
            panelTarjeta.Controls.Add(lblMensaje);
            panelTarjeta.Controls.Add(cboRol);
            panelTarjeta.Controls.Add(lblRol);
            panelTarjeta.Controls.Add(chkMostrar);
            panelTarjeta.Controls.Add(txtClave);
            panelTarjeta.Controls.Add(lblClave);
            panelTarjeta.Controls.Add(txtUsuario);
            panelTarjeta.Controls.Add(lblUsuario);
            panelTarjeta.Controls.Add(lblBienvenida);
            panelTarjeta.Location = new Point(40, 112);
            panelTarjeta.Name = "panelTarjeta";
            panelTarjeta.Size = new Size(340, 385);
            panelTarjeta.TabIndex = 2;
            // 
            // btnIngresar
            // 
            btnIngresar.BackColor = Color.FromArgb(250, 87, 0);
            btnIngresar.Cursor = Cursors.Hand;
            btnIngresar.FlatAppearance.BorderSize = 0;
            btnIngresar.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 90, 154);
            btnIngresar.FlatStyle = FlatStyle.Flat;
            btnIngresar.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnIngresar.ForeColor = Color.White;
            btnIngresar.Location = new Point(24, 330);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(292, 42);
            btnIngresar.TabIndex = 9;
            btnIngresar.Text = "Ingresar";
            btnIngresar.UseVisualStyleBackColor = false;
            btnIngresar.Click += btnIngresar_Click;
            // 
            // lblMensaje
            // 
            lblMensaje.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMensaje.ForeColor = Color.FromArgb(178, 34, 34);
            lblMensaje.Location = new Point(24, 282);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(292, 45);
            lblMensaje.TabIndex = 8;
            // 
            // cboRol
            // 
            cboRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRol.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboRol.FormattingEnabled = true;
            cboRol.Items.AddRange(new object[] { "Administrador", "Voluntario" });
            cboRol.Location = new Point(24, 242);
            cboRol.Name = "cboRol";
            cboRol.Size = new Size(292, 27);
            cboRol.TabIndex = 7;
            // 
            // lblRol
            // 
            lblRol.AutoSize = true;
            lblRol.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRol.ForeColor = Color.FromArgb(34, 43, 54);
            lblRol.Location = new Point(24, 220);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(28, 19);
            lblRol.TabIndex = 6;
            lblRol.Text = "Rol";
            // 
            // chkMostrar
            // 
            chkMostrar.AutoSize = true;
            chkMostrar.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkMostrar.ForeColor = Color.FromArgb(92, 102, 114);
            chkMostrar.Location = new Point(24, 188);
            chkMostrar.Name = "chkMostrar";
            chkMostrar.Size = new Size(128, 19);
            chkMostrar.TabIndex = 5;
            chkMostrar.Text = "Mostrar contraseña";
            chkMostrar.UseVisualStyleBackColor = true;
            chkMostrar.CheckedChanged += chkMostrar_CheckedChanged;
            // 
            // txtClave
            // 
            txtClave.BorderStyle = BorderStyle.FixedSingle;
            txtClave.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtClave.Location = new Point(24, 152);
            txtClave.Name = "txtClave";
            txtClave.Size = new Size(292, 26);
            txtClave.TabIndex = 4;
            txtClave.UseSystemPasswordChar = true;
            txtClave.TextChanged += LimpiarAviso;
            // 
            // lblClave
            // 
            lblClave.AutoSize = true;
            lblClave.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblClave.ForeColor = Color.FromArgb(34, 43, 54);
            lblClave.Location = new Point(24, 130);
            lblClave.Name = "lblClave";
            lblClave.Size = new Size(79, 19);
            lblClave.TabIndex = 3;
            lblClave.Text = "Contraseña";
            // 
            // txtUsuario
            // 
            txtUsuario.BorderStyle = BorderStyle.FixedSingle;
            txtUsuario.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsuario.Location = new Point(24, 88);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(292, 26);
            txtUsuario.TabIndex = 2;
            txtUsuario.TextChanged += LimpiarAviso;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUsuario.ForeColor = Color.FromArgb(34, 43, 54);
            lblUsuario.Location = new Point(24, 66);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(56, 19);
            lblUsuario.TabIndex = 1;
            lblUsuario.Text = "Usuario";
            // 
            // lblBienvenida
            // 
            lblBienvenida.AutoSize = true;
            lblBienvenida.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBienvenida.ForeColor = Color.FromArgb(31, 58, 95);
            lblBienvenida.Location = new Point(24, 20);
            lblBienvenida.Name = "lblBienvenida";
            lblBienvenida.Size = new Size(211, 25);
            lblBienvenida.TabIndex = 0;
            lblBienvenida.Text = "Te damos la bienvenida";
            // 
            // lblAyuda
            // 
            lblAyuda.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAyuda.ForeColor = Color.FromArgb(92, 102, 114);
            lblAyuda.Location = new Point(0, 500);
            lblAyuda.Name = "lblAyuda";
            lblAyuda.Size = new Size(420, 20);
            lblAyuda.TabIndex = 3;
            lblAyuda.Text = "¿Problemas para entrar? Habla con el administrador.";
            lblAyuda.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(40, 32);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(340, 50);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // LoginForm
            // 
            AcceptButton = btnIngresar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(253, 232, 215);
            ClientSize = new Size(420, 540);
            Controls.Add(pictureBox1);
            Controls.Add(lblAyuda);
            Controls.Add(panelTarjeta);
            Controls.Add(lblLema);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Naricitas - Iniciar sesión";
            Load += LoginForm_Load;
            panelTarjeta.ResumeLayout(false);
            panelTarjeta.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblMarca;
        private Label lblLema;
        private Panel panelTarjeta;
        private Label lblBienvenida;
        private Label lblUsuario;
        private TextBox txtUsuario;
        private Label lblClave;
        private TextBox txtClave;
        private CheckBox chkMostrar;
        private Label lblRol;
        private ComboBox cboRol;
        private Label lblMensaje;
        private Button btnIngresar;
        private Label lblAyuda;
        private PictureBox pictureBox1;
    }
}
