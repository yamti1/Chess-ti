namespace Chess_ti.Pieces
{
    public abstract class HasMovedPiece : Piece
    {
        public bool HasMoved { get; private set; }
        public HasMovedPiece(Position position, Side side) : base(position, side) 
        {
            this.HasMoved = false;
        }

        public override void MoveTo(Position position)
        {
            base.MoveTo(position);
            this.HasMoved = true;
        }
    }
}
