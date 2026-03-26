using HospitalModel;
using HospitalNetworking.dto;

namespace HospitalNetworking.jsonprotocol;

public class Request
{
    public RequestType Type { get; set; }
    public AdminDTO Admin { get; set; }
    public SectionDTO Section { get; set; }
    public PharmacyDTO Pharmacy { get; set; }
    public DrugDTO Drug { get; set; }
    public float Price { get; set; }
    public string Description { get; set; }
    
    public string Name { get; set; }
    public string Password { get; set; }
    
    public OrderDTO Order { get; set; }
    public long Id { get; set; } 
    public ICollection<OrderItemDTO> OrderItems { get; set; }
    public List<KeyValuePair<OrderDTO, List<OrderItemDTO>>> OrderItemsForSection { get; set; }
    
    public new string ToString()
    {
        return base.ToString();
    }
}