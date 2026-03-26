using HospitalModel;
using log4net;
using Microsoft.EntityFrameworkCore;

namespace LabISS.repository.ormDatabase;

public class OrderDBRepository : IOrderRepo
{
    private readonly AppDbContext _context;

    public OrderDBRepository(AppDbContext context)
    {
        _context = context;
    }

    public Order FindOne(long id)
    {
        return _context.Orders.Include(o => o.section)
            .FirstOrDefault(o => o.Id == id);
    }

    public IEnumerable<Order> FindAll()
    {
        return _context.Orders.Include(o => o.section).ToList();
    }

    public Order Save(Order order)
    {
        var localSection = _context.Sections.Local.FirstOrDefault(s => s.Id == order.section.Id);
        if (localSection != null)
        {
            order.section = localSection;
        }
        else
        {
            _context.Attach(order.section);
        }

        _context.Orders.Add(order);
        _context.SaveChanges();
        return order;
    }

    public Order Delete(long id)
    {
        var order = _context.Orders.Find(id);
        if (order != null)
        {
            _context.Orders.Remove(order);
            _context.SaveChanges();
        }
        return order;
    }

    public Order Update(Order order)
    {
        var existingOrder = _context.Orders.FirstOrDefault(o => o.Id == order.Id);

        if (existingOrder == null)
            throw new ArgumentException($"Order with Id {order.Id} not found");

        existingOrder.Status = order.Status;

        _context.SaveChanges();

        return existingOrder;
    }
}