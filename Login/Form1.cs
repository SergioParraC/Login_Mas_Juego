using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Fachada;
using Modelo;

namespace Login
{
    public partial class Form1 : Form
    {
        private ValUsuario val = new ValUsuario();
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonAceptar_Click(object sender, EventArgs e)
        {

            string username = textBoxUsuario.Text;
            string contrasena = textBoxConstrasegna.Text;
            string mensaje = val.Acceso(username, contrasena);
            if (mensaje.Length > 0)
            {
                MessageBox.Show(mensaje);
            }
            else
            {
                MessageBox.Show("¡Inicio de sesión exitoso!");
                Sesion.UsuarioActual = username;
                For_Main main = new For_Main();
                main.Show();
                this.Hide();
            }
        }

        private void buttonSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void checkBoxMostrar_CheckedChanged(object sender, EventArgs e)
        {
            if(checkBoxMostrar.Checked)
            {
                textBoxConstrasegna.UseSystemPasswordChar = false;
            }
            else
            {
                textBoxConstrasegna.UseSystemPasswordChar = true;
            }
        }

        private void linkLabelCrearUsuario_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            For_CrearUsuario crearUsuario = new For_CrearUsuario();
            crearUsuario.Show();
        }
    }
}
