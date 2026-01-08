class Sphere : Shape
{
    public double Radius { get; }

    public Sphere(double radius)
    {
        Radius = radius;
    }

    public override void Accept(IShapeVisitor visitor)
    {
        visitor.VisitSphere(this);
    }
}
