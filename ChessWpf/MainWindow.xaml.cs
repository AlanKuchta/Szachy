using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ChessWpf
{
    public partial class MainWindow : Window
    {
        private Button[,] _buttons = new Button[8, 8];
        private string[,] _board = new string[8, 8];
        private bool _whiteTurn = true;
        private (int row, int col)? _selectedSquare = null;

        public MainWindow()
        {
            InitializeComponent();
            InitBoardUI();
            InitBoardState();
            UpdateTurnText();
        }

        private void InitBoardUI()
        {
            BoardGrid.Children.Clear();

            for (int row = 0; row < 8; row++)
            {
                for (int col = 0; col < 8; col++)
                {
                    var btn = new Button();
                    btn.Margin = new Thickness(1);
                    btn.FontSize = 24;
                    btn.Click += OnSquareClick;
                    btn.Tag = (row, col);

                    if ((row + col) % 2 == 0)
                        btn.Background = Brushes.Beige;
                    else
                        btn.Background = Brushes.SaddleBrown;

                    _buttons[row, col] = btn;
                    BoardGrid.Children.Add(btn);
                }
            }
        }

        private void InitBoardState()
        {
            for (int r = 0; r < 8; r++)
                for (int c = 0; c < 8; c++)
                    _board[r, c] = "";

            _board[7, 0] = "wR"; _board[7, 7] = "wR";
            _board[7, 1] = "wN"; _board[7, 6] = "wN";
            _board[7, 2] = "wB"; _board[7, 5] = "wB";
            _board[7, 3] = "wQ"; _board[7, 4] = "wK";
            for (int c = 0; c < 8; c++)
                _board[6, c] = "wP";

            _board[0, 0] = "bR"; _board[0, 7] = "bR";
            _board[0, 1] = "bN"; _board[0, 6] = "bN";
            _board[0, 2] = "bB"; _board[0, 5] = "bB";
            _board[0, 3] = "bQ"; _board[0, 4] = "bK";
            for (int c = 0; c < 8; c++)
                _board[1, c] = "bP";

            RefreshBoardUI();
        }

        private void RefreshBoardUI()
        {
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    var btn = _buttons[r, c];
                    string piece = _board[r, c];

                    btn.Content = PieceToSymbol(piece);
                    btn.BorderThickness = new Thickness(1);
                    btn.BorderBrush = Brushes.Black;
                }
            }
        }

        private string PieceToSymbol(string piece)
        {
            return piece switch
            {
                "wK" => "♔",
                "wQ" => "♕",
                "wR" => "♖",
                "wB" => "♗",
                "wN" => "♘",
                "wP" => "♙",
                "bK" => "♚",
                "bQ" => "♛",
                "bR" => "♜",
                "bB" => "♝",
                "bN" => "♞",
                "bP" => "♟",
                _ => ""
            };
        }

        private void OnSquareClick(object sender, RoutedEventArgs e)
        {
            var btn = (Button)sender;
            var (row, col) = ((int row, int col))btn.Tag;

            if (_selectedSquare == null)
            {
                string piece = _board[row, col];
                if (string.IsNullOrEmpty(piece))
                    return;

                bool isWhitePiece = piece.StartsWith("w");
                if (isWhitePiece != _whiteTurn)
                    return;

                _selectedSquare = (row, col);
                HighlightSelected(row, col);
            }
            else
            {
                var (sr, sc) = _selectedSquare.Value;

                if (sr == row && sc == col)
                {
                    _selectedSquare = null;
                    RefreshBoardUI();
                    return;
                }
                string movingPiece = _board[sr, sc];
                string targetPiece = _board[row, col];

                bool isWhitePiece = movingPiece.StartsWith("w");
                bool isTargetOwn = !string.IsNullOrEmpty(targetPiece) && targetPiece.StartsWith(isWhitePiece ? "w" : "b");
                if (isTargetOwn)
                {
                    _selectedSquare = null;
                    RefreshBoardUI();
                    return;
                }

                _board[row, col] = movingPiece;
                _board[sr, sc] = "";

                _selectedSquare = null;
                _whiteTurn = !_whiteTurn;
                UpdateTurnText();
                RefreshBoardUI();
            }
        }

        private void HighlightSelected(int row, int col)
        {
            RefreshBoardUI();
            _buttons[row, col].BorderThickness = new Thickness(3);
            _buttons[row, col].BorderBrush = Brushes.Yellow;
        }

        private void UpdateTurnText()
        {
            TurnText.Text = _whiteTurn ? "Białe" : "Czarne";
        }
    }
}
