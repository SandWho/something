using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;
using System.Drawing;
using ChessGame.Models;

namespace ChessGame.UI.Rendering
{
    public class HighlightRenderer
    {
        private readonly int tileSize;

        private readonly Color selectedColor = Color.FromArgb(120, 255, 255, 0);
        private readonly Color moveColor = Color.FromArgb(200, 0, 255, 0);

        public HighlightRenderer(int tileSize)
        {
            this.tileSize = tileSize;
        }

        public void DrawHighlights(Graphics g, Position? selected, List<Position> moves)
        {
            if (selected != null)
                DrawSelected(g, selected.Value);

            foreach (var pos in moves)
                DrawMoveDot(g, pos);
        }

        private void DrawSelected(Graphics g, Position pos)
        {
            int x = pos.Col * tileSize;
            int y = (7 - pos.Row) * tileSize;

            using SolidBrush b = new SolidBrush(selectedColor);
            g.FillRectangle(b, x, y, tileSize, tileSize);
        }

        private void DrawMoveDot(Graphics g, Position pos)
        {
            int x = pos.Col * tileSize + tileSize / 4;
            int y = (7 - pos.Row) * tileSize + tileSize / 4;

            int size = tileSize / 2;

            using SolidBrush b = new SolidBrush(moveColor);
            g.FillEllipse(b, x, y, size, size);
        }
    }
}
