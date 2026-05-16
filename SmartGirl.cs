[Couple(Pair = "Student", Probability = 0.2, ChildType = "Girl")]
[Couple(Pair = "Botan", Probability = 0.5, ChildType = "Book")]
public sealed class SmartGirl : Human
{
    public string Patronymic { get; set; } = string.Empty;

    public SmartGirl(string name) : base(name)
    {
    }

    public string GenerateName()
    {
        return "Марина";
    }
}