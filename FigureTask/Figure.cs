public class Figure
{
    protected int size;

    public Figure() { }

    public Figure(int size)
    {
        this.size = size;
    }

    public virtual double GetArea() => size;

    public override string ToString()
    {
        return "Size: " + size;
    }

    public static void RunTest()
    {
        List<Figure> figures = new List<Figure>();
        figures.Add(new Figure(2));
        figures.Add(new Circle(5));
        figures.Add(new Square(8));
        figures.ForEach(f => Console.WriteLine(f.ToString()));
    }
}