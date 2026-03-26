namespace HospitalNetworking.dto;

public class DrugDTO
{
    public long Id { get; set; }
    public string Name { get; set; }
    public float Price { get; set; }
    public string Description { get; set; }

    public DrugDTO(long Id, string name, float price, string description)
    {
        this.Id = Id;
        Name = name;
        Price = price;
        Description = description;
    }

    public override string ToString()
    {
        return $"Drug{{name='{Name}', price={Price}, description='{Description}'}}";
    }
}