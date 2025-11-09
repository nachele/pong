using System;
using System.Threading.Tasks;

namespace Pong
{
    internal class Partida
    {
        #region propiedades
        private bool newGame { get; set; } = false;
        private bool countDownHappened = false;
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
            set { player1Points++; }
            get { return player1Points; }
        }

        public int P2P
        {
            set { player2Points++; }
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
        #endregion
    }
}

