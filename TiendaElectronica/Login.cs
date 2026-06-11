using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TiendaElectronica
{
    public partial class Login : Form
    {
        Usuarios Valido = new Usuarios();

        public Login()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text;
            string contraseña = txtContraseña.Text;

            if (usuario == Valido.Nombre && contraseña == Valido.Contraseña)
            {
                MessageBox.Show("¡Inicio de sesión correcto! \n¡Bienvenido!");
                Ventas ventanaPrincipal = new Ventas();
                ventanaPrincipal.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.");
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            txtUsuario.Text = "";
            txtContraseña.Text = "";
            txtUsuario.Focus();
        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
