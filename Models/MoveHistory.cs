using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;

namespace ChessGame.Models
{
    public class MoveHistory
    {
        private readonly List<Move> _moves = new List<Move>();

        public IReadOnlyList<Move> Moves => _moves;

        public void Add(Move move) => _moves.Add(move);

        public void Clear() => _moves.Clear();
    }
}
