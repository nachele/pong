using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pong
{
    internal class Colisiones
    {   
       
        public bool xp1ColisionDetectada = false;
        public bool xp2ColisionDetectada = false;
        public void PelotaColisionaConPaletas(ref Pelota pelota, int altoVentana, int xp1, int yp1, int widthp1, int heightp1, int xp2, int yp2, int widthp2, int heightp2)
        {
            //colisiones con paleta izquierda
            if (pelota.X <= xp1 + widthp1&& pelota.X >= xp1 && pelota.Y + pelota.alto/2 <= yp1 + heightp1 / 3 && pelota.Y + pelota.alto/2 >= yp1 && !xp1ColisionDetectada) //si choca en la primera parte de la paleta
            {
                pelota.VelX *= -1;
                pelota.VelY = -1;
                xp1ColisionDetectada = true;
                xp2ColisionDetectada = false;

            }
            else if (pelota.X <= xp1 + widthp1 && pelota.X >= xp1 && pelota.Y + pelota.alto / 2 <= yp1 + (heightp1 / 3) * 2 && pelota.Y + pelota.alto / 2 >= yp1 + heightp1 / 3 && !xp1ColisionDetectada)//si choca en la parte del centro
            {
                pelota.VelX *= -1;
                pelota.VelY = 0;
                xp1ColisionDetectada = true;
                xp2ColisionDetectada = false;
            }
            else if (pelota.X <= xp1 + widthp1 && pelota.X >= xp1 && pelota.Y + pelota.alto / 2 <= yp1 + heightp1 && pelota.Y + pelota.alto / 2 >= yp1 + (heightp1 / 3)* 2 && !xp1ColisionDetectada)//si choca en la parte central
            {
                pelota.VelX *= -1;
                pelota.VelY = 1;
                xp1ColisionDetectada = true;
                xp2ColisionDetectada = false;
            }

            //colisiones con la paleta derecha
             if (pelota.X  +  pelota.ancho >= xp2 && pelota.X <= xp2 + widthp2 && pelota.Y + pelota.alto / 2 <= yp2 + heightp2 / 3 && pelota.Y + pelota.alto / 2 >= yp2 &&!xp2ColisionDetectada)
            {
                pelota.VelX *= -1;
                pelota.VelY = -1;
                xp1ColisionDetectada = false;
                xp2ColisionDetectada = true;

            }
            else if (pelota.X + pelota.ancho>= xp2 && pelota.X <= xp2 + widthp2 && pelota.Y + pelota.alto / 2 <= yp2 + (heightp2 / 3) * 2 && pelota.Y + pelota.alto / 2 >= yp2 + heightp2 / 3 && !xp2ColisionDetectada)
            {
                pelota.VelX *= -1;
                pelota.VelY = 0;
                xp1ColisionDetectada = false;
                xp2ColisionDetectada = true;
            }
            else if (pelota.X + pelota.ancho>= xp2 && pelota.X <= xp2 + widthp2 && pelota.Y + pelota.alto / 2 <= yp2 + heightp2 && pelota.Y + pelota.alto / 2 >= yp2 + (heightp2 / 3) * 2 && !xp2ColisionDetectada)
            {
                pelota.VelX *= -1;
                pelota.VelY = 1;
                xp1ColisionDetectada = false;
                xp2ColisionDetectada = true;
            }

        }
        public void PelotaColisionesConMapa(ref Pelota pelota, int anchoVentana, int altoVentana)
        {
            if(pelota.Y <= 0)
            {
                pelota.VelY *= -1;
            }else if(pelota.Y + pelota.alto >= altoVentana)
            {
                pelota.VelY *= -1;
            }
        }
        public void Reset()
        {
            xp2ColisionDetectada = false;
            xp1ColisionDetectada = false;
        }

    }
}
