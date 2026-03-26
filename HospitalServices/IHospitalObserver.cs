using HospitalModel;

namespace HospitalServices;

public interface IHospitalObserver
{
    void DrugAdded(Drug drug);
    void OrderModified(Order order);
}