using System;
using System.Windows.Forms;
using System.Drawing;

namespace Pong
{
    public class VentanaJuego : Form
    {
        #region propiedades
        private Pelota pelota;
        private Timer timer;
        private Menu menu;
        private Partida partida;
        private int width;
        private int height;
        #endregion
        #region funciones
        public VentanaJuego()
        {
            this.Text = "Mi primer juego Pong";
            width = 800;
            height = 600;
            this.ClientSize = new Size(width, height);

            this.MouseClick += VentanaJuego_MouseClick;
            this.KeyDown += VentanaJuego_KeyDown;
            this.BackColor = Color.White;
            this.DoubleBuffered = true;

            menu = new Menu(width, height, "img/Play.png", "img/Quit.png");
            pelota = new Pelota("img/Pelota.png", 200, 200, 50, 50, 1, 1);
            partida = new Partida(6);

            this.Paint += Dibujar;

            timer = new Timer();
            timer.Interval = 16;
            timer.Tick += Actualizar;
            timer.Start();
        }

        private void VentanaJuego_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                menu.CP = false;
                this.Invalidate();
            }
        }

        private void Dibujar(object sender, PaintEventArgs e)
        {
            if (!menu.CP)
            {
                menu.Dibujar(e.Graphics);
            }
            else
            {
                pelota.Dibujar(e.Graphics);
            }
        }

        private void Actualizar(object sender, EventArgs e)
        {
            if (menu.CP)
            {
                Console.WriteLine(partida.CDS - 1);
                // Solo mueve la pelota si la partida ya empezó
                if (partida.EmpezoPartida)
                {
                    pelota.Mover();
                    this.Invalidate();
                }
            }
            else if (menu.CQ)
            {
                this.Close();
            }
        }

        private async void VentanaJuego_MouseClick(object sender, MouseEventArgs e)
        {
            menu.ClickEnPlay(e.X, e.Y);
            menu.ClickEnQuit(e.X, e.Y);

            // Solo iniciar la cuenta atrás una vez
            if (menu.CP && !partida.EmpezoPartida)
            {
                this.Invalidate(); // dibuja la pelota quieta
                await partida.NewGameCountDownAsync(); // cuenta atrás asíncrona
            }
        }
        #endregion
    }
}
