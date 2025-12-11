using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ChessGame.Logic;
using ChessGame.Models;
using ChessGame.Services;

namespace ChessGame.AI
{
    public class MinimaxAI
    {
        private readonly int _depth;
        public MinimaxAI(int depth = 3) { _depth = depth; }
        public Move? FindBestMove(GameManager manager)
        {
            // basic stub: iterate legal moves, evaluate using evaluator after applying move
            Move? best = null;
            int bestScore = int.MinValue;
            foreach (var x in manager.BoardSquaresWithPiecesOfColor(manager.SideToMove))
            {
                foreach (var m in manager.GetLegalMoves(x))
                {
                    var cloneState = manager.Clone(); // implement clone on GameManager
                    cloneState.MakeMove(m);
                    int score = -Negamax(cloneState, _depth - 1, int.MinValue, int.MaxValue);
                    if (score > bestScore) { bestScore = score; best = m; }
                }
            }
            return best;
        }

        private int Negamax(GameManager state, int depth, int alpha, int beta)
        {
            if (depth == 0) return Evaluate(state);
            int max = int.MinValue;
            foreach (var pos in state.BoardSquaresWithPiecesOfColor(state.SideToMove))
            {
                foreach (var m in state.GetLegalMoves(pos))
                {
                    var clone = state.Clone();
                    clone.MakeMove(m);
                    int score = -Negamax(clone, depth - 1, -beta, -alpha);
                    if (score > max) max = score;
                    if (score > alpha) alpha = score;
                    if (alpha >= beta) return alpha;
                }
            }
            return max;
        }

        private int Evaluate(GameManager state)
        {
            // simple material evaluation: pawn=100, knight=320, bishop=330, rook=500, queen=900
            // positive is good for SideToMove
            int score = 0;
            // TODO: implement counting
            return score;
        }
    }
}
