using System;
using System.Collections.Generic;
using System.Text;

namespace Chess_ti.Pieces
{
    class Bishop : Piece
    {
        public Bishop(Position position, Side side) : base(position, side) { }

        protected override List<Position> CalculateMoves(Game game)
        {
            return Moves.Diagonals(this, game);
        }
    }
}
