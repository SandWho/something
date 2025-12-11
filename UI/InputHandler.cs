using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Collections.Generic;
using System.Drawing;
using ChessGame.Models;
using ChessGame.Services;

namespace ChessGame.UI
{
    public class InputHandler
    {
        private readonly GameManager game;
        private readonly int tileSize;

        public Position? SelectedSquare { get; private set; }
        public List<Position> LegalMoves { get; private set; } = new();

        public InputHandler(GameManager game, int tileSize)
        {
            this.game = game;
            this.tileSize = tileSize;
        }

        public void OnClick(Point mousePos)
        {
            int col = mousePos.X / tileSize;
            int row = 7 - (mousePos.Y / tileSize); // flip Y

            if (!Position.IsInside(row, col))
                return;

            Position clicked = new Position(row, col);
            var piece = game.Board.GetPiece(clicked);

            // CASE 1 — selecting your own piece
            if (piece != null && piece.Color == game.State.CurrentTurn)
            {
                SelectedSquare = clicked;
                LegalMoves = GetMovesFor(clicked);
                return;
            }

            // CASE 2 — clicking a legal move target
            if (SelectedSquare != null)
            {
                foreach (var pos in LegalMoves)
                {
                    if (pos.Row == clicked.Row && pos.Col == clicked.Col)
                    {
                        TryMove(SelectedSquare.Value, clicked);
                        SelectedSquare = null;
                        LegalMoves.Clear();
                        return;
                    }
                }
            }

            // CASE 3 — clicking empty / invalid area
            SelectedSquare = null;
            LegalMoves.Clear();
        }

        private List<Position> GetMovesFor(Position from)
        {
            // For now, we cheat: return all pseudo-legal moves
            // We upgrade this later with full MoveValidator
            var moves = game.MoveGen.GetAllMoves(game.State);
            var list = new List<Position>();

            foreach (var m in moves)
            {
                if (m.From.Row == from.Row && m.From.Col == from.Col)
                    list.Add(m.To);
            }

            return list;
        }

        private void TryMove(Position from, Position to)
        {
            var piece = game.Board.GetPiece(from);
            var target = game.Board.GetPiece(to);

            var move = new Move(from, to, piece, target);
            game.TryMakeMove(move);
        }
    }
}
