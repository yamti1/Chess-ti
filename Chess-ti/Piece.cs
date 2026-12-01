using System;
using System.Collections.Generic;

namespace Chess_ti
{
    public abstract class Piece
    {
        public Piece (Position position, Side side)
        {
            this.Position = position;
            this.Side = side;
        }
        public Position Position { get; private set; } 
        public Side Side { get; } 

        public virtual List<Position> CalculateAvailableMoves(Game game)
        {
            return this.CalculateMoves(game);
        }
        public virtual List<Position> CalculateControlledPositions(Game game)
        {
            return this.CalculateMoves(game);
        }

        protected abstract List<Position> CalculateMoves(Game game);

        public void MoveTo(Position position)
        {
            this.Position = position;
        }
    }
}
