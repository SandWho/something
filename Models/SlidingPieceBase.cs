using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;

namespace ChessGame.Models
{
    public abstract class SlidingPieceBase : Piece
    {
        protected SlidingPieceBase(Enums.PieceColor color, Enums.PieceType type, Position pos)
            : base(color, type, pos) { }

        protected List<Move> GetSlidingMoves(Board board, (int dr, int dc)[] directions)
        {
            var moves = new List<Move>();

            foreach (var (dr, dc) in directions)
            {
                int r = Position.Row + dr;
                int c = Position.Col + dc;

                while (Position.IsInside(r, c))
                {
                    var target = board.Squares[r, c];

                    if (target == null)
                    {
                        moves.Add(new Move(Position, new Position(r, c), this));
                    }
                    else
                    {
                        if (target.Color != this.Color)
                            moves.Add(new Move(Position, new Position(r, c), this, target));
                        break;
                    }

                    r += dr;
                    c += dc;
                }
            }

            return moves;
        }
    }
}
