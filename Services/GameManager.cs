    using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ChessGame.Logic;
using ChessGame.Models;
using System.Collections.Generic;
using ChessGame.Logic;
using ChessGame.Models;
using ChessGame.Models.Enums;

namespace ChessGame.Services
{
    public class GameManager
    {
        public GameState State { get; }
        public MoveGenerator MoveGen { get; }
        public MoveHistory History { get; }

        public Board Board => State.Board;

        public GameManager()
        {
            State = new GameState();
            MoveGen = new MoveGenerator();
            History = new MoveHistory();

            SetupStartingPosition();
        }

        private void SetupStartingPosition()
        {
            // White pawns on row 1
            for (int col = 0; col < 8; col++)
            {
                var wp = new Pawn(PieceColor.White, new Position(1, col));
                State.Board.SetPiece(wp.Position, wp);
            }

            // Black pawns on row 6
            for (int col = 0; col < 8; col++)
            {
                var bp = new Pawn(PieceColor.Black, new Position(6, col));
                State.Board.SetPiece(bp.Position, bp);
            }

            // White back rank on row 0
            PlaceBackRank(0, PieceColor.White);

            // Black back rank on row 7
            PlaceBackRank(7, PieceColor.Black);
        }

        private void PlaceBackRank(int row, PieceColor color)
        {
            State.Board.SetPiece(new Position(row, 0), new Rook(color, new Position(row, 0)));
            State.Board.SetPiece(new Position(row, 1), new Knight(color, new Position(row, 1)));
            State.Board.SetPiece(new Position(row, 2), new Bishop(color, new Position(row, 2)));
            State.Board.SetPiece(new Position(row, 3), new Queen(color, new Position(row, 3)));
            State.Board.SetPiece(new Position(row, 4), new King(color, new Position(row, 4)));
            State.Board.SetPiece(new Position(row, 5), new Bishop(color, new Position(row, 5)));
            State.Board.SetPiece(new Position(row, 6), new Knight(color, new Position(row, 6)));
            State.Board.SetPiece(new Position(row, 7), new Rook(color, new Position(row, 7)));
        }

        public IEnumerable<Move> GetAllMoves()
        {
            return MoveGen.GetAllMoves(State);
        }

        // We'll flesh this out later with proper validation
        public bool TryMakeMove(Move move)
        {
            State.Board.MovePiece(move);
            History.Add(move);
            State.SwitchTurn();
            return true;
        }
    }
}
