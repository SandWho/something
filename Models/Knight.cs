using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ChessGame.Models.Enums;
using System.Collections.Generic;

namespace ChessGame.Models
{
    public class Knight : Piece
    {
        public Knight(PieceColor color, Position pos)
            : base(color, PieceType.Knight, pos) { }

        public override List<Move> GetLegalMoves(Board board)
        {
            return new List<Move>(); // To be implemented
        }
    }
}
