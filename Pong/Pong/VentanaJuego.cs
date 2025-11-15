using System;
using System.Windows.Forms;
using System.Drawing;

namespace Pong
{
    public class VentanaJuego : Form
    {
        #region propiedades
        private Pelota pelota;
        private Paletas paletas;
        private Timer timer;
        private Menu menu;
        private Partida partida;
        private KeyInput controller;
      
        private Colisiones colides;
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
            this.KeyUp += VentanaJuego_KeyUp;
            this.BackColor = Color.White;
            this.DoubleBuffered = true;

            menu = new Menu(width, height, "img/Play.png", "img/Quit.png");
            pelota = new Pelota("img/Pelota.png", 200, 200, 20, 20, 0, 5);
            paletas = new Paletas("img/paleta.png", "img/paleta1.png");
         
            colides = new Colisiones();
            partida = new Partida(2);
            controller = new KeyInput();


            this.Paint += Dibujar;

            timer = new Timer();
            timer.Interval = 16;
            timer.Tick += Actualizar;
            timer.Start();
        }

        private void VentanaJuego_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.D)
            {
                controller.d = false;
            }
            if (e.KeyCode == Keys.A)
            {
                controller.a = false;
            }
            if (e.KeyCode == Keys.S)
            {
                controller.s = false;
            }
            if (e.KeyCode == Keys.W)
            {
                controller.w = false;
            }
            if (e.KeyCode == Keys.Up)
            {
                controller.up = false;
            }
            if (e.KeyCode == Keys.Down)
            {
                controller.down = false;
            }
        }

        private void VentanaJuego_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                menu.CP = false;
                this.Invalidate();
            }
            if (e.KeyCode == Keys.D)
            {
                controller.d = true;
            }
            if (e.KeyCode == Keys.A)
            {
                controller.a = true;
            }
            if (e.KeyCode == Keys.S)
            {
                controller.s = true;
            }
            if (e.KeyCode == Keys.W)
            {
                controller.w = true;
            }
            if(e.KeyCode == Keys.Up)
            {
                controller.up = true;
            }
            if (e.KeyCode == Keys.Down)
            {
                controller.down = true;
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
                paletas.Dibujar(e.Graphics);
                partida.Dibujar(e.Graphics,this.height,this.width);
            }
        }

        private void Actualizar(object sender, EventArgs e)
        {
            if (menu.CP)
            {
                
                // Solo mueve la pelota si la partida ya empezó
                if (partida.EmpezoPartida)
                {
                    pelota.Mover(controller);
                    paletas.Mover(controller);
                    
                    colides.PelotaColisionaConPaletas(ref pelota, this.height, this.paletas.xP1,this.paletas.yP1,this.paletas.Width,this.paletas.Height,this.paletas.xP2,this.paletas.yP2,this.paletas.Width,this.paletas.Height );
                    colides.PelotaColisionesConMapa(ref pelota, this.width, this.height);
                    partida.golParaJugador2(ref pelota, ref colides, this.width,this.height);
                    partida.golParaJugador1(ref pelota, ref colides, this.width, this.height);
                    
                    Console.WriteLine(partida.EndGame());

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

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // VentanaJuego
            // 
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(787, 569);
            this.Name = "VentanaJuego";
            this.ResumeLayout(false);

        }
    }
}
