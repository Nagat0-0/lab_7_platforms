[Couple(Pair = "Girl", Probability = 0.7, ChildType = "SmartGirl")]
[Couple(Pair = "PrettyGirl", Probability = 1.0, ChildType = "PrettyGirl")]
[Couple(Pair = "SmartGirl", Probability = 0.8, ChildType = "Book")]
public class Botan : Human
{
    public string Patronymic { get; set; } = string.Empty;

    public Botan(string name) : base(name)
    {
    }

    public string SuggestName(int i)
    {
        return "Енциклопедія";
    }

    public string SuggestName()
    {
        return "Жанна";
    }
}