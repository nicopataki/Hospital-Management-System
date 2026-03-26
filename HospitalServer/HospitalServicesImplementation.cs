using HospitalClient.utils;
using HospitalModel;
using HospitalServices;
using LabISS.repository;

namespace HospitalServer;

public class HospitalServicesImplementation : IHospitalServices
{
    private readonly IAdminRepo adminRepo;
    private readonly ISectionRepo sectionRepo;
    private readonly IPharmacyRepo pharmacyRepo;
    private readonly IOrderRepo orderRepo;
    private readonly IDrugRepo drugRepo;
    private readonly IOrderItemRepo orderItemRepo;
    
    private readonly Dictionary<string, IHospitalObserver> loggedClients;

    public HospitalServicesImplementation(IAdminRepo adminRepo, ISectionRepo sectionRepo, IPharmacyRepo pharmacyRepo, IOrderRepo orderRepo, IDrugRepo drugRepo, IOrderItemRepo orderItemRepo)
    {
        this.adminRepo = adminRepo;
        this.sectionRepo = sectionRepo;
        this.pharmacyRepo = pharmacyRepo;
        this.orderRepo = orderRepo;
        this.drugRepo = drugRepo;
        this.orderItemRepo = orderItemRepo;
        loggedClients = new Dictionary<string, IHospitalObserver>();
    }

    public HospitalModel.Admin LoginAdmin(HospitalModel.Admin admin, IHospitalObserver client)
    {
        HospitalModel.Admin? foundAdmin = SearchAdminByName(admin.Email, admin.Password);
        if (foundAdmin != null)
        {
            if (loggedClients.ContainsKey(foundAdmin.Email))
                throw new HospitalException("User already logged in.");
            if (!PasswordHasher.VerifyPassword(admin.Password, foundAdmin.Password))
                throw new HospitalException("Autentificare eșuată");
            else
            {
                loggedClients[admin.Email] = client;
                Console.WriteLine("Logged clients: " + string.Join(", ", loggedClients.Keys));
            }
        }
        else
            throw new HospitalException("Authentication failed.");
        return foundAdmin;
    }
    
    public HospitalModel.Section LoginSection(HospitalModel.Section section, IHospitalObserver client)
    {
        HospitalModel.Section foundSection = SearchSectionByName(section.Email, section.Password);
        if (foundSection != null)
        {
            if (loggedClients.ContainsKey(foundSection.Email))
                throw new HospitalException("User already logged in.");
            if (!PasswordHasher.VerifyPassword(section.Password, foundSection.Password))
                throw new HospitalException("Autentificare eșuată");
            else
            {
                loggedClients[section.Email] = client;
                Console.WriteLine("Logged clients: " + string.Join(", ", loggedClients.Keys));
            }
        }
        else
            throw new HospitalException("Authentication failed.");
        return foundSection;
    }
    
    public HospitalModel.Pharmacy LoginPharmacy(HospitalModel.Pharmacy pharmacy, IHospitalObserver client)
    {
        HospitalModel.Pharmacy foundPharmacy = SearchPharmacyByName(pharmacy.Email, pharmacy.Password);
        if (foundPharmacy != null)
        {
            if (loggedClients.ContainsKey(foundPharmacy.Email))
                throw new HospitalException("User already logged in.");
            if (!PasswordHasher.VerifyPassword(pharmacy.Password, foundPharmacy.Password))
                throw new HospitalException("Autentificare eșuată");
            else
            {
                loggedClients[pharmacy.Email] = client;
                Console.WriteLine("Logged clients: " + string.Join(", ", loggedClients.Keys));
            }
        }
        else
            throw new HospitalException("Authentication failed.");
        return foundPharmacy;
    }

    public HospitalModel.Admin? SearchAdminByName(string name, string password)
    {
        IEnumerable<HospitalModel.Admin> admins = adminRepo.FindAll();
        return admins.FirstOrDefault(manager =>
            manager.Email.Equals(name));
    }
    
    public HospitalModel.Section? SearchSectionByName(string name, string password)
    {
        IEnumerable<HospitalModel.Section> sections = sectionRepo.FindAll();
        return sections.FirstOrDefault(section =>
            section.Email.Equals(name));
    }
    
