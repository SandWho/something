using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ChessGame.Models.Enums;
using System.Collections.Generic;

namespace ChessGame.Models
{
    public class Queen : SlidingPieceBase
    {
        public Queen(PieceColor color, Position pos)
            : base(color, PieceType.Queen, pos) { }

        public override List<Move> GetLegalMoves(Board board)
        {
            var dirs = new (int, int)[]
            {
                (1,0),(-1,0),(0,1),(0,-1),
                (1,1),(-1,-1),(1,-1),(-1,1)
            };
            return GetSlidingMoves(board, dirs);
        }
    }
}
