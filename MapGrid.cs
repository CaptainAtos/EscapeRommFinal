using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace EscapeRoomFinal
{
    internal struct MapGrid // Speichert eine 2D-Position mit ganzzahligen X- und Y-Koordinaten für die Map.
    {
        public int X;
        public int Y;

        public MapGrid(int x, int y)
        {
            X = x;
            Y = y;
        }
    }
}

