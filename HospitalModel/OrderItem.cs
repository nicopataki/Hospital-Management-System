namespace HospitalModel;

public class OrderItem : Entity<long>
{
    public string DrugName{get;set;}
    public int Quantity{get;set;}
    public Drug Drug{get;set;}
    public Order Order{get;set;}

    public OrderItem() { }

    public OrderItem(string drugName, int quantity, Drug drug, Order order)
    {
        this.DrugName = drugName;
        this.Quantity = quantity;
        this.Drug = drug;
        this.Order = order;
    }

    public override string ToString()
    {
        return base.ToString();
    }
}