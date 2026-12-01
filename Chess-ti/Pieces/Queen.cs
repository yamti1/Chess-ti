using System;
using System.Collections.Generic;
using System.Text;

namespace Chess_ti.Pieces
{
    public class Queen : Piece
    {
        public Queen(Position position, Side side) : base(position, side) { }

        protected override List<Position> CalculateMoves(Game game)
        {
            var result = Moves.HorizontalAndVertical(this, game);
            result.AddRange(Moves.Diagonals(this, game));
            return result;
        }
    }
}
