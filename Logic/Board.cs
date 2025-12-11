using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ChessGame.Models;

namespace ChessGame.Logic
{
    public class Board
    {
        public Piece[,] Squares { get; } = new Piece[8, 8];

        public Piece GetPiece(Position pos) => Squares[pos.Row, pos.Col];

        public void SetPiece(Position pos, Piece piece)
        {
            Squares[pos.Row, pos.Col] = piece;
            if (piece != null)
                piece.Position = pos;
        }

        public void MovePiece(Move move)
        {
            SetPiece(move.To, move.MovingPiece);
            SetPiece(move.From, null);
        }
    }
}
