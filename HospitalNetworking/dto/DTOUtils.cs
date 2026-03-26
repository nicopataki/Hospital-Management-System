using HospitalModel;

namespace HospitalNetworking.dto;

public static class DTOUtils
{
    public static AdminDTO ToAdminDTO(HospitalModel.Admin admin)
    {
        long id = admin.Id;
        string email = admin.Email;
        string password = admin.Password;
        return new AdminDTO(id, email, password);
    }

    public static HospitalModel.Admin getAdminDTO(AdminDTO adminDTO)
    {
        string email = adminDTO.Email;
        string password = adminDTO.Password;
        return new HospitalModel.Admin(email, password);
    }
    
    public static SectionDTO ToSectionDTO(HospitalModel.Section section)
    {
        long id = section.Id;
        string email = section.Email;
        string password = section.Password;
        return new SectionDTO(id, email, password);
    }
    
    public static HospitalModel.Section getSectionDTO(SectionDTO sectionDTO)
    {
        string email = sectionDTO.Email;
        string password = sectionDTO.Password;
        Section section = new HospitalModel.Section(email, password);
        section.Id = sectionDTO.Id;
        return section;
    }
    
    public static PharmacyDTO ToPharmacyDTO(HospitalModel.Pharmacy pharmacy)
    {
        long id = pharmacy.Id;
        string email = pharmacy.Email;
        string password = pharmacy.Password;
        return new PharmacyDTO(id, email, password);
    }
    
    public static HospitalModel.Pharmacy getPharmacyDTO(PharmacyDTO pharmacyDTO)
    {
        string email = pharmacyDTO.Email;
        string password = pharmacyDTO.Password;
        return new HospitalModel.Pharmacy(email, password);
    }

    public static DrugDTO ToDrugDTO(Drug drug)
    {
        long id = drug.Id;
        string name = drug.Name;
        float price = drug.Price;
        string description = drug.Description;
        return new DrugDTO(id, name, price, description);
    }

    public static Drug FromDrugDTO(DrugDTO drugDto)
    {
        Drug drug = new Drug
        {
            Id = drugDto.Id,
            Name = drugDto.Name,
            Price = drugDto.Price,
            Description = drugDto.Description
        };
        /*string name = drugDto.Name;
        float price = drugDto.Price;
        string description = drugDto.Description;
        Drug drug =  new Drug(name, price, description);
        drug.Id = (long)drugDto.Id;*/
        return drug;
    }

    public static OrderDTO ToOrderDTO(Order order)
    {
        if (order.Id.Equals(null))
            throw new ArgumentException("Order.section is null in ToOrderDTO");

        long id = order.Id;
        int quantity = order.Quantity;
        SectionDTO sectionDTO = ToSectionDTO(order.section);
        Status status = order.Status;
        return new OrderDTO(id, sectionDTO, quantity, status);
    }

    public static Order FromOrderDTO(OrderDTO orderDTO)
    {
        int quantity = orderDTO.Quantity;
        Section section = getSectionDTO(orderDTO.section);
        Status status = orderDTO.Status;
        Order order =  new Order(section, quantity, status);
        order.Id = (long)orderDTO.Id;
        return order;
    }

    public static OrderItemDTO ToOrderItemDTO(OrderItem orderItem)
    {
        long id = orderItem.Id;
        string drugName = orderItem.DrugName;
        int quantity = orderItem.Quantity;
        DrugDTO drugDto = ToDrugDTO(orderItem.Drug);
    
        // FIX: evită null aici
        OrderDTO orderDto = orderItem.Order != null ? ToOrderDTO(orderItem.Order) : null;

        return new OrderItemDTO(id, drugName, quantity, drugDto, orderDto);
    }

    public static OrderItem FromOrderItemDTO(OrderItemDTO orderDTO)
    {
        string drugName = orderDTO.DrugName;
        int quantity = orderDTO.Quantity;
        Drug drug = FromDrugDTO(orderDTO.Drug);
        Order order = FromOrderDTO(orderDTO.Order);
        return new OrderItem(drugName, quantity, drug, order);
    }
    
    public static Drug[] GetFromDTO(DrugDTO[] drugDTOs)
    {
        Drug[] drugs = new Drug[drugDTOs.Length];
        for (int i = 0; i < drugDTOs.Length; i++)
        {
            drugs[i] = FromDrugDTO(drugDTOs[i]);
        }
        return drugs;
    }
    
    public static DrugDTO[] GetDTO(Drug[] drugs)
    {
        DrugDTO[] drugDTOs = new DrugDTO[drugs.Length];
        for (int i = 0; i < drugDTOs.Length; i++)
        {
            drugDTOs[i] = ToDrugDTO(drugs[i]);
        }
        return drugDTOs;
    }
    
    public static Order[] GetFromDTO(OrderDTO[] orderDTOs)
    {
        Order[] orders = new Order[orderDTOs.Length];
        for (int i = 0; i < orderDTOs.Length; i++)
        {
            orders[i] = FromOrderDTO(orderDTOs[i]);
        }
        return orders;
    }
    public static OrderDTO[] GetDTO(Order[] orders)
    {
        OrderDTO[] orderDTOs = new OrderDTO[orders.Length];
        for (int i = 0; i < orders.Length; i++)
        {
            orderDTOs[i] = ToOrderDTO(orders[i]);
        }
        return orderDTOs;
    }

    public static ICollection<OrderItem> GetFromDTO(ICollection<OrderItemDTO> orderDTOs)
    {
        List<OrderItem> orderItems = new List<OrderItem>();

        foreach (var dto in orderDTOs)
        {
            OrderItem item = FromOrderItemDTO(dto);

            orderItems.Add(item);
        }

        return orderItems;
    }
    public static ICollection<OrderItemDTO> GetDTO(ICollection<OrderItem> orders)
    {
        List<OrderItemDTO> orderItemDTOs = new List<OrderItemDTO>();

        foreach (var dto in orders)
        {
            OrderItemDTO item = ToOrderItemDTO(dto);

            orderItemDTOs.Add(item);
        }

        return orderItemDTOs;
    }
    public static List<KeyValuePair<OrderDTO, List<OrderItemDTO>>> GetItemsToDTO(
        List<KeyValuePair<Order, List<OrderItem>>> items)
    {
        return items.Select(pair =>
            new KeyValuePair<OrderDTO, List<OrderItemDTO>>(
                ToOrderDTO(pair.Key),
                pair.Value.Select(ToOrderItemDTO).ToList()
            )
        ).ToList();
    }
    public static List<KeyValuePair<Order, List<OrderItem>>> GetItemsFromDTO(
        List<KeyValuePair<OrderDTO, List<OrderItemDTO>>> items)
    {
        if (items == null)
            return new List<KeyValuePair<Order, List<OrderItem>>>();

        var result = new List<KeyValuePair<Order, List<OrderItem>>>();

        foreach (var pair in items)
        {
            if (pair.Key == null) continue;
            var order = FromOrderDTO(pair.Key);
            var orderItemsDto = pair.Value ?? new List<OrderItemDTO>();
            var orderItems = orderItemsDto.Where(i => i != null).Select(FromOrderItemDTO).ToList();

            result.Add(new KeyValuePair<Order, List<OrderItem>>(order, orderItems));
        }

        return result;
    }
    
    public static OrderItem[] GetFromDTO(OrderItemDTO[] orderDTOs)
    {
        OrderItem[] orders = new OrderItem[orderDTOs.Length];
        for (int i = 0; i < orderDTOs.Length; i++)
        {
            orders[i] = FromOrderItemDTO(orderDTOs[i]);
        }
        return orders;
    }
    public static OrderItemDTO[] GetDTO(OrderItem[] orderItems)
    {
        if (orderItems == null)
            return Array.Empty<OrderItemDTO>();

        OrderItemDTO[] orderItemDTOs = new OrderItemDTO[orderItems.Length];
        for (int i = 0; i < orderItems.Length; i++)
        {
            orderItemDTOs[i] = orderItems[i] != null ? ToOrderItemDTO(orderItems[i]) : null;
        }
        return orderItemDTOs;
    }


}