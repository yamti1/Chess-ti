using System;

namespace Chess_ti
{
    public static class GameSettings
    {
        public const int BOARD_ROWS = 8;
        public const int BOARD_COLUMNS = 8;
    }

    public enum Side
    {
        White,
        Black
    }

    public class InvalidPositionException : Exception 
    {
        public InvalidPositionException() { }
        public InvalidPositionException(string message) : base(message) { }
        public InvalidPositionException(string message, Exception inner) : base (message, inner) { }
    }

    public class Position
    {
        public int Row { get; }
        public int Column { get; }

        public Position(int row, int column)
        {
            this.validate(row, column);
            this.Row = row;
            this.Column = column;
        }

        public Position(string position)
        {
            if (position.Length != 2) {
                throw new InvalidPositionException($"Invalid position string {position}");
            }
            int column = position[0] - 'a';
            int row = position[1] - '0';
            this.validate(row, column);
            this.Row = row;
            this.Column = column;
        }

        public static Position createIfValid(int row, int column)
        {
            try { return new Position(row, column); }
            catch (InvalidPositionException) { return null; }
        }

        public static Position createIfValid(string position)
        {
            try { return new Position(position); }
            catch (InvalidPositionException) { return null; }
        }

        public override string ToString()
        {
            char column = (char)(char.GetNumericValue('a') + this.Column);
            int row = this.Row + 1;
            return $"{column}{row}";
        }

        private void validate(int row, int column)
        {
            if (row < 0 || row >= GameSettings.BOARD_ROWS)
            {
                throw new InvalidPositionException($"Invalid row {row}");
            }
            if (column < 0 || column >= GameSettings.BOARD_COLUMNS)
            {
                throw new InvalidPositionException($"Invalid column {column}");
            }
        }
    }
}