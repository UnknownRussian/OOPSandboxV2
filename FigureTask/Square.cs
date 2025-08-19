public class Square : Figure
{
    public Square(int size) : base(size) { }

    public override double GetArea()
    {
        return size * size;
    }

    public override string ToString()
    {
        return "Area (square): " + GetArea();
    }
}