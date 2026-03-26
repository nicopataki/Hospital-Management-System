namespace HospitalNetworking.dto;

public class OrderItemDTO
{
    public long Id { get; set; }
    public string DrugName{get;set;}
    public int Quantity{get;set;}
    public DrugDTO Drug{get;set;}
    public OrderDTO Order{get;set;}

    public OrderItemDTO(long Id, string drugName, int quantity, DrugDTO drug, OrderDTO order)
    {
        this.Id = Id;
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