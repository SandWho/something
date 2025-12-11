using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ChessGame.Models.Enums;
using System.Collections.Generic;

namespace ChessGame.Models
{
    public class King : Piece
    {
        public King(PieceColor color, Position pos)
            : base(color, PieceType.King, pos) { }

        public override List<Move> GetLegalMoves(Board board)
        {
            return new List<Move>(); // To be implemented
        }
    }
}
