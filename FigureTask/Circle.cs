public class Circle : Figure
{
    public Circle(int size) : base(size) { }

    public override double GetArea()
    {
        return 3.14 * (size * size);
    }

    public override string ToString()
    {
        return "Area (circle): " + GetArea();
    }
}