using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ChessGame.Utils;
using ChessGame.Models;
using ChessGame.Models.Enums;

namespace ChessGame.Logic
{
    public class GameState
    {
        public Board Board { get; }
        public PieceColor CurrentTurn { get; private set; }

        public GameState()
        {
            Board = new Board();
            CurrentTurn = PieceColor.White;
        }

        public void SwitchTurn()
        {
            CurrentTurn = CurrentTurn == PieceColor.White ? PieceColor.Black : PieceColor.White;
        }
    }
}
