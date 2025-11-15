using System;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;

namespace Pong
{
    internal class Partida
    {
        #region propiedades
        private bool newGame { get; set; } = false;
        private bool countDownHappened = false;
        private bool endGame { get; set; } = false;
        public bool getEndGame { 
            get {  return endGame; }
            set {  endGame = value; }   
        }
        public bool CountDownHappend
        {
            get {  return countDownHappened; }
            set { countDownHappened = value; }
        }
        private int player1Points { get; set; } = 0;
        private int player2Points { get; set; } = 0;
        private int countDown;
        private int countDownSecond { get; set; }
        public int CDS
        {
            get {  return countDownSecond; }
        }

        // Indica si la partida ya puede comenzar
        public bool EmpezoPartida { get; private set; } = false;

        public bool NG
        {
            set { newGame = !newGame; }
            get { return newGame; }
        }

        public int P1P
        {
            set { player1Points = value; }
            get { return player1Points; }
        }

        public int P2P
        {
            set { player2Points=value; }
            get { return player2Points; }
        }
        #endregion
        #region metodos
        public Partida(int countDown)
        {
            this.countDown = countDown;
        }

        // Cuenta atrás asíncrona sin bloquear la UI
        public async Task NewGameCountDownAsync()
        {
            if (!countDownHappened)
            {
                for (int i = countDown; i > 0; i--)
                {
                    countDownSecond = i;
                   //Console.WriteLine($"Faltan {i} segundos...");
                    await Task.Delay(1000); // NO bloquea el hilo principal
                }

                countDownHappened = true;
                EmpezoPartida = true; // ahora la partida puede empezar
            }
        }
        public bool golParaJugador2(ref Pelota pelota,ref Colisiones colides, int anchoVentana, int altoVentana)
        {
            if (pelota.X + pelota.ancho <= 0)
            {
                Console.WriteLine("JUGADOR 1 : " + P1P + "JUGADOR 2 : " + P2P);
                P2P++;
                pelota.Reset(anchoVentana, altoVentana);
                colides.Reset();

                return true;
            }
            else { return false; }

        }
        public bool golParaJugador1(ref Pelota pelota,ref Colisiones colides, int anchoVentana, int altoVentana)
        {
            if (pelota.X + pelota.ancho >= anchoVentana + pelota.ancho)
            {
                Console.WriteLine("JUGADOR 1 : " + P1P + "  JUGADOR 2 : " + P2P);
                P1P++;
                pelota.Reset(anchoVentana, altoVentana);
                colides.Reset();
                
                return true;
            }
            else { return false; }
        }
        public bool EndGame()
        {
            if(P1P >= 2 || P2P >= 2) { 
                endGame = true;
                Reset();
            } else{
                endGame = false;
            }
            return endGame;
            
        }
        public void Reset()
        {
            P1P = 0;
            P2P = 0;
            //Thread.Sleep(2000);
        }
        public void Dibujar(Graphics g , int altoVentana, int anchoVentana)
        {
            g.DrawString(
             P1P.ToString(),                       // el texto que dibujas
             new Font("Arial", 24, FontStyle.Bold),// fuente
             Brushes.Black,                         // color del texto
             new PointF(10, altoVentana - 100)// posición (x, y)
                );
            g.DrawString(P2P.ToString() ,new Font("Arial", 24, FontStyle.Bold), Brushes.Black, new PointF(anchoVentana - 50, altoVentana -100 ));


        }
        #endregion
    }
}