    public HospitalModel.Pharmacy? SearchPharmacyByName(string name, string password)
    {
        IEnumerable<HospitalModel.Pharmacy> pharmacies = pharmacyRepo.FindAll();
        return pharmacies.FirstOrDefault(pharmacy =>
            pharmacy.Email.Equals(name));
    }

    public HospitalModel.Admin AddAdmin(HospitalModel.Admin admin, IHospitalObserver client)
    {
        HospitalModel.Admin a = adminRepo.Save(admin) ?? throw new HospitalException("Error adding admin.");
        loggedClients[admin.Email] = client;
        Console.WriteLine("Logged clients: " + string.Join(", ", loggedClients.Keys));
        return a;
    }
    
    public HospitalModel.Section AddSection(HospitalModel.Section section, IHospitalObserver client)
    {
        HospitalModel.Section s = sectionRepo.Save(section) ?? throw new HospitalException("Error adding section.");
        loggedClients[section.Email] = client;
        Console.WriteLine("Logged clients: " + string.Join(", ", loggedClients.Keys));
        return s;
    }
    
    public HospitalModel.Pharmacy AddPharmacy(HospitalModel.Pharmacy pharmacy, IHospitalObserver client)
    {
        HospitalModel.Pharmacy p = pharmacyRepo.Save(pharmacy) ?? throw new HospitalException("Error adding pharmacy.");
        loggedClients[pharmacy.Email] = client;
        Console.WriteLine("Logged clients: " + string.Join(", ", loggedClients.Keys));
        return p;
    }
    
    public bool EmailExists(string email)
    {
        return adminRepo.FindAll().Any(a => a.Email == email) ||
               sectionRepo.FindAll().Any(s => s.Email == email) ||
               pharmacyRepo.FindAll().Any(p => p.Email == email);
    }

    public void LogoutAdmin(HospitalModel.Admin admin, IHospitalObserver client)
    {
        if (!loggedClients.Remove(admin.Email))
            throw new HospitalException($"User {admin.Email} is not logged in.");
    }

    public void LogoutSection(HospitalModel.Section section, IHospitalObserver client)
    {
        if(!loggedClients.Remove(section.Email))
            throw new HospitalException($"User {section.Email} is not logged in.");
    }

    public void LogoutPharmacy(HospitalModel.Pharmacy pharmacy, IHospitalObserver client)
    {
        if(!loggedClients.Remove(pharmacy.Email))
            throw new HospitalException($"User {pharmacy.Email} is not logged in.");
    }

    public Drug[] GetAllDrugs()
    {
        IEnumerable<Drug> drugs = drugRepo.FindAll();
        Console.WriteLine("Getting all drugs...");
        return drugs.ToArray();
    }

    public Order[] GetAllOrders()
    {
        IEnumerable<Order> orders = orderRepo.FindAll().Where(order => order.Status == Status.PENDING);
        Console.WriteLine("Getting all orders...");
        return orders.ToArray();
    }
    
    public List<KeyValuePair<Order, List<OrderItem>>> GetPendingOrders()
    {
        var orders = orderRepo.FindAll() ?? new List<Order>();
        var orderItems = orderItemRepo.FindAll() ?? new List<OrderItem>();

        return orders
            .Where(order => order != null && order.Status == Status.PENDING)
            .Select(order =>
            {
                var filteredItems = orderItems
                    .Where(item => item?.Order != null && item.Order.Id == order.Id)
                    .ToList();

                return new KeyValuePair<Order, List<OrderItem>>(order, filteredItems);
            })
            .ToList();
    }



    public Drug AddDrug(Drug drug)
    {
        Drug d = drugRepo.Save(drug) ?? throw new HospitalException("Error adding drug");

        var tasks = loggedClients.Values.Select(client => Task.Run(() =>
        {
            try
            {
                client.DrugAdded(drug);
            }
            catch (HospitalException e)
            {
                Console.Error.WriteLine("Error notifying client: " + e.Message);
            }
        }));

        Task.WhenAll(tasks);
        return d;
    }
    
    public Drug DeleteDrug(Drug drug)
    {
        Drug d = drugRepo.Delete(drug.Id) ?? throw new HospitalException("Error deleting drug");

        var tasks = loggedClients.Values.Select(client => Task.Run(() =>
        {
            try
            {
                client.DrugAdded(drug);
            }
            catch (HospitalException e)
            {
                Console.Error.WriteLine("Error notifying client: " + e.Message);
            }
        }));

        Task.WhenAll(tasks);
        return d;
    }
    
    public Drug ModifyDrug(Drug drug)
    {
        Drug d = drugRepo.Update(drug) ?? throw new HospitalException("Error updating drug");

        var tasks = loggedClients.Values.Select(client => Task.Run(() =>
        {
            try
            {
                client.DrugAdded(d);
            }
            catch (HospitalException e)
            {
                Console.Error.WriteLine("Error notifying client: " + e.Message);
            }
        }));

        Task.WhenAll(tasks);
        return d;
    }

    public Drug FindDrugByName(string name, float price, string description)
    {
        IEnumerable<Drug> allDrugs = drugRepo.FindAll();
        foreach (var drug in allDrugs)
        {
            if (drug.Name == name && drug.Price.Equals(price) && drug.Description == description)
            {
                return drug;
            }
        }

        throw new HospitalException("Drug not found with the given name, price and description.");
    }

    public Order AddOrder(Order order)
    {
        Order o = orderRepo.Save(order) ?? throw new HospitalException("Error adding order");
        
        var tasks = loggedClients.Values.Select(client => Task.Run(() =>
        {
            try
            {
                client.OrderModified(o);
            }
            catch (HospitalException e)
            {
                Console.Error.WriteLine("Error notifying client: " + e.Message);
            }
        }));

        Task.WhenAll(tasks);
        return o;
    }

    public ICollection<OrderItem> AddOrderItem(ICollection<OrderItem> orderItems)
    {
        List<OrderItem> savedItems = new List<OrderItem>();

        foreach (var item in orderItems)
        {
            if (item.Order == null || item.Drug == null)
                throw new ArgumentException("OrderItem must have both Order and Drug set.");

            var saved = orderItemRepo.Save(item);
            savedItems.Add(saved);
        }

        return savedItems;
    }

    public List<KeyValuePair<Order, List<OrderItem>>> GetOrdersForSection(Section section)
    {
        var orders = orderRepo.FindAll() ?? new List<Order>();
        var orderItems = orderItemRepo.FindAll() ?? new List<OrderItem>();

        return orders
            .Where(order => order?.section?.Id == section.Id)
            .Select(order =>
            {
                var filteredOrderItems = (orderItems ?? new List<OrderItem>())
                    .Where(orderItem => orderItem?.Order?.Id == order.Id)
                    .ToList();

                return new KeyValuePair<Order, List<OrderItem>>(order, filteredOrderItems);
            })
            .ToList();
    }

    public Order FindOrderById(long Id)
    {
        IEnumerable<Order> allOrders = orderRepo.FindAll();
        foreach (var order in allOrders)
        {
            if (order.Id == Id)
            {
                return order;
            }
        }

        throw new HospitalException("Order not found with the given id.");
    }

    public OrderItem[] GetOrderItems(Order order)
    {
        if (order == null)
            throw new ArgumentNullException(nameof(order));

        IEnumerable<OrderItem> orderItems = orderItemRepo.FindAll();

        return orderItems
            .Where(item => item?.Order != null && item.Order.Id == order.Id)
            .ToArray();
    }
    
    public Order ModifyOrder(Order order)
    {
        Order o = orderRepo.Update(order) ?? throw new HospitalException("Error updating order");

        var tasks = loggedClients.Values.Select(client => Task.Run(() =>
        {
            try
            {
                client.OrderModified(o);
            }
            catch (HospitalException e)
            {
                Console.Error.WriteLine("Error notifying client: " + e.Message);
            }
        }));

        Task.WhenAll(tasks);
        return o;
    }

}