using HospitalModel;
using HospitalPersistance;

namespace LabISS.repository;

public interface IOrderItemRepo : IRepository<long, OrderItem>
{
    
}