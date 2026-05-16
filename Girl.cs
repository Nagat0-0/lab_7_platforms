[Couple(Pair = "Student", Probability = 0.7, ChildType = "Girl")]
[Couple(Pair = "Botan", Probability = 0.3, ChildType = "SmartGirl")]
public class Girl : Human
{
    public string Patronymic { get; set; } = string.Empty;

    public Girl(string name) : base(name)
    {
    }

    public string CreateName(int i)
    {
        return "Марія";
    }

    public string CreateName()
    {
        return "Анна";
    }
}