using System;
using System.Collections.Generic;
using System.IO;

#region Core Domain

public abstract class Animal
{
    public string Name { get; set; }
    public string Species { get; protected set; }
    public DateTime Birthdate { get; set; }
    public string Sound { get; protected set; }

    protected Animal(string name, DateTime birthdate, string species, string sound)
    {
        Name = name;
        Birthdate = birthdate;
        Species = species;
        Sound = sound;
    }

    public virtual void MakeSound() => Console.WriteLine($"{Name} ({Species}) says: {Sound}");
    public virtual void Eat()       => Console.WriteLine($"{Name} ({Species}) is eating.");
    public virtual void Sleep()     => Console.WriteLine($"{Name} ({Species}) is sleeping.");

    /// <summary>Age in whole years.</summary>
    public virtual int GetAge()
    {
        var today = DateTime.Today;
        int age = today.Year - Birthdate.Year;
        if (today < Birthdate.AddYears(age)) age--;
        return age;
    }

    public override string ToString()
        => $"{Name} [{Species}], {GetAge()} yrs, sound='{Sound}'";
}

// Specific animals
public class Lion : Animal
{
    public Lion(string name, DateTime birthdate) : base(name, birthdate, "Lion", "Roar!") { }
    public void Hunt() => Console.WriteLine($"{Name} the lion is hunting...");
}

public class Elephant : Animal
{
    public Elephant(string name, DateTime birthdate) : base(name, birthdate, "Elephant", "Pawoo!") { }
    public void Shower() => Console.WriteLine($"{Name} the elephant sprays water with its trunk!");
}

public class Giraffe : Animal
{
    public Giraffe(string name, DateTime birthdate) : base(name, birthdate, "Giraffe", "Hum!") { }
    public void StretchNeck() => Console.WriteLine($"{Name} the giraffe stretches its neck to reach leaves.");
}

public class Penguin : Animal
{
    public Penguin(string name, DateTime birthdate) : base(name, birthdate, "Penguin", "Honk!") { }
    public void Slide() => Console.WriteLine($"{Name} the penguin slides on its belly!");
}

public class Enclosure
{
    public string Name { get; set; }
    public int Size { get; set; } // m^2
    private readonly List<Animal> _animals = new();

    public Enclosure(string name, int size)
    {
        Name = name;
        Size = size;
    }

    public IReadOnlyList<Animal> Animals => _animals;

    public void AddAnimal(Animal animal)
    {
        if (animal == null) return;
        _animals.Add(animal);
        Console.WriteLine($"Added {animal.Name} ({animal.Species}) to enclosure '{Name}'.");
    }

    public void RemoveAnimal(Animal animal)
    {
        if (animal == null) return;
        if (_animals.Remove(animal))
            Console.WriteLine($"Removed {animal.Name} from enclosure '{Name}'.");
    }

    public void ListAnimals()
    {
        Console.WriteLine($"Enclosure '{Name}' ({Size} m²) animals:");
        if (_animals.Count == 0)
        {
            Console.WriteLine("  (none)");
            return;
        }
        foreach (var a in _animals)
            Console.WriteLine($"  - {a}");
    }
}

public class Zookeeper
{
    public string Name { get; set; }
    public int Age { get; set; }
    public Enclosure AssignedEnclosure { get; set; }

    public Zookeeper(string name, int age, Enclosure assignedEnclosure)
    {
        Name = name;
        Age = age;
        AssignedEnclosure = assignedEnclosure;
    }

    public void FeedAnimals()
    {
        if (AssignedEnclosure == null) { Console.WriteLine($"{Name} has no assigned enclosure."); return; }
        Console.WriteLine($"{Name} feeds animals in '{AssignedEnclosure.Name}'.");
        foreach (var a in AssignedEnclosure.Animals) a.Eat();
    }

    public void CleanEnclosure()
    {
        if (AssignedEnclosure == null) { Console.WriteLine($"{Name} has no assigned enclosure."); return; }
        Console.WriteLine($"{Name} cleans enclosure '{AssignedEnclosure.Name}'.");
    }
}

public class Zoo
{
    public string Name { get; set; }
    private readonly List<Enclosure> _enclosures = new();
    private readonly List<Zookeeper> _zookeepers = new();

    public Zoo(string name) { Name = name; }
    public IReadOnlyList<Enclosure> Enclosures => _enclosures;
    public IReadOnlyList<Zookeeper> Zookeepers => _zookeepers;

    public void AddEnclosure(Enclosure enclosure)
    {
        if (enclosure == null) return;
        _enclosures.Add(enclosure);
        Console.WriteLine($"Zoo '{Name}' added enclosure '{enclosure.Name}'.");
    }

    public void AddZookeeper(Zookeeper z)
    {
        if (z == null) return;
        _zookeepers.Add(z);
        Console.WriteLine($"Zoo '{Name}' hired zookeeper {z.Name}.");
    }

    public void ListAllAnimals()
    {
        Console.WriteLine($"\nAll animals in '{Name}':");
        foreach (var enc in _enclosures)
        {
            Console.WriteLine($"- Enclosure '{enc.Name}':");
            if (enc.Animals.Count == 0) { Console.WriteLine("  (none)"); continue; }
            foreach (var a in enc.Animals) Console.WriteLine($"  - {a}");
        }
    }

    /// <summary>Simple daily routine: feed, clean, and animals make sounds.</summary>
    public void RunDailyRoutine()
    {
        Console.WriteLine($"\n--- Daily routine at {Name} ---");
        foreach (var zk in _zookeepers)
        {
            zk.FeedAnimals();
            zk.CleanEnclosure();
        }

        foreach (var enc in _enclosures)
            foreach (var a in enc.Animals)
                a.MakeSound();

        Console.WriteLine("--- End of day ---\n");
    }

    /// <summary>Write a simple text report to a file (filesystem requirement).</summary>
    public void WriteReport(string filePath)
    {
        using var sw = new StreamWriter(filePath);
        sw.WriteLine($"Zoo Report: {Name}");
        sw.WriteLine($"Date: {DateTime.Now}");
        sw.WriteLine();
        foreach (var enc in _enclosures)
        {
            sw.WriteLine($"Enclosure: {enc.Name} ({enc.Size} m²)");
            if (enc.Animals.Count == 0) sw.WriteLine("  (no animals)");
            foreach (var a in enc.Animals)
                sw.WriteLine($"  - {a.Name} [{a.Species}] age {a.GetAge()} sound='{a.Sound}'");
            sw.WriteLine();
        }
    }
}

#endregion

#region Extras

public class Visitor
{
    public string Name { get; set; }
    public Visitor(string name) { Name = name; }

    public void Visit(Zoo zoo)
    {
        Console.WriteLine($"\nVisitor {Name} is touring '{zoo.Name}':");
        foreach (var enc in zoo.Enclosures)
        {
            Console.WriteLine($"  Looking at enclosure '{enc.Name}'...");
            foreach (var a in enc.Animals)
                Console.WriteLine($"    Sees {a.Name} the {a.Species} (age {a.GetAge()})");
        }
    }
}

#endregion

#region Demo Runner (call this later)

public static class ZooDemo
{
    public static void Run()
    {
        // Build a zoo
        var zoo = new Zoo("Nordic Zoo");

        // Enclosures
        var savannah = new Enclosure("Savannah", 2500);
        var arctic    = new Enclosure("Arctic Zone", 900);
        var plains    = new Enclosure("Plains", 1500);

        zoo.AddEnclosure(savannah);
        zoo.AddEnclosure(arctic);
        zoo.AddEnclosure(plains);

        // Animals
        var simba   = new Lion("Simba", new DateTime(2018, 5, 12));
        var nala    = new Lion("Nala",  new DateTime(2019, 8, 3));
        var dumbo   = new Elephant("Dumbo", new DateTime(2015, 2, 20));
        var geoff   = new Giraffe("Geoff", new DateTime(2016, 10, 1));
        var pingu   = new Penguin("Pingu", new DateTime(2021, 1, 15));
        var skipper = new Penguin("Skipper", new DateTime(2020, 6, 9));

        savannah.AddAnimal(simba);
        savannah.AddAnimal(nala);
        savannah.AddAnimal(geoff);
        plains.AddAnimal(dumbo);
        arctic.AddAnimal(pingu);
        arctic.AddAnimal(skipper);

        // Zookeepers
        var alice = new Zookeeper("Alice", 34, savannah);
        var bjorn = new Zookeeper("Bjorn", 41, arctic);
        var cara  = new Zookeeper("Cara", 29, plains);

        zoo.AddZookeeper(alice);
        zoo.AddZookeeper(bjorn);
        zoo.AddZookeeper(cara);

        // Interactions
        zoo.ListAllAnimals();
        zoo.RunDailyRoutine();

        // Some animal-specific actions
        simba.Hunt();
        dumbo.Shower();
        geoff.StretchNeck();
        pingu.Slide();

        // Visitor
        var visitor = new Visitor("Sofie");
        visitor.Visit(zoo);

        // Save a simple report
        string reportPath = Path.Combine(Directory.GetCurrentDirectory(), "zoo_report.txt");
        zoo.WriteReport(reportPath);
        Console.WriteLine($"\nReport written to: {reportPath}");
    }
}

#endregion
