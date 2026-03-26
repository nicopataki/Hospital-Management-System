namespace HospitalModel;

public class Order : Entity<long>
{
    public int Quantity { get; set; }
    public Section section { get; set; }
    public Status Status { get; set; }
    
    public Order() {}

    public Order(Section section, int quantity, Status status)
    {
        this.Quantity = quantity;
        this.section = section;
        this.Status = status;
    }

    public override string ToString()
    {
        return base.ToString();
    }
}