using HospitalModel;
using HospitalNetworking.dto;

namespace HospitalNetworking.jsonprotocol;

public class Response
{
    public ResponseType Type { get; set; }
    public string ErrorMessage { get; set; }
    public bool EmailExists { get; set; }
    public AdminDTO Admin { get; set; }
    public SectionDTO Section { get; set; }
    public PharmacyDTO Pharmacy { get; set; }
    public DrugDTO Drug { get; set; }
    public DrugDTO[] Drugs { get; set; }
    public OrderDTO[] Orders { get; set; }
    public OrderDTO Order { get; set; }
    public List<KeyValuePair<OrderDTO, List<OrderItemDTO>>> OrderItems { get; set; }
    public OrderItemDTO[] Items { get; set; }
    
    public Response() { }

    public string ToString()
    {
        return base.ToString();
    }
}