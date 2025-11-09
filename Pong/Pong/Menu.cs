using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Pong
{
    internal class Menu
    {
        #region propiedades
        private int xPlayLavel { set; get; }
        private int yPlayLavel { set; get; }
        private int widthPlayLabel { set; get; }
        private int heightPlayLabel { set; get; }
        private Image PlayImage { set; get; }
        private bool clickPlay { set; get; }
        public bool CP
        {
            set { clickPlay = false; }
            get {  return clickPlay; }
        }
        private int xQuitLavel { set; get; }
        private int yQuitLavel { set; get; }
        private int widthQuitLavel { set; get; }
        private int heightQuitLavel { set; get; }
        private Image QuitImage { set; get; }
        private bool clickQuit { set; get; }
        public bool CQ
        {
             set { clickQuit = false; }
             get { return clickQuit; }
        }
        #endregion
        #region metodos
        public Menu(int anchoVentana , int altoVentana, string rutaImagenPlayLabel, string rutaImagenQuitLable) {//Consotructor de menu inicializa play y quit
            xPlayLavel = (anchoVentana / 2) - (widthPlayLabel / 2);
            yPlayLavel = (altoVentana / 2) - (heightPlayLabel / 2) - 100;
            widthPlayLabel = 100;
            heightPlayLabel = 50;

            xQuitLavel = (anchoVentana / 2) - (widthQuitLavel / 2);
            yQuitLavel = (altoVentana / 2) - (heightQuitLavel / 2) + 100;
            PlayImage = Image.FromFile(rutaImagenPlayLabel);
            QuitImage = Image.FromFile(rutaImagenQuitLable);
            widthQuitLavel = 100;
            heightQuitLavel = 50;
        }//Menu(int anchoVentana, int altoVentana, string rutaImagenPlayLabel,string rutaImagenQuitLable);
        public void Dibujar(Graphics e)//dibuja play y dibuja quit
        {
            e.DrawImage(PlayImage, xPlayLavel, yPlayLavel, widthPlayLabel, heightPlayLabel);
            e.DrawImage(QuitImage, xQuitLavel, yQuitLavel, widthQuitLavel, heightQuitLavel);
        }
        public void ClickEnPlay(int x, int y)//true si hacemos click en play
        {
           if( x >= xPlayLavel && x <= xPlayLavel + widthPlayLabel && y >= yPlayLavel && y <= yPlayLavel + heightPlayLabel)
            {
                clickPlay = true;
            }
        }//ClickEnPlay(int x, int y);
        public void ClickEnQuit(int x, int y)//true si hacemos click en quit
        {
            if (x >= xQuitLavel && x <= xQuitLavel + widthQuitLavel && y >= yQuitLavel && y <= yQuitLavel + heightQuitLavel)
            {
                clickQuit = true;
            }
        }//public void ClickEnQuit(int x,int y);
        #endregion
    }
}
