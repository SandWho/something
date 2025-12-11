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
    public abstract class Piece
    {
        public PieceColor Color { get; }
        public PieceType Type { get; }
        public Position Position { get; set; }

        protected Piece(PieceColor color, PieceType type, Position pos)
        {
            Color = color;
            Type = type;
            Position = pos;
        }

        public abstract List<Move> GetLegalMoves(Board board);
    }
}


