using log4net;

namespace LabISS.repository.ormDatabase;

public class AdminDBRepository : IAdminRepo
{
    private readonly AppDbContext _context;
    private static readonly ILog logger = LogManager.GetLogger(typeof(AdminDBRepository));

    public AdminDBRepository(AppDbContext context)
    {
        _context = context;
        logger.Info("Creating UserRepository");
    }

    public HospitalModel.Admin FindOne(long id)
    {
        return _context.Admins.Find(id);
    }

    public IEnumerable<HospitalModel.Admin> FindAll()
    {
        return _context.Admins.ToList();
    }

    public HospitalModel.Admin Save(HospitalModel.Admin admin)
    {
        _context.Admins.Add(admin);
        _context.SaveChanges();
        return admin;
    }

    public HospitalModel.Admin Delete(long id)
    {
        var admin = _context.Admins.Find(id);
        if (admin != null)
        {
            _context.Admins.Remove(admin);
            _context.SaveChanges();
        }
        return admin;
    }

    public HospitalModel.Admin Update(HospitalModel.Admin admin)
    {
        _context.Admins.Update(admin);
        _context.SaveChanges();
        return admin;
    }
}