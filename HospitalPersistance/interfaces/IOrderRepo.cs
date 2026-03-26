using HospitalModel;
using HospitalPersistance;

namespace LabISS.repository;

public interface IOrderRepo : IRepository<long, Order>
{
    
}