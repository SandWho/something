using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace ChessGame.UI.Rendering
{
    public class BoardRenderer
    {
        private readonly int tileSize;
        private readonly Color lightColor = Color.FromArgb(240, 217, 181);
        private readonly Color darkColor = Color.FromArgb(181, 136, 99);

        public BoardRenderer(int tileSize = 64)
        {
            this.tileSize = tileSize;
        }

        public int GetBoardPixelSize()
        {
            return tileSize * 8;
        }

        public void DrawBoard(Graphics g)
        {
            for (int rank = 0; rank < 8; rank++)
            {
                for (int file = 0; file < 8; file++)
                {
                    bool isDarkSquare = (rank + file) % 2 == 1;
                    Color squareColor = isDarkSquare ? darkColor : lightColor;

                    int x = file * tileSize;
                    int y = (7 - rank) * tileSize; // Flip because drawing starts top-left

                    using (SolidBrush brush = new SolidBrush(squareColor))
                    {
                        g.FillRectangle(brush, x, y, tileSize, tileSize);
                    }
                }
            }
        }

        public void DrawCoordinates(Graphics g)
        {
            using var font = new Font("Segoe UI", 10, FontStyle.Bold);
            using var brush = new SolidBrush(Color.Black);

            // Files (a–h)
            for (int file = 0; file < 8; file++)
            {
                string text = ((char)('a' + file)).ToString();
                float x = file * tileSize + 4;
                float y = tileSize * 8 - 16;
                g.DrawString(text, font, brush, x, y);
            }

            // Ranks (1–8)
            for (int rank = 0; rank < 8; rank++)
            {
                string text = (rank + 1).ToString();
                float x = 4;
                float y = (7 - rank) * tileSize + 2;
                g.DrawString(text, font, brush, x, y);
            }
        }
    }
}
