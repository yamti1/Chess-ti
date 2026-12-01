using System;
using System.Collections.Generic;

namespace Chess_ti
{
    public class Piece
    {
        public Position Position { get; private set; } 
        public Side Side { get; } 

        public List<Position> CalculateAvailableMoves(Game game)
        {
            return this.CalculateMoves(game);
        }
        public List<Position> CalculateControlledPositions(Game game)
        {
            return this.CalculateMoves(game);
        }

        protected List<Position> CalculateMoves(Game game)
        {
            return new List<Position> { };
        }

        public void MoveTo(Position position)
        {
            this.Position = position;
        }
    }
}
