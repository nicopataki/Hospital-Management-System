using System.CodeDom;
using System.Collections;
using LabISS.domain;
using LabISS.repository;
using log4net;

namespace LabISS.service;

public class Service
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(Service));

    private IAdminRepo _adminRepo;
    private ISectionRepo _sectionRepo;
    private IPharmacyRepo _pharmacyRepo;
    private IDrugRepo _drugRepo;
    private IOrderRepo _orderRepo;
    private IOrderItemRepo _orderItemRepo;

    public Service(IAdminRepo adminRepo, ISectionRepo sectionRepo, IPharmacyRepo pharmacyRepo, IDrugRepo drugRepo, IOrderRepo orderRepo, IOrderItemRepo orderItemRepo)
    {
        this._adminRepo = adminRepo;
        this._sectionRepo = sectionRepo;
        this._pharmacyRepo = pharmacyRepo;
        this._drugRepo = drugRepo;
        this._orderRepo = orderRepo;
        this._orderItemRepo = orderItemRepo;
    }
    
    public IEnumerable<Drug> GetAllDrugs()
    {
        Log.Info("Getting all drugs");
        return _drugRepo.FindAll();
    }
    
    public IEnumerable<Order> GetAllOrders()
    {
        Log.Info("Getting all orders");
        return _orderRepo.FindAll();
    }

    public LabISS.domain.Admin? getAdminByEmail(string email, string password)
    {
        Log.Info("Getting admin by email");
        IEnumerable<LabISS.domain.Admin> admins = _adminRepo.FindAll();
        foreach (var a in admins)
        {
            if (a.Email == email && a.Password == password)
                return a;
        }

        return null;
    }
    
    public LabISS.domain.Section? getSectionByEmail(string email, string password)
    {
        Log.Info("Getting section by email");
        IEnumerable<LabISS.domain.Section> sections = _sectionRepo.FindAll();
        foreach (var s in sections)
        {
            if (s.Email == email && s.Password == password)
                return s;
        }

        return null;
    }
    
    public LabISS.domain.Pharmacy? getPharmacyByEmail(string email, string password)
    {
        Log.Info("Getting pharmacy by email");
        IEnumerable<LabISS.domain.Pharmacy> pharmacies = _pharmacyRepo.FindAll();
        foreach (var p in pharmacies)
        {
            if (p.Email == email && p.Password == password)
                return p;
        }

        return null;
    }

    public LabISS.domain.Admin AddAdmin(LabISS.domain.Admin admin)
    {
        Log.Info("Adding admin");
        return _adminRepo.Save(admin);
    }
    
    public LabISS.domain.Section AddSection(LabISS.domain.Section section)
    {
        Log.Info("Adding section");
        return _sectionRepo.Save(section);
    }
    
    public LabISS.domain.Pharmacy AddPharmacy(LabISS.domain.Pharmacy pharmacy)
    {
        Log.Info("Adding pharmacy");
        return _pharmacyRepo.Save(pharmacy);
    }

    public Drug? addDrug(Drug drug)
    {
        Log.Info("Adding drug");
        return _drugRepo.Save(drug);
    }

    public Order? addOrder(Order order, ICollection<OrderItem> orderItems)
    {
        Log.Info("Adding order");
        
        foreach (var orderItem in orderItems)
        {
            orderItem.Order = order;
            //_orderItemRepo.Save(orderItem);
        }
        return _orderRepo.Save(order);
    }

    public Drug? deleteDrug(Drug drug)
    {
        Log.Info("Deleting drug");
        var orderItems = _orderItemRepo.FindAll();
        foreach (var orderItem in orderItems)
        {
            if (orderItem.Drug.Id == drug.Id)
            {
                _orderItemRepo.Delete(orderItem.Id);
                _orderRepo.Delete(orderItem.Order.Id);
            }
        }
        //_drugRepo.Delete(drug.Id);
        return _drugRepo.Delete(drug.Id);
    }

    public Drug? findDrugByName(string name, float price, string description)
    {
        Log.Info("Searching for drug");
        IEnumerable<Drug> drugs = _drugRepo.FindAll();
        foreach (var d in drugs)
        {
            if (d.Name == name && d.Price == price && d.Description == description)
            {
                return d;
            }
        }
        return null;
    }

    public Drug? modifyDrug(Drug drug)
    {
        Log.Info("Updating drug");
        var orderItems = _orderItemRepo.FindAll();
        foreach (var orderItem in orderItems)
        {
            if (orderItem.Drug.Id == drug.Id)
            {
                orderItem.Drug = drug;
                orderItem.DrugName = drug.Name;
                _orderItemRepo.Update(orderItem);
            }
        }

        //_drugRepo.Update(drug);
        return _drugRepo.Update(drug);
    }

    public IEnumerable<Order> getOrdersByStatus(Status status)
    {
        Log.Info("Getting orders by status");
        IEnumerable<Order> orders = _orderRepo.FindAll();
        IEnumerable<Order> finals = orders.Where(o => o.Status == status);
        return finals;
    }
    
    public List<KeyValuePair<Order, List<OrderItem>>> GetAllOrdersForSection(LabISS.domain.Section section)
    {
        var orders = _orderRepo.FindAll();
        var orderItems = _orderItemRepo.FindAll();

        return orders
            .Where(order => order.section.Id == section.Id)
            .Select(order =>
            {
                var filteredOrderItems = orderItems
                    .Where(orderItem => orderItem.Order.Id == order.Id)
                    .ToList();

                return new KeyValuePair<Order, List<OrderItem>>(order, filteredOrderItems);
            })
            .ToList();
    }

    public void honorOrder(Order order)
    {
        Log.Info("Honoring order");
        order.Status = Status.HONORED;
        _orderRepo.Update(order);
    }
    
    public void refuseOrder(Order order)
    {
        Log.Info("Honoring order");
        order.Status = Status.REFUSED;
        _orderRepo.Update(order);
    }
    
    public List<OrderItem> GetAllOrderItemsForOrder(Order order)
    {
        var orderItems = _orderItemRepo.FindAll();
        return orderItems
            .Where(orderItem => orderItem.Order.Id == order.Id)
            .ToList();
    }

    public Order findOrderById(long orderId)
    {
        return _orderRepo.FindOne(orderId);
    }

    public LabISS.domain.Section getSectionById(long sectionId)
    {
        return _sectionRepo.FindOne(sectionId);
    }

}