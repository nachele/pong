using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pong
{
    internal class Pelota
    {
        #region propiedades
        private int x;
        public int X
        {
            get { return x; }
            set { if(value >= 0) { x = value; } }
        }
        private int y;
        public int Y
        {
            get { return y; }
            set { if (value >= 0) { y = value; } }
        }

        private int Ancho { get; set; }
        private int Alto { get; set; }
        public int alto
        {
            set { Alto = value; }
            get { return Alto; }
        }
        public int ancho
        {
            set { Ancho = value; }
            get { return Ancho; }
        }
        public Image Imagen { get; set; }
        public int VelX { get; set; }
        public int VelY { get; set; }
        #endregion
        #region metodos
        public Pelota(string rutaImagen, int x, int y, int ancho, int alto, int vely,int velx)
        {

            X = x;
            Y = y;
            Ancho = ancho;
            Alto = alto;
            VelX = velx;
            VelY = vely;
            Imagen = Image.FromFile(rutaImagen);

        }
        public void Dibujar(Graphics g)
        {
            g.DrawImage(Imagen, X, Y, Ancho, Alto);
        }
        public void Mover(KeyInput controller)
        {
            x += VelX;
            y += VelY;

        }
        public void Reset(int AnchoVentana, int AltoVentana)
        {
            this.x = AnchoVentana / 2;
            this.y = AltoVentana / 2;
            this.VelY = 0;
            this.VelX *= -1;
        }
        #endregion
    }
}
