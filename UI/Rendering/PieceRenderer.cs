using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using ChessGame.Logic;
using ChessGame.Models;
using ChessGame.Models.Enums;

namespace ChessGame.UI.Rendering
{
    public class PieceRenderer
    {
        private readonly int tileSize;
        private readonly Dictionary<(PieceColor, PieceType), Image> _images
            = new Dictionary<(PieceColor, PieceType), Image>();

        public PieceRenderer(int tileSize)
        {
            this.tileSize = tileSize;
            LoadImages();
        }

        private void LoadImages()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string piecesPath = Path.Combine(baseDir, "Assets", "Pieces");

            LoadPieceImage(PieceColor.White, PieceType.Pawn, Path.Combine(piecesPath, "w-pawn.png"));
            LoadPieceImage(PieceColor.White, PieceType.Rook, Path.Combine(piecesPath, "w-rook.png"));
            LoadPieceImage(PieceColor.White, PieceType.Knight, Path.Combine(piecesPath, "w-knight.png"));
            LoadPieceImage(PieceColor.White, PieceType.Bishop, Path.Combine(piecesPath, "w-bishop.png"));
            LoadPieceImage(PieceColor.White, PieceType.Queen, Path.Combine(piecesPath, "w-queen.png"));
            LoadPieceImage(PieceColor.White, PieceType.King, Path.Combine(piecesPath, "w-king.png"));

            LoadPieceImage(PieceColor.Black, PieceType.Pawn, Path.Combine(piecesPath, "b-pawn.png"));
            LoadPieceImage(PieceColor.Black, PieceType.Rook, Path.Combine(piecesPath, "b-rook.png"));
            LoadPieceImage(PieceColor.Black, PieceType.Knight, Path.Combine(piecesPath, "b-knight.png"));
            LoadPieceImage(PieceColor.Black, PieceType.Bishop, Path.Combine(piecesPath, "b-bishop.png"));
            LoadPieceImage(PieceColor.Black, PieceType.Queen, Path.Combine(piecesPath, "b-queen.png"));
            LoadPieceImage(PieceColor.Black, PieceType.King, Path.Combine(piecesPath, "b-king.png"));
        }

        private void LoadPieceImage(PieceColor color, PieceType type, string path)
        {
            if (File.Exists(path))
            {
                _images[(color, type)] = Image.FromFile(path);
            }
            else
            {
                // In case a file is missing, you won't crash, just get no image
                // You can add logging here if you want
            }
        }

        public void DrawPieces(Graphics g, Board board)
        {
            for (int row = 0; row < 8; row++)
            {
                for (int col = 0; col < 8; col++)
                {
                    Piece piece = board.Squares[row, col];
                    if (piece == null) continue;

                    if (!_images.TryGetValue((piece.Color, piece.Type), out var img))
                        continue;

                    int x = col * tileSize;
                    int y = (7 - row) * tileSize; // flip so row 0 is bottom

                    g.DrawImage(img, new Rectangle(x, y, tileSize, tileSize));
                }
            }
        }
    }
}
