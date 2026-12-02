using System;
using System.Collections.Generic;
using System.Text;

namespace Chess_ti.Pieces
{
    public class Knight : Piece
    {
        public Knight(Position position, Side side) : base(position, side) { }

        protected override List<Position> CalculateMoves(Game game)
        {
            var result = new List<Position>();
            foreach (var step in KNIGHT_STEPS)
            {
                var position = Position.createIfValid(
                   this.Position.Row + step.dRow,
                   this.Position.Column + step.dColumn
                );
                if (position == null) { continue; }
                var canGoToResult = this.CanGoTo(position, game);
                if (canGoToResult.CanGoTo) { result.Add(position); }
            }
            return result;
        }

        private static readonly Moves.Step[] KNIGHT_STEPS = {
            new Moves.Step(+2, +1),
            new Moves.Step(+2, -1),
            new Moves.Step(-2, +1),
            new Moves.Step(-2, -1),
            new Moves.Step(+1, +2),
            new Moves.Step(+1, -2),
            new Moves.Step(-1, +2),
            new Moves.Step(-1, -2),
        };
    }
}
