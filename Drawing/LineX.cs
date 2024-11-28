namespace Drawing
{
    public readonly struct LineX(PointX P1, PointX P2)
    {
        public PointX P1 { get; init; } = P1;
        public PointX P2 { get; init; } = P2;


        public LineX() : this(new(), new()) { }
    }
}
