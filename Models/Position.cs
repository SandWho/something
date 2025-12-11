using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessGame.Models
{
    public struct Position
    {
        public int Row { get; }
        public int Col { get; }

        public Position(int row, int col)
        {
            Row = row;
            Col = col;
        }

        public static bool IsInside(int row, int col)
        {
            return row >= 0 && row < 8 && col >= 0 && col < 8;
        }

        public override string ToString()
        {
            return $"{(char)('a' + Col)}{Row + 1}";
        }
    }
}
