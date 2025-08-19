using System;
using System.Collections.Generic;

public class Beer : IComparable<Beer>
{
    // Properties
    public string Navn { get; set; }
    public BeerType Slags { get; set; }
    public float Procent { get; set; }   // Alcohol percentage
    public int Volumen { get; set; }     // In centiliters

    // Constructors
    public Beer() { }

    public Beer(string navn, BeerType slags, float procent, int volumen)
    {
        Navn = navn;
        Slags = slags;
        Procent = procent;
        Volumen = volumen;
    }

    // ToString override
    public override string ToString()
    {
        return $"{Navn} ({Slags}) - {Procent:F1}% - {Volumen} cl - {GetUnits():F2} units";
    }

    // Calculate alcohol units
    public double GetUnits()
    {
        return (Volumen * Procent) / 150.0;
    }

    // Implement IComparable (default: sort by Name)
    public int CompareTo(Beer other)
    {
        if (other == null) return 1;
        return this.Navn.CompareTo(other.Navn);
    }

    // Operator + overload
    public static Beer operator +(Beer a, Beer b)
    {
        int newVolume = a.Volumen + b.Volumen;

        // Weighted average of percentage
        float newProcent = (float)(((a.Volumen * a.Procent) + (b.Volumen * b.Procent)) / newVolume);

        // Determine type: if same, keep it; else it's Mix
        BeerType newType = (a.Slags == b.Slags) ? a.Slags : BeerType.Mix;

        return new Beer($"{a.Navn}-{b.Navn} Mix", newType, newProcent, newVolume);
    }

    // Static Test method
    public static void Test()
    {
        List<Beer> beers = new List<Beer>
        {
            new Beer("Carlsberg", BeerType.Pilsner, 4.6f, 33),
            new Beer("Tuborg", BeerType.Lager, 4.5f, 50),
            new Beer("Paulaner", BeerType.Münchener, 5.5f, 50),
            new Beer("Guinness", BeerType.Porter, 4.2f, 44),
            new Beer("Bockbier", BeerType.Bock, 6.5f, 33)
        };

        // Test ToString
        Console.WriteLine("Beers:");
        beers.ForEach(b => Console.WriteLine(b));

        // Test + operator
        Console.WriteLine("\nMixing Carlsberg and Tuborg:");
        Beer mix = beers[0] + beers[1];
        Console.WriteLine(mix);

        // Sorting with IComparable (by Navn)
        Console.WriteLine("\nSorted by name:");
        beers.Sort();
        beers.ForEach(b => Console.WriteLine(b));

        // Sorting with custom comparers
        Console.WriteLine("\nSorted by alcohol percentage:");
        beers.Sort(new BeerComparerByProcent());
        beers.ForEach(b => Console.WriteLine(b));

        Console.WriteLine("\nSorted by volume:");
        beers.Sort(new BeerComparerByVolume());
        beers.ForEach(b => Console.WriteLine(b));

        Console.WriteLine("\nSorted by units:");
        beers.Sort(new BeerComparerByUnits());
        beers.ForEach(b => Console.WriteLine(b));
    }
}

// Enum for beer types
public enum BeerType
{
    Lager,
    Pilsner,
    Münchener,
    WienerDortmunder,
    Bock,
    Doppelbock,
    Porter,
    Mix
}

// Comparer classes
public class BeerComparerByProcent : IComparer<Beer>
{
    public int Compare(Beer x, Beer y) => x.Procent.CompareTo(y.Procent);
}

public class BeerComparerByVolume : IComparer<Beer>
{
    public int Compare(Beer x, Beer y) => x.Volumen.CompareTo(y.Volumen);
}

public class BeerComparerByUnits : IComparer<Beer>
{
    public int Compare(Beer x, Beer y) => x.GetUnits().CompareTo(y.GetUnits());
}

public class BeerComparerBySlags : IComparer<Beer>
{
    public int Compare(Beer x, Beer y) => x.Slags.CompareTo(y.Slags);
}
