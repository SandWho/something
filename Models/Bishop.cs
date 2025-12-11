using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ChessGame.Models.Enums;
using System.Collections.Generic;

namespace ChessGame.Models
{
    public class Bishop : SlidingPieceBase
    {
        public Bishop(PieceColor color, Position pos)
            : base(color, PieceType.Bishop, pos) { }

        public override List<Move> GetLegalMoves(Board board)
        {
            var dirs = new (int, int)[] { (1, 1), (-1, -1), (1, -1), (-1, 1) };
            return GetSlidingMoves(board, dirs);
        }
    }
}
