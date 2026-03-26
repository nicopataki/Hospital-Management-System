namespace HospitalModel;

public class Drug : Entity<long>
{
    public string Name { get; set; }
    public float Price { get; set; }
    public string Description { get; set; }

    public Drug() { }

    public Drug(string name, float price, string description)
    {
        Name = name;
        Price = price;
        Description = description;
    }

    public override string ToString()
    {
        return $"Drug{{name='{Name}', price={Price}, description='{Description}'}}";
    }
}