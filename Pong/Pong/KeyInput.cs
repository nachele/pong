using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pong
{
    internal class KeyInput
    {
        private bool W { get; set; } = false;
        private bool A { get; set; } = false;
        private bool S { get; set; } = false;
        private bool D { get; set; } = false;
        private bool UP { get; set; } = false;
        private bool LEFT { get; set; } = false;
        private bool RIGHT { get; set; } = false;
        private bool DOWN { get; set; } = false;

        public bool w
        {
            set { W = value; }
            get { return W; }
        }
        public bool a
        {
            set { A = value; }
            get { return A; }
        }
        public bool s
        {
            set { S = value; }
            get { return S; }
        }
        public bool d
        {
            set { D = value; }
            get { return D; }
        }
        public bool up
        {
            set { UP = value; }
            get { return UP; }
        }
        public bool down
        {
            set { DOWN = value; }
            get { return DOWN; }
        }
        public bool left
        {
            set { LEFT = value; }
            get { return LEFT; }
        }
        public bool right
        {
            set { RIGHT = value; }
            get { return RIGHT; }
        }
    }
}
