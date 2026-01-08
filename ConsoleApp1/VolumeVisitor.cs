class VolumeVisitor : IShapeVisitor
{
    public double Volume { get; private set; }

    public void VisitSphere(Sphere sphere)
    {
        Volume = 4.0 / 3.0 * Math.PI * Math.Pow(sphere.Radius, 3);
    }

    public void VisitCube(Cube cube)
    {
        Volume = Math.Pow(cube.Side, 3);
    }

    public void VisitParallelepiped(Parallelepiped p)
    {
        Volume = p.Length * p.Width * p.Height;
    }

    public void VisitTorus(Torus t)
    {
        Volume = 2 * Math.PI * Math.PI *
                 t.MajorRadius *
                 Math.Pow(t.MinorRadius, 2);
    }
}
