using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ChessGame.Utils;

using ChessGame.Models.Enums;

namespace ChessGame.Models
{
    public class Move
    {
        public Position From { get; }
        public Position To { get; }
        public Piece MovingPiece { get; }
        public Piece CapturedPiece { get; }

        public Move(Position from, Position to, Piece movingPiece, Piece capturedPiece = null)
        {
            From = from;
            To = to;
            MovingPiece = movingPiece;
            CapturedPiece = capturedPiece;
        }

        public override string ToString()
        {
            return $"{MovingPiece.Type} {From} -> {To}";
        }
    }
}

