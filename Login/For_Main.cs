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
    public partial class For_Main : Form
    {
        private int velocidad;
        private PictureBox[] road = new PictureBox[8];
        private int puntaje = 0;
        private ValUsuario val = new ValUsuario();
        private int puntajeMasAlto = 0;
        private string usuarioTop = "";
        public For_Main()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            timerMovimientoPista.Stop();
            timerCarroAzulCl.Stop();
            timerCarroAzulOsc.Stop();
            timerCarroAmarillo.Stop();
            

            DialogResult result = MessageBox.Show("El puntaje mas alto es del usuario " + usuarioTop + "\nPuntaje: "+puntajeMasAlto + "\n\n" + "¿Deseas salir?", "Salir",
            MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

            if (result == DialogResult.OK)
            {
                this.Close();
                Form1 login = new Form1();
                login.Show();
            }
            else if (result == DialogResult.Cancel)
            {
                timerMovimientoPista.Start();
                timerCarroAzulCl.Start();
                timerCarroAzulOsc.Start();
                timerCarroAmarillo.Start();
            }
            else if (result == DialogResult.None)
            {
                timerMovimientoPista.Start();
                timerCarroAzulCl.Start();
                timerCarroAzulOsc.Start();
                timerCarroAmarillo.Start();
            }
        }

        private void For_Main_Load(object sender, EventArgs e)
        {
            velocidad = 3;
            road[0] = pictureBox1;
            road[1] = pictureBox2;
            road[2] = pictureBox3;
            road[3] = pictureBox4;
            road[4] = pictureBox5;
            road[5] = pictureBox6;
            road[6] = pictureBox7;
            road[7] = pictureBox8;
            (usuarioTop, puntajeMasAlto) = val.ConsultarTopUsuario();
        }

        private void timerMovimientoPista_Tick(object sender, EventArgs e)
        {
            foreach (PictureBox pista in road)
            {
                pista.Top += velocidad;
                if (pista.Top >= this.Height)
                {
                    pista.Top = -pista.Height;
                }
            }
        }

        private void For_Main_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Right)
            {
                timerLadoDerecho.Start();
            }
            if (e.KeyCode == Keys.Left)
            {
                timerLadoIzquierdo.Start();
            }
            if (puntaje > 10 && puntaje < 30)
            {
                velocidad = 5;
            }
            if (puntaje > 30 && puntaje < 50)
            {
                velocidad = 6;
            }
            if (puntaje > 50 && puntaje < 100)
            {
                velocidad = 7;
            }
            if (puntaje > 100)
            {
                velocidad = 8;
            }

            labelVelocidad.Text = "Velocidad: " + velocidad.ToString();
            if (pictureBoxCarro.Bounds.IntersectsWith(pictureBoxCarro1.Bounds))
            {
                endGame();
            }
            if (pictureBoxCarro.Bounds.IntersectsWith(pictureBoxCarro2.Bounds))
            {
                endGame();
            }
            if (pictureBoxCarro.Bounds.IntersectsWith(pictureBoxCarro3.Bounds))
            {
                endGame();
            }
        }
        private void endGame()
        {
            timerMovimientoPista.Stop();
            timerCarroAzulCl.Stop();
            timerCarroAzulOsc.Stop();
            timerCarroAmarillo.Stop();
            buttonReiniciar.Visible = true;
            labelFinJuego.Visible = true;
            if (puntaje > puntajeMasAlto)
            {
                MessageBox.Show("¡Nuevo puntaje más alto!\nPuntaje: " + puntaje.ToString(), "Felicidades", MessageBoxButtons.OK, MessageBoxIcon.Information);
                val.GuardarNuevoPuntaje(Sesion.UsuarioActual, puntaje);
            }
        }
        private void timerLadoDerecho_Tick(object sender, EventArgs e)
        {
            if (pictureBoxCarro.Location.X < 290)
            {
                pictureBoxCarro.Left += 5;
            }
        }

        private void timerLadoIzquierdo_Tick(object sender, EventArgs e)
        {
            if (pictureBoxCarro.Location.X > 0)
            {
                pictureBoxCarro.Left -= 5;
            }
        }

        private void For_Main_KeyUp(object sender, KeyEventArgs e)
        {
            timerLadoDerecho.Stop();
            timerLadoIzquierdo.Stop();
        }
        private void timerCarroAmarillo_Tick(object sender, EventArgs e)
        {
            pictureBoxCarro1.Top += velocidad / 2;
            if (pictureBoxCarro1.Top > this.Height)
            {
                puntaje += 1;
                labelPuntaje.Text = "Puntaje: " + puntaje.ToString();
                Random rnd = new Random();
                double num = rnd.NextDouble();
                pictureBoxCarro1.Top = -(Convert.ToInt32(Math.Ceiling(num * 200)));
                pictureBoxCarro1.Left = Convert.ToInt32(Math.Ceiling(num * 116));
            }
        }

        private void timerCarroAzulOsc_Tick(object sender, EventArgs e)
        {
            pictureBoxCarro2.Top += velocidad / 2;
            if (pictureBoxCarro2.Top > this.Height)
            {
                puntaje += 1;
                labelPuntaje.Text = "Puntaje: " + puntaje.ToString();
                Random rnd = new Random();
                double num = rnd.NextDouble();
                pictureBoxCarro2.Top = -(Convert.ToInt32(Math.Ceiling(num * 200)));
                pictureBoxCarro2.Left = Convert.ToInt32(Math.Ceiling(num * 116) + 116);
            }
        }

        private void timerCarroAzulCl_Tick(object sender, EventArgs e)
        {
            pictureBoxCarro3.Top += velocidad / 2;
            if (pictureBoxCarro3.Top > this.Height)
            {
                puntaje += 1;
                labelPuntaje.Text = "Puntaje: " + puntaje.ToString();
                Random rnd = new Random();
                double num = rnd.NextDouble();
                pictureBoxCarro3.Top = -(Convert.ToInt32(Math.Ceiling(num * 200)));
                pictureBoxCarro3.Left = Convert.ToInt32(Math.Ceiling(num * 116) + 200);
            }
        }

        private void buttonReiniciar_Click(object sender, EventArgs e)
        {
            puntaje = 0;
            this.Controls.Clear();
            InitializeComponent();
            For_Main_Load(sender, e);
        }

        private void For_Main_FormClosed(object sender, FormClosedEventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
        }
    }
}
