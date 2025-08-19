public class Person
{
    public static List<Person> People { get; set; } = new List<Person>();

    public string Name { get; private set; }
    public string LastName { get; private set; }
    public int PhoneNum { get; set; }

    private DateTime date;

    public Person(string name, string lastName = "")
    {
        Name = name;
        LastName = lastName;
        PhoneNum = 0;
        People.Add(this);
    }

    public Person(string name, string lastName, int phoneNum)
    {
        Name = name;
        LastName = lastName;
        PhoneNum = phoneNum;
        People.Add(this);
    }

    public void SetBirthDate(DateTime date)
    {
        this.date = date;
    }

    private int Age()
    {
        DateTime today = DateTime.Today;
        return today.Year - date.Year;
    }

    public void Print()
    {
        Console.WriteLine($"Name: {Name} {LastName}\nAge: {Age()}");
    }
}