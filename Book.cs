public class Book : IHasName
{
    public string Name { get; private set; }

    public Book()
    {
        Name = "Шерлок Холмс";
    }

    public Book(string name)
    {
        Name = name;
    }
}