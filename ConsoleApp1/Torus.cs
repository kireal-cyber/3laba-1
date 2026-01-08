class Torus : Shape
{
    public double MajorRadius { get; }
    public double MinorRadius { get; }

    public Torus(double majorRadius, double minorRadius)
    {
        MajorRadius = majorRadius;
        MinorRadius = minorRadius;
    }

    public override void Accept(IShapeVisitor visitor)
    {
        visitor.VisitTorus(this);
    }
}
