using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pong
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();//utiliza los estilos actuales de windows
            Application.SetCompatibleTextRenderingDefault(false);//controla como se dibuja el texto en la interfaz false para GDI mas moderno 
            Application.Run(new VentanaJuego());//inicia la aplicacion de windowus form y le pasamos por parametor la ventana que quiero que utilice.
        }
    }
}
