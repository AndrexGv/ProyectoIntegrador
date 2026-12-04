using System;
using System.Windows.Forms;
using NaricesFriasUI.Controles.Datos;

namespace NaricesFriasUI.Forms
{
    public partial class LoginForm : Form
    {
        public string UsuarioSeleccionado { get; private set; }
        public string RolSeleccionado { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            cboRol.SelectedIndex = 0;
            ActiveControl = txtUsuario;
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text;

            if (usuario == "")
            {
                MostrarAviso("Escribe tu usuario.", txtUsuario);
                return;
            }

            if (clave == "")
            {
                MostrarAviso("Escribe tu contraseña.", txtClave);
                return;
            }

            try
            {
                UsuarioDatos datos = new UsuarioDatos();
                string rolReal = datos.ValidarLogin(usuario, clave);

                if (rolReal == "")
                {
                    MostrarAviso("Nombre o contraseña incorrectos.", txtClave);
                    return;
                }

                string rolElegido = cboRol.SelectedItem?.ToString() ?? "";
                if (rolReal != rolElegido)
                {
                    MostrarAviso($"Tu cuenta tiene rol de {rolReal}, no de {rolElegido}.", cboRol);
                    return;
                }

                UsuarioSeleccionado = usuario;
                RolSeleccionado = rolReal;
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar con la base de datos: " + ex.Message);
            }
        }

        private void chkMostrar_CheckedChanged(object sender, EventArgs e)
        {
            txtClave.UseSystemPasswordChar = !chkMostrar.Checked;
        }

        private void LimpiarAviso(object sender, EventArgs e)
        {
            lblMensaje.Text = "";
        }

        private void MostrarAviso(string mensaje, Control campo)
        {
            lblMensaje.Text = mensaje;
            campo.Focus();
        }

        private void cboRol_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}