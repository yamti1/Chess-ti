using System;
using System.Collections.Generic;
using System.Text;

namespace Chess_ti.Pieces
{
    public class Rook : Piece
    {
        public Rook(Position position, Side side) : base(position, side) { }

        protected override List<Position> CalculateMoves(Game game)
        {
            return Moves.HorizontalAndVertical(this, game);
        }
    }
}
