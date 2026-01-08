class Program
{
    static void Main()
    {
        Shape[] shapes =
        {
            new Sphere(5),
            new Cube(3),
            new Parallelepiped(2, 4, 6),
            new Torus(5, 2)
        };

        var volumeVisitor = new VolumeVisitor();

        foreach (var shape in shapes)
        {
            shape.Accept(volumeVisitor);
            Console.WriteLine(
                $"{shape.GetType().Name}: Volume = {volumeVisitor.Volume:F2}"
            );
        }
    }
}
