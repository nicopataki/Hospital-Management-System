using HospitalModel;
using HospitalPersistance;
using LabISS.repository;

namespace LabISS.repository;

public interface IDrugRepo : IRepository<long, Drug>
{
    
}