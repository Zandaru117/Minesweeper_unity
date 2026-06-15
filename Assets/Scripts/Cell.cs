namespace Minesweeper
{
    public struct Cell
    {
        public bool isMine;
        public bool isRevealed;
        public bool isFlagged;
        public int neighborMinesCount;

        public Cell(bool mine = false)
        {
            isMine = mine;
            isRevealed = false;
            isFlagged = false;
            neighborMinesCount = 0;
        }
    }
}