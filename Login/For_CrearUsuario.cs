using Fachada;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Login
{
    public partial class For_CrearUsuario : Form
    {
        public For_CrearUsuario()
        {
            InitializeComponent();
        }
        private ValUsuario val = new ValUsuario();
        private void buttonCrear_Click(object sender, EventArgs e)
        {
            if (textBoxUsuario.Text == "" || textBoxContrasegna1.Text == "" || textBoxContrasegna2.Text == "")
            {
                MessageBox.Show("Por favor, complete todos los campos.");
                return;
            }
            if (textBoxContrasegna1.Text != textBoxContrasegna2.Text)
            {
                MessageBox.Show("Las Constraseñas no son iguales");
                return;
            }
            string validarUsername = val.ValidarNombreUsuario(textBoxUsuario.Text);
            if (validarUsername.Length > 0)
            {
                MessageBox.Show(validarUsername);
                return;
            }
            else
            {
                string resultado = val.CrearUsuario(textBoxUsuario.Text, textBoxContrasegna1.Text);
                MessageBox.Show(resultado);
                this.Close();
            }
        }
    }
}
