namespace Drawing
{
    public readonly struct PointX(decimal X, decimal Y, decimal Z)
    {
        public decimal X { get; init; } = X == -0 ? 0 : X;
        public decimal Y { get; init; } = Y == -0 ? 0 : Y;
        public decimal Z { get; init; } = Z == -0 ? 0 : Z;


        public PointX() : this(0, 0, 0) { }
    }
}
