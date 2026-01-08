class Cube : Shape
{
    public double Side { get; }

    public Cube(double side)
    {
        Side = side;
    }

    public override void Accept(IShapeVisitor visitor)
    {
        visitor.VisitCube(this);
    }
}
