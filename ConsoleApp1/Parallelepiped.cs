class Parallelepiped : Shape
{
    public double Length { get; }
    public double Width { get; }
    public double Height { get; }

    public Parallelepiped(double length, double width, double height)
    {
        Length = length;
        Width = width;
        Height = height;
    }

    public override void Accept(IShapeVisitor visitor)
    {
        visitor.VisitParallelepiped(this);
    }
}
