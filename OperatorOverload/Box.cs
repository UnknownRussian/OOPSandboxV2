using System;
using System.Collections.Generic;

public class Box : IComparable<Box>
{
    public double Height { get; set; }
    public double Width { get; set; }
    public double Length { get; set; }
    public BoxType boxType { get; set; }

    public Box() { }

    public Box(double height, double width, double length, BoxType boxType)
    {
        Height = height;
        Width = width;
        Length = length;
        this.boxType = boxType;
    }

    // ToString override
    public override string ToString()
    {
        return $"Box ({boxType}) - H:{Height:F2}, W:{Width:F2}, L:{Length:F2}, Volume:{GetVolume():F2}";
    }

    // Calculate volume
    public double GetVolume()
    {
        return Height * Width * Length;
    }

    // Operator + overload
    public static Box operator +(Box a, Box b)
    {
        // Calculate combined dimensions (add them)
        double newHeight = (a.Height + b.Height) * 0.95; // 5% loss
        double newWidth = (a.Width + b.Width) * 0.95;
        double newLength = (a.Length + b.Length) * 0.95;

        BoxType newType;

        if (a.boxType == BoxType.Small && b.boxType == BoxType.Small)
        {
            newType = BoxType.Medium;
        }
        else
        {
            newType = BoxType.Large;
        }

        return new Box(newHeight, newWidth, newLength, newType);
    }

    // Sorting (by volume)
    public int CompareTo(Box other)
    {
        if (other == null) return 1;
        return this.GetVolume().CompareTo(other.GetVolume());
    }

    // Test method instead of Main
    public static void Test()
    {
        List<Box> boxes = new List<Box>();

        // Using constructor with parameters
        Box b1 = new Box(2, 3, 4, BoxType.Small);
        Box b2 = new Box(3, 4, 5, BoxType.Small);
        Box b3 = new Box(10, 10, 10, BoxType.Medium);

        // Using default constructor
        Box b4 = new Box { Height = 5, Width = 5, Length = 5, boxType = BoxType.Medium };
        Box b5 = new Box { Height = 20, Width = 15, Length = 10, boxType = BoxType.Large };

        // Add boxes
        boxes.AddRange(new[] { b1, b2, b3, b4, b5 });

        // Combine 2 boxes
        Box combined = b1 + b2;
        boxes.Add(combined);

        Console.WriteLine("All boxes:");
        foreach (var box in boxes)
        {
            Console.WriteLine(box);
        }

        Console.WriteLine("\nSorted boxes (by volume):");
        boxes.Sort();
        foreach (var box in boxes)
        {
            Console.WriteLine(box);
        }
    }
}

public enum BoxType
{
    Small,
    Medium,
    Large
}
