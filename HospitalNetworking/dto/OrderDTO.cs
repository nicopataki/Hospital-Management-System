using HospitalModel;

namespace HospitalNetworking.dto;

public class OrderDTO
{
    public long Id { get; set; }
    public int Quantity { get; set; }
    public SectionDTO section { get; set; }
    public Status Status { get; set; }

    public OrderDTO(long Id, SectionDTO section, int quantity, Status status)
    {
        this.Id = Id;
        this.Quantity = quantity;
        this.section = section;
        this.Status = status;
    }

    public override string ToString()
    {
        return base.ToString();
    }
}