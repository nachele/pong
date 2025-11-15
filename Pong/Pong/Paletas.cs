using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace Pong
{
    internal class Paletas
    {
        private int xPaletaJugador1 { set; get; } = 10;
        public int xP1
        {
            set { xPaletaJugador1 = value; }
            get { return xPaletaJugador1; }
        }
        private int yPaletaJugador1 { set; get; } = 200;
        public int yP1
        {
            set { yPaletaJugador1 = value; }
            get { return yPaletaJugador1; }
        }
        private int xPaletaJugador2 { set; get; } = 750;
        public int xP2
        {
            set { xPaletaJugador2 = value; }
            get { return xPaletaJugador2; }
        }
        private int yPaletaJugador2 { set; get; } = 300;
        public int yP2
        {
            set { yPaletaJugador2 = value; }
            get { return yPaletaJugador2; }
        }
        private int speed { set; get; } = 10;
        public int sp
        {
            set { speed = value; }
            get { return speed; }   
        }
        private int width { set; get; }
        public int Width
        {
            set { width = value; }
            get { return width; }
        }
        private int height { set; get; }
        public int Height
        {
            set { height = value; }
            get { return height; }
        }
        private Image imagenPaleta1;
        private Image imagenPaleta2;
        public Paletas(string rutaImagenPaleta1, string rutaImagenPaleta2)
        {
            imagenPaleta1 = Image.FromFile(rutaImagenPaleta1);
            imagenPaleta2 = Image.FromFile(rutaImagenPaleta2);
            Width = 20;
            height = 100;
        }
        public void Dibujar(Graphics g)
        {
            g.DrawImage(imagenPaleta1, xPaletaJugador1, yPaletaJugador1, Width, Height);
            g.DrawImage(imagenPaleta2, xPaletaJugador2, yPaletaJugador2, Width, Height);
        }
        public void Mover(KeyInput controller)
        {
            if (controller.w)
            {
                yPaletaJugador1 -= speed;
            }
            else if (controller.s) { 
                yPaletaJugador1 += speed;
            }


            if (controller.up)
            {
                yPaletaJugador2 -= speed;
            }
            else if (controller.down)
            {
                yPaletaJugador2 += speed;
            }
        }
    }
}
