using HospitalModel;

namespace HospitalServices;

public interface IHospitalServices
{
    HospitalModel.Admin LoginAdmin(HospitalModel.Admin admin, IHospitalObserver client);
    HospitalModel.Admin SearchAdminByName(string name, string password);
    HospitalModel.Section LoginSection(HospitalModel.Section section, IHospitalObserver client);
    HospitalModel.Section SearchSectionByName(string name, string password);
    HospitalModel.Pharmacy LoginPharmacy(HospitalModel.Pharmacy pharmacy, IHospitalObserver client);
    HospitalModel.Pharmacy SearchPharmacyByName(string name, string password);
    HospitalModel.Admin AddAdmin(HospitalModel.Admin admin, IHospitalObserver client);
    HospitalModel.Section AddSection(HospitalModel.Section section, IHospitalObserver client);
    HospitalModel.Pharmacy AddPharmacy(HospitalModel.Pharmacy pharmacy, IHospitalObserver client);
    bool EmailExists(string email);
    void LogoutAdmin(HospitalModel.Admin admin, IHospitalObserver client);
    void LogoutSection(HospitalModel.Section section, IHospitalObserver client);
    void LogoutPharmacy(HospitalModel.Pharmacy pharmacy, IHospitalObserver client);
    Drug[] GetAllDrugs();
    Order[] GetAllOrders();
    List<KeyValuePair<Order, List<OrderItem>>> GetPendingOrders();
    Drug AddDrug(Drug drug);
    Drug DeleteDrug(Drug drug);
    Drug ModifyDrug(Drug drug);
    Drug FindDrugByName(string name, float price, string description);
    Order AddOrder(Order order);
    ICollection<OrderItem> AddOrderItem(ICollection<OrderItem> orderItems);
    List<KeyValuePair<Order, List<OrderItem>>> GetOrdersForSection(Section section);
    Order FindOrderById(long orderId);
    OrderItem[] GetOrderItems(Order order);
    Order ModifyOrder(Order order);
}