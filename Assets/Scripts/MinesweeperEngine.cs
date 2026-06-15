using System;

namespace Minesweeper
{
    public class MinesweeperEngine
    {
        private int rows;
        private int cols;
        private int totalMines;
        private Cell[,] board;
        private bool isFirstMove;

        public int Rows => rows;
        public int Cols => cols;
        public int TotalMines => totalMines;

        // Конструктор принимает параметры динамически для любого режима сложности
        public MinesweeperEngine(int r, int c, int m)
        {
            rows = r;
            cols = c;
            totalMines = m;
            isFirstMove = true;
            board = new Cell[rows, cols];
        }

        // Шаг 1: Метод подсчета установленных флагов на поле для UI
        public int GetCurrentFlagsCount()
        {
            int count = 0;
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (board[r, c].isFlagged) count++;
                }
            }
            return count;
        }

        public Cell GetCell(int r, int c)
        {
            if (r >= 0 && r < rows && c >= 0 && c < cols)
            {
                return board[r, c];
            }
            return new Cell();
        }

        public bool IsCellRevealed(int r, int c)
        {
            if (r >= 0 && r < rows && c >= 0 && c < cols)
            {
                return board[r, c].isRevealed;
            }
            return false;
        }

        public void GenerateBoard(int safeRow, int safeCol)
        {
            int minesPlaced = 0;
            Random rand = new Random();

            while (minesPlaced < totalMines)
            {
                int r = rand.Next(0, rows);
                int c = rand.Next(0, cols);

                // Защищаем область 3х3 вокруг первого клика
                if ((Math.Abs(r - safeRow) <= 1 && Math.Abs(c - safeCol) <= 1) || board[r, c].isMine)
                {
                    continue;
                }

                board[r, c].isMine = true;
                minesPlaced++;
            }

            // Подсчет мин вокруг ячеек
            for (int r = 0; r < rows; ++r)
            {
                for (int c = 0; c < cols; ++c)
                {
                    if (board[r, c].isMine) continue;

                    int count = 0;
                    for (int dr = -1; dr <= 1; ++dr)
                    {
                        for (int dc = -1; dc <= 1; ++dc)
                        {
                            int nr = r + dr;
                            int nc = c + dc;
                            if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && board[nr, nc].isMine)
                            {
                                count++;
                            }
                        }
                    }
                    board[r, c].neighborMinesCount = count;
                }
            }
        }

        public void RevealCell(int row, int col)
        {
            if (row < 0 || row >= rows || col < 0 || col >= cols) return;
            if (board[row, col].isRevealed || board[row, col].isFlagged) return;

            if (isFirstMove)
            {
                GenerateBoard(row, col);
                isFirstMove = false;
            }

            board[row, col].isRevealed = true;

            if (board[row, col].isMine)
            {
                // Открываем все мины при проигрыше
                for (int r = 0; r < rows; ++r)
                {
                    for (int c = 0; c < cols; ++c)
                    {
                        if (board[r, c].isMine) board[r, c].isRevealed = true;
                    }
                }
                return;
            }

            // Рекурсивное открытие пустых областей
            if (board[row, col].neighborMinesCount == 0)
            {
                for (int dr = -1; dr <= 1; ++dr)
                {
                    for (int dc = -1; dc <= 1; ++dc)
                    {
                        int nr = row + dr;
                        int nc = col + dc;
                        RevealCell(nr, nc);
                    }
                }
            }
        }

        public void ChordCell(int row, int col)
        {
            if (row < 0 || row >= rows || col < 0 || col >= cols) return;
            if (!board[row, col].isRevealed || board[row, col].isMine) return;

            int targetMines = board[row, col].neighborMinesCount;
            if (targetMines == 0) return;

            int flagsCount = 0;
            for (int dr = -1; dr <= 1; ++dr)
            {
                for (int dc = -1; dc <= 1; ++dc)
                {
                    int nr = row + dr;
                    int nc = col + dc;
                    if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && board[nr, nc].isFlagged)
                    {
                        flagsCount++;
                    }
                }
            }

            if (flagsCount == targetMines)
            {
                for (int dr = -1; dr <= 1; ++dr)
                {
                    for (int dc = -1; dc <= 1; ++dc)
                    {
                        int nr = row + dr;
                        int nc = col + dc;
                        if (nr >= 0 && nr < rows && nc >= 0 && nc < cols)
                        {
                            if (!board[nr, nc].isRevealed && !board[nr, nc].isFlagged)
                            {
                                RevealCell(nr, nc);
                            }
                        }
                    }
                }
            }
        }

        // Исправленный метод переключения флага (убрана опечатка с cols)
        public void ToggleFlag(int row, int col)
        {
            if (row >= 0 && row < rows && col >= 0 && col < cols && !board[row, col].isRevealed)
            {
                board[row, col].isFlagged = !board[row, col].isFlagged;
            }
        }

        public bool CheckWinCondition()
        {
            for (int r = 0; r < rows; ++r)
            {
                for (int c = 0; c < cols; ++c)
                {
                    if (!board[r, c].isMine && !board[r, c].isRevealed) return false;
                }
            }
            return true;
        }
    }
}