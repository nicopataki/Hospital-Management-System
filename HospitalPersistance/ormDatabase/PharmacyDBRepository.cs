namespace LabISS.repository.ormDatabase;

public class PharmacyDBRepository : IPharmacyRepo
{
    private readonly AppDbContext _context;

    public PharmacyDBRepository(AppDbContext context)
    {
        _context = context;
    }

    public HospitalModel.Pharmacy FindOne(long id)
    {
        return _context.Pharmacies.Find(id);
    }

    public IEnumerable<HospitalModel.Pharmacy> FindAll()
    {
        return _context.Pharmacies.ToList();
    }

    public HospitalModel.Pharmacy Save(HospitalModel.Pharmacy pharmacy)
    {
        _context.Pharmacies.Add(pharmacy);
        _context.SaveChanges();
        return pharmacy;
    }

    public HospitalModel.Pharmacy Delete(long id)
    {
        var pharmacy = _context.Pharmacies.Find(id);
        if (pharmacy != null)
        {
            _context.Pharmacies.Remove(pharmacy);
            _context.SaveChanges();
        }
        return pharmacy;
    }

    public HospitalModel.Pharmacy Update(HospitalModel.Pharmacy pharmacy)
    {
        _context.Pharmacies.Update(pharmacy);
        _context.SaveChanges();
        return pharmacy;
    }
}