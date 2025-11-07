using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PazzleGame
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private const int GRID_SIZE = 4;
        private Button[,] buttons;
        private int[,] board;
        private int emptyRow, emptyCol;
        private int moveCount ;
        private Random random;

        public MainWindow()
        {
            InitializeComponent();
            random = new Random();
            InitializeGame();
        }
        private void CreateBottons()
        {
            for (int row = 0; row < GRID_SIZE; row++)
            {
                for (int col = 0; col < GRID_SIZE; col++)
                {
                    var button = new Button();
                    button.Content = board[row, col] == 0 ? "" : board[row, col].ToString();
                    button.FontSize = 20;
                    button.FontWeight = FontWeights.Bold;
                    button.Background = board[row, col] == 0? Brushes.LightGray : Brushes.White;
                    button.BorderBrush = Brushes.Black;
                    button.BorderThickness = new Thickness(1) ;
                    button.Tag = new Point(row , col);
                    button.Click += Button_Click;
                    buttons[row, col] = button;
                    GameBoard.Children.Add(button);
                }
            }
        }
        private void Button_Click (object sender, EventArgs e)
        {
            var button = (Button) sender;
            var position = (Point)button.Tag;
            int row = (int )position.X;
            int col = (int )position.Y;
            if (IsValidMove(row, col))
            {
                MoveTile(row, col);
                moveCount++;
                UpdateMovesCounter();

                if (IsPuzzleSoloved())
                {
                    MessageBox.Show($"Поздравлякм! Вы решили головоломку за {moveCount} ходов!","Победа!",MessageBoxButton.OK, MessageBoxImage.Information);
                }
                
            }
        }
        private bool IsValidMove (int row, int col)
        {
            return (Math.Abs(row - emptyRow) == 1 && col == emptyCol) ||
                (Math.Abs(col - emptyCol) == 1 && row == emptyRow);
        }
        private void MoveTile(int row, int col)
        {
            board[emptyRow,emptyCol] = board[row,col];
            board[row, col] = 0;

            buttons[emptyRow, emptyCol].Content = buttons[row, col].Content ;
            buttons[emptyRow , emptyCol].Background = Brushes.White ;
            buttons[row, col].Content = "";
            buttons[row, col ].Background = Brushes.LightGray ;

            emptyRow = row;
            emptyCol = col;

        }
        private List<(int Row, int Col)> GetValidMoves()
        {
            var moves = new List<(int, int)>();
            int[] dRow = { -1, 1, 0, 0 };
            int[] dCol = { 0, 0, -1, 1 };

            for (int i = 0; i < 4; i++)
            {
                int newRow = emptyRow + dRow[i];
                int newCol = emptyCol + dCol[i];
                if (newRow >= 0 && newRow < GRID_SIZE && newCol >= 0 && newCol < GRID_SIZE)
                {
                    moves.Add((newRow, newCol));
                }
            }
            return moves;
        }
        private bool IsPuzzleSoloved()
        {
            int expected = 1;
            for (int row = 0; row < GRID_SIZE; row++)
            {
                for (int col = 0; col < GRID_SIZE; col++)
                {
                    if (row == GRID_SIZE - 1 && col == GRID_SIZE - 1)
                    {
                        if (board[row, col] != 0)
                            return false;
                    }
                    else
                    {
                        if (board[row, col] != expected)
                            return false;
                        expected++;
                    }
                }
            }
            return true;
        }
        private void UpdateMovesCounter()
        {
            MovesCounter.Text = $"Ходы: {moveCount}"; 
        }
        private void ShuffleBoard ()
        {
            for (int i = 0; i< 1000;  i++)
            {
                var validMoves = GetValidMoves();
                if (validMoves.Count>0)
                {
                    var move = validMoves[random.Next(validMoves.Count)];
                    MoveTile(move.Row, move.Col);
                }
            }
            moveCount = 0;
            UpdateMovesCounter();

        }

        private void InitializeGame ()
        {
            buttons = new  Button[GRID_SIZE,GRID_SIZE];
            board = new int[GRID_SIZE,GRID_SIZE];
            GameBoard.Children.Clear();
            int number = 1;
            for( int row = 0; row < GRID_SIZE; row++ )
            {
                for ( int col = 0; col < GRID_SIZE; col++ )
                {
                    if (number < GRID_SIZE * GRID_SIZE)
                    {
                        board[row, col] = number;

                    }
                    else
                    {
                        board[row, col] = 0;
                        emptyRow = row ;
                        emptyCol = col ;
                    }
                        number++;
                }
            }

            CreateBottons();
            moveCount = 0;
            UpdateMovesCounter();
        }
        private void NewGameButton_Click (object sender, EventArgs e)
        {
            InitializeGame();
        }

        private void ShuffleButton_Click(object sender, EventArgs e) { 
            ShuffleBoard(); 
        }

        public class Point
        {
            public double X { get; set; }
            public double Y { get; set; }
            public Point(double x, double y)
            {
                X = x;
                Y = y;
            }
        }
    }
}
