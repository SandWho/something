using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using ChessGame.Models;

namespace ChessGame.Logic
{
    public class MoveGenerator
    {
        public List<Move> GetAllMoves(GameState state)
        {
            var moves = new List<Move>();

            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    var piece = state.Board.Squares[r, c];
                    if (piece == null) continue;
                    if (piece.Color != state.CurrentTurn) continue;

                    moves.AddRange(piece.GetLegalMoves(state.Board));
                }
            }

            return moves;
        }
    }
}

