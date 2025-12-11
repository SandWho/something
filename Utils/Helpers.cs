using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ChessGame.Models;

namespace ChessGame.Utils
{
    public static class Helpers
    {
        public static bool IsOpposite(Piece a, Piece b)
        {
            return a != null && b != null && a.Color != b.Color;
        }
    }
}
