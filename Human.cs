public abstract class Human : IHasName
{
    public string Name { get; protected set; }

    public Human(string name)
    {
        Name = name;
    }
}