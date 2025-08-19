public class PersonV2
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string LastName { get; set; }
    public string Address { get; set; }
    public int ZipCode { get; set; }
    public string City { get; set; }

    private static List<PersonV2> people = new List<PersonV2>();

    public PersonV2(string name, string lastName, string address, int zipCode, string city)
    {
        Name = name;
        LastName = lastName;
        Address = address;
        ZipCode = zipCode;
        City = city;
        people.Add(this);
        Id = people.IndexOf(this);
    }

    public void PrintInfo() => Console.WriteLine($"Id: {Id}\nFullname: {Name} {LastName}\nAddress: {Address}, {ZipCode} {City}");

    public static void PrintAll()
    {
        people.ForEach(p => p.PrintInfo());
        Console.WriteLine($"Total amount: {people.Count}");
    }

    public static void Test()
    {
        CreateRandomPeople(); // This method was created by ChatGPT because I'm lazy

        Console.WriteLine("Just One:");
        PersonV2.people[0].PrintInfo();
        Console.WriteLine("All of them:");
        PersonV2.PrintAll();
    }
    
    private static void CreateRandomPeople(int count = 5)
    {
        Random random = new Random();
        string[] firstNames = { "Alice", "Bob", "Charlie", "Diana", "Ethan", "Fiona" };
        string[] lastNames = { "Smith", "Johnson", "Brown", "Taylor", "Anderson" };
        string[] cities = { "New York", "Chicago", "Los Angeles", "Miami", "Seattle" };

        for (int i = 0; i < count; i++)
        {
            string name = firstNames[random.Next(firstNames.Length)];
            string lastName = lastNames[random.Next(lastNames.Length)];
            string address = $"{random.Next(100, 999)} Main St";
            int zipCode = random.Next(10000, 99999);
            string city = cities[random.Next(cities.Length)];

            new PersonV2(name, lastName, address, zipCode, city);
        }
    }
}