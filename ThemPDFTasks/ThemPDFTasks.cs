public class ThemPDFTasks
{
    public static void RunAll()
    {
        CreateThemPersons();
        AddThemNumbers();
        AddThemBirthDates();
        PrintThemNumbers();
    }
    private static void CreateThemPersons()
    {
        new Person("Abraham", "Lincoln");
        new Person("Gilbert", "Skysovs");
        new Person("Flomme");
        new Person("Blomme");
        new Person("Alexandre");
    }

    private static void AddThemNumbers()
    {
        Person.People.ForEach(p =>
        {
            p.PhoneNum = int.Parse("1111111" + Person.People.IndexOf(p));
        });
    }

    private static void AddThemBirthDates()
    {
        Person.People.ForEach(p =>
        {
            Random r = new Random();
            int day = r.Next(1, 30);
            int month = r.Next(1, 12);
            int year = r.Next(1990, 2025);

            p.SetBirthDate(DateTime.Parse($"{day}/{month}/{year}"));
        });
    }

    private static void PrintThemNumbers()
    {
        List<int> talListe = new List<int>() { 2, 7, 8, 1, 3, 11, 55, 25, -4 };
        Console.Write("Not Sorted: ");
        talListe.ForEach(n => Console.Write($"{n}, "));
        Console.WriteLine();
        talListe.Sort();
        Console.Write("Sorted: ");
        talListe.ForEach(n => Console.Write($"{n}, "));
        Console.WriteLine();
    }
}