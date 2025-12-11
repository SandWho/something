using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ChessGame.Utils;

using System.Collections.Generic;
using ChessGame.Models.Enums;

namespace ChessGame.Models
{
    public class Pawn : Piece
    {
        public Pawn(PieceColor color, Position pos)
            : base(color, PieceType.Pawn, pos) { }

        public override List<Move> GetLegalMoves(Board board)
        {
            return new List<Move>(); // To be implemented
        }
    }
}
