using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessGame.Utils { 
    public readonly struct Position
    {
        public int X { get; }
        public int Y { get; }

        public Position(int x, int y) { X = x; Y = y; }
        public bool IsValid => X >= 0 && X < 8 && Y >= 0 && Y < 8;
        public override string ToString() => $"{(char)('a' + X)}{Y + 1}";
        public static Position FromAlgebraic(string s)
        {
            if (string.IsNullOrWhiteSpace(s) || s.Length < 2) return new Position(-1, -1);
            int x = s[0] - 'a';
            if (!int.TryParse(s.Substring(1), out int rank)) return new Position(-1, -1);
            return new Position(x, rank - 1);
        }
    }
}
