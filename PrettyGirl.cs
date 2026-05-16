[Couple(Pair = "Student", Probability = 0.4, ChildType = "PrettyGirl")]
[Couple(Pair = "Botan", Probability = 0.1, ChildType = "PrettyGirl")]
public sealed class PrettyGirl : Human
{
    public string Patronymic { get; set; } = string.Empty;

    public PrettyGirl(string name) : base(name)
    {
    }

    public string PickName(int i)
    {
        return "Олена";
    }

    public string PickName()
    {
        return "Катерина";
    }
}