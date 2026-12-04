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

        public virtual void MoveTo(Position position)
        {
            this.Position = position;
        }

        public struct CanGoToResult
        {
            public bool CanGoTo;
            public bool IsByTaking;
        }

        public CanGoToResult CanGoTo(Position position, Game game)
        {
            var pieceInPosition = game.getPieceInPosition(position);
            if (pieceInPosition == null)
            {
                return new CanGoToResult { CanGoTo = true, IsByTaking = false };
            }
            if (pieceInPosition.Side != this.Side)
            {
                return new CanGoToResult { CanGoTo = true, IsByTaking = true };
            }
            return new CanGoToResult { CanGoTo = false, IsByTaking = false };
        }
    }
}
