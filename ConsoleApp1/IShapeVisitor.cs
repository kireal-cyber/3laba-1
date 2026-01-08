interface IShapeVisitor
{
    void VisitSphere(Sphere sphere);
    void VisitCube(Cube cube);
    void VisitParallelepiped(Parallelepiped parallelepiped);
    void VisitTorus(Torus torus);
}
