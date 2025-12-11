using System;
using System.Drawing;
using System.Windows.Forms;
using ChessGame.Services;
using ChessGame.UI.Rendering;

namespace ChessGame.Forms
{
    public partial class MainForm : Form
    {
        private BoardRenderer boardRenderer;
        private PieceRenderer pieceRenderer;
        private GameManager gameManager;

        public MainForm()
        {
            InitializeComponent();

            this.DoubleBuffered = true;

            int tileSize = 64;

            boardRenderer = new BoardRenderer(tileSize);
            pieceRenderer = new PieceRenderer(tileSize);
            gameManager = new GameManager();

            int size = boardRenderer.GetBoardPixelSize();
            this.ClientSize = new Size(size, size);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            boardRenderer.DrawBoard(e.Graphics);
            boardRenderer.DrawCoordinates(e.Graphics);

            pieceRenderer.DrawPieces(e.Graphics, gameManager.Board);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            this.Invalidate();
        }
    }
}
