namespace LabISS.repository.ormDatabase;

public class SectionDBRepository : ISectionRepo
{
    private readonly AppDbContext _context;

    public SectionDBRepository(AppDbContext context)
    {
        _context = context;
    }

    public HospitalModel.Section FindOne(long id)
    {
        return _context.Sections.Find(id);
    }

    public IEnumerable<HospitalModel.Section> FindAll()
    {
        return _context.Sections.ToList();
    }

    public HospitalModel.Section Save(HospitalModel.Section section)
    {
        _context.Sections.Add(section);
        _context.SaveChanges();
        return section;
    }

    public HospitalModel.Section Delete(long id)
    {
        var section = _context.Sections.Find(id);
        if (section != null)
        {
            _context.Sections.Remove(section);
            _context.SaveChanges();
        }
        return section;
    }

    public HospitalModel.Section Update(HospitalModel.Section section)
    {
        _context.Sections.Update(section);
        _context.SaveChanges();
        return section;
    }
}