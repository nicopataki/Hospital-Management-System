using HospitalModel;
using HospitalNetworking.dto;

namespace HospitalNetworking.jsonprotocol;

public class JsonProtocolUtils
{
    public static Request CreateAdminLoginRequest(HospitalModel.Admin admin)
    {
        var req = new Request
        {
            Type = RequestType.LOGIN_ADMIN,
            Admin = DTOUtils.ToAdminDTO(admin)
        };
        return req;
    }
    
    public static Request CreateSearchAdminByNameRequest(string name, string password)
    {
        var req = new Request
        {
            Type = RequestType.SEARCH_ADMIN,
            Name = name,
            Password = password
        };
        return req;
    }
    
    public static Request CreateSectionLoginRequest(HospitalModel.Section section)
    {
        var req = new Request
        {
            Type = RequestType.LOGIN_SECTION,
            Section = DTOUtils.ToSectionDTO(section)
        };
        return req;
    }
    
    public static Request CreateSearchSectionByNameRequest(string name, string password)
    {
        var req = new Request
        {
            Type = RequestType.SEARCH_SECTION,
            Name = name,
            Password = password
        };
        return req;
    }
    
    public static Request CreatePharmacyLoginRequest(HospitalModel.Pharmacy pharmacy)
    {
        var req = new Request
        {
            Type = RequestType.LOGIN_PHARMACY,
            Pharmacy = DTOUtils.ToPharmacyDTO(pharmacy)
        };
        return req;
    }
    
    public static Request CreateSearchPharmacyByNameRequest(string name, string password)
    {
        var req = new Request
        {
            Type = RequestType.SEARCH_PHARMACY,
            Name = name,
            Password = password
        };
        return req;
    }

    public static Request CreateAddAdminRequest(HospitalModel.Admin admin)
    {
        var req = new Request
        {
            Type = RequestType.ADD_ADMIN,
            Admin = DTOUtils.ToAdminDTO(admin)
        };
        return req;
    }
    
    public static Request CreateAddSectionRequest(HospitalModel.Section section)
    {
        var req = new Request
        {
            Type = RequestType.ADD_SECTION,
            Section = DTOUtils.ToSectionDTO(section)
        };
        return req;
    }
    
    public static Request CreateAddPharmacyRequest(HospitalModel.Pharmacy pharmacy)
    {
        var req = new Request
        {
            Type = RequestType.ADD_PHARMACY,
            Pharmacy = DTOUtils.ToPharmacyDTO(pharmacy)
        };
        return req;
    }
    
    public static Request CreateEmailExistsRequest(string email)
    {
        return new Request
        {
            Type = RequestType.EMAIL_EXISTS,
            Name = email
        };
    }

    public static Request CreateLogoutAdminRequest(HospitalModel.Admin admin)
    {
        var req = new Request
        {
            Type = RequestType.LOGOUT_ADMIN,
            Admin = DTOUtils.ToAdminDTO(admin)
        };
        return req;
    }
    public static Request CreateLogoutSectionRequest(HospitalModel.Section section)
    {
        var req = new Request
        {
            Type = RequestType.LOGOUT_SECTION,
            Section = DTOUtils.ToSectionDTO(section)
        };
        return req;
    }
    public static Request CreateLogoutPharmacyRequest(HospitalModel.Pharmacy pharmacy)
    {
        var req = new Request
        {
            Type = RequestType.LOGOUT_PHARMACY,
            Pharmacy = DTOUtils.ToPharmacyDTO(pharmacy)
        };
        return req;
    }
    public static Request CreateGetAllDrugsRequest()
    {
        var req = new Request
        {
            Type = RequestType.GET_ALL_DRUGS
        };
        return req;
    }
    public static Request CreateGetAllOrdersRequest()
    {
        var req = new Request
        {
            Type = RequestType.GET_ALL_ORDERS
        };
        return req;
    }
    public static Request CreateGetPendingOrdersRequest()
    {
        var req = new Request
        {
            Type = RequestType.GET_PENDING_ORDERS
        };
        return req;
    }

    public static Request CreateAddDrugRequest(Drug drug)
    {
        var req = new Request
        {
            Type = RequestType.ADD_DRUG,
            Drug = DTOUtils.ToDrugDTO(drug)
        };
        return req;
    }
    
    public static Request CreateDeleteDrugRequest(Drug drug)
    {
        var req = new Request
        {
            Type = RequestType.DELETE_DRUG,
            Drug = DTOUtils.ToDrugDTO(drug)
        };
        return req;
    }
    
    public static Request CreateModifyDrugRequest(Drug drug)
    {
        var req = new Request
        {
            Type = RequestType.MODIFY_DRUG,
            Drug = DTOUtils.ToDrugDTO(drug)
        };
        return req;
    }

    public static Request CreateFindDrugByName(string name, float price, string description)
    {
        var req = new Request
        {
            Type = RequestType.FIND_DRUG_BY_NAME,
            Name = name,
            Price = price,
            Description = description
        };
        return req;
    }
    public static Request CreateAddOrderRequest(Order order)
    {
        var req = new Request
        {
            Type = RequestType.ADD_ORDER,
            Order = DTOUtils.ToOrderDTO(order)
        };
        return req;
    }
    public static Request CreateAddOrderItemRequest(ICollection<OrderItem> orderItems)
    {
        var req = new Request
        {
            Type = RequestType.ADD_ORDER_ITEM,
            OrderItems = DTOUtils.GetDTO(orderItems)
        };
        return req;
    }
    public static Request CreateGetOrdersForSectionRequest(Section section)
    {
        var req = new Request
        {
            Type = RequestType.GET_ORDERS_FOR_SECTION,
            Section = DTOUtils.ToSectionDTO(section)
        };
        return req;
    }
    public static Request CreateFindOrderByUdRequest(long Id)
    {
        return new Request
        {
            Type = RequestType.FIND_ORDER_BY_ID,
            Id = Id
        };
    }

    public static Request CreateGetOrderItems(Order order)
    {
        return new Request
        {
            Type = RequestType.GET_ORDER_ITEMS,
            Order = DTOUtils.ToOrderDTO(order)
        };
    }
    
    public static Request CreateModifyOrderRequest(Order order)
    {
        var req = new Request
        {
            Type = RequestType.MODIFY_ORDER,
            Order = DTOUtils.ToOrderDTO(order)
        };
        return req;
    }
    
    public static Response CreateOkResponse()
    {
        var resp = new Response
        {
            Type = ResponseType.OK
        };
        return resp;
    }

    public static Response CreateErrorResponse(string errorMessage)
    {
        var resp = new Response
        {
            Type = ResponseType.ERROR,
            ErrorMessage = errorMessage
        };
        return resp;
    }

    public static Response CreateSearchAdminResponse(HospitalModel.Admin admin)
    {
        var resp = new Response
        {
            Type = ResponseType.SEARCH_ADMIN,
            Admin = DTOUtils.ToAdminDTO(admin)
        };
        return resp;
    }

    public static Response CreateSearchSectionResponse(HospitalModel.Section section)
    {
        var resp = new Response
        {
            Type = ResponseType.SEARCH_SECTION,
            Section = DTOUtils.ToSectionDTO(section)
        };
        return resp;
    }

    public static Response CreateSearchPharmacyResponse(HospitalModel.Pharmacy pharmacy)
    {
        var resp = new Response
        {
            Type = ResponseType.SEARCH_PHARMACY,
            Pharmacy = DTOUtils.ToPharmacyDTO(pharmacy)
        };
        return resp;
    }

    public static Response CreateEmailExistsResponse(bool exists)
    {
        var resp = new Response
        {
            Type = ResponseType.OK,
            EmailExists = exists
        };
        return resp;
    }
    public static Response CreateGetAllDrugsResponse(Drug[] drugs)
    {
        var resp = new Response
        {
            Type = ResponseType.GET_ALL_DRUGS,
            Drugs = DTOUtils.GetDTO(drugs)
        };
        return resp;
    }
    public static Response CreateGetAllOrdersResponse(Order[] orders)
    {
        var resp = new Response
        {
            Type = ResponseType.GET_ALL_ORDERS,
            Orders = DTOUtils.GetDTO(orders)
        };
        return resp;
    }
    public static Response CreateGetPendingOrdersResponse(List<KeyValuePair<Order, List<OrderItem>>> orders)
    {
        var resp = new Response
        {
            Type = ResponseType.GET_PENDING_ORDERS,
            OrderItems = DTOUtils.GetItemsToDTO(orders)
        };
        return resp;
    }

    public static Response CreateNewDrugResponse(Drug drug)
    {
        var resp = new Response
        {
            Type = ResponseType.NEW_DRUG,
            Drug = DTOUtils.ToDrugDTO(drug)
        };
        return resp;
    }

    public static Response CreateOrderModifiedResponse(Order order)
    {
        var resp = new Response
        {
            Type = ResponseType.ORDER_MODIFIED,
            Order = DTOUtils.ToOrderDTO(order)
        };
        return resp;
    }
    public static Response CreateFindDrugResponse(Drug drug)
    {
        var resp = new Response
        {
            Type = ResponseType.FIND_DRUG_BY_NAME,
            Drug = DTOUtils.ToDrugDTO(drug)
        };
        return resp;
    }
    public static Response CreateGetOrdersForSectionResponse(List<KeyValuePair<Order, List<OrderItem>>> orders)
    {
        var resp = new Response
        {
            Type = ResponseType.GET_ORDERS_FOR_SECTION,
            OrderItems = DTOUtils.GetItemsToDTO(orders)
        };
        return resp;
    }
    public static Response CreateFindOrderByIdResponse(Order order)
    {
        var resp = new Response
        {
            Type = ResponseType.FIND_ORDER_BY_ID,
            Order = DTOUtils.ToOrderDTO(order)
        };
        return resp;
    }
    public static Response CreateGetOrderItemsResponse(OrderItem[] orders)
    {
        var resp = new Response
        {
            Type = ResponseType.GET_ORDER_ITEMS,
            Items = DTOUtils.GetDTO(orders)
        };
        return resp;
    }
}