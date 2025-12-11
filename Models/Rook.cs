using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ChessGame.Models.Enums;
using System.Collections.Generic;

namespace ChessGame.Models
{
    public class Rook : SlidingPieceBase
    {
        public Rook(PieceColor color, Position pos)
            : base(color, PieceType.Rook, pos) { }

        public override List<Move> GetLegalMoves(Board board)
        {
            var dirs = new (int, int)[] { (1, 0), (-1, 0), (0, 1), (0, -1) };
            return GetSlidingMoves(board, dirs);
        }
    }
}
