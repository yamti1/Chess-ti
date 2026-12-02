using System;
using System.Collections.Generic;
using System.Text;

namespace Chess_ti
{
    

    public static class Moves
    {
        public static List<Position> HorizontalAndVertical(Piece piece, Game game) 
        {
            return MovesByStepArray(piece, game, HORIZONTAL_AND_VERTIAL_STEPS);
        }

        public static List<Position> Diagonals(Piece piece, Game game)
        {
            return MovesByStepArray(piece, game, DIAGONAL_STEPS);
        }

        private static List<Position> MovesByStepArray(Piece piece, Game game, Step[] steps)
        {
            var result = new List<Position> { };
            foreach (var step in steps)
            {
                result.AddRange(MovesByStep(piece, game, step));
            }
            return result;
        }

        private class InvalidStepException: Exception
        {
            public InvalidStepException() { }
            public InvalidStepException(string message) : base(message) { }
            public InvalidStepException(string message, Exception inner) : base(message, inner) { }
        }

        private class Step
        {
            public int dRow { get; }
            public int dColumn { get; }
            public Step(int dRow, int dColumn)
            {
                if (dRow == 0 && dColumn == 0)
                {
                    throw new InvalidStepException("Cannot create a 0x0 step");
                }
            }
        }

        private static List<Position> MovesByStep(Piece piece, Game game, Step step)
        {
            var currentPosition = piece.Position;
            var result = new List<Position>();
            Position next;
            while (true)
            {
                next = Position.createIfValid(
                    currentPosition.Row + step.dRow, 
                    currentPosition.Column + step.dColumn
                );
                if (next == null) { break; }
                var canGoToResult = piece.CanGoTo(next, game);
                if (canGoToResult.CanGoTo) { result.Add(next); }
                if (canGoToResult.IsByTaking) { break; }
            }
            return result;
        }

        private static readonly Step[] HORIZONTAL_AND_VERTIAL_STEPS = {
            new Step(1, 0),
            new Step(0, 1),
            new Step (-1, 0),
            new Step(0, -1),
        };
        private static readonly Step[] DIAGONAL_STEPS = {
            new Step(1, 1),
            new Step(-1, -1),
            new Step (-1, 1),
            new Step(1, -1),
        };
    }
}
