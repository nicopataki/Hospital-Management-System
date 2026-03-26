using HospitalModel;
using log4net;
using Microsoft.EntityFrameworkCore;

namespace LabISS.repository.ormDatabase;

public class DrugDBRepository : IDrugRepo
{
    private readonly AppDbContext _context;

    public DrugDBRepository(AppDbContext context)
    {
        _context = context;
    }

    public Drug FindOne(long id)
    {
        return _context.Drugs.Find(id);
    }

    public IEnumerable<Drug> FindAll()
    {
        return _context.Drugs.ToList();
    }

    public Drug Save(Drug drug)
    {
        _context.Drugs.Add(drug);
        _context.SaveChanges();
        return drug;
    }

    public Drug Delete(long id)
    {
        var drug = _context.Drugs.Find(id);
        if (drug != null)
        {
            _context.Drugs.Remove(drug);
            _context.SaveChanges();
        }
        return drug;
    }

    public Drug Update(Drug drug)
    {
        /*_context.Update(drug);
        _context.SaveChanges();
        return drug;*/
        var existingDrug = _context.Drugs.FirstOrDefault(d => d.Id == drug.Id);
        if (existingDrug == null) return null;

        existingDrug.Name = drug.Name;
        existingDrug.Price = drug.Price;
        existingDrug.Description = drug.Description;

        _context.SaveChanges();
        return existingDrug;
    }
}