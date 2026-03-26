using HospitalModel;
using log4net;

namespace LabISS.repository.ormDatabase;

public class OrderItemDBRepository : IOrderItemRepo
{
    private readonly AppDbContext _context;

    public OrderItemDBRepository(AppDbContext context)
    {
        _context = context;
    }

    public OrderItem FindOne(long id)
    {
        return _context.OrderItems.Find(id);
    }

    public IEnumerable<OrderItem> FindAll()
    {
        return _context.OrderItems.ToList();
    }

    public OrderItem Save(OrderItem orderItem)
    {
        var localDrug = _context.Drugs.Local.FirstOrDefault(s => s.Id == orderItem.Drug.Id);
        if (localDrug != null)
        {
            orderItem.Drug = localDrug;
        }
        else
        {
            _context.Attach(orderItem.Drug);
        }
        
        var localOrder = _context.Orders.Local.FirstOrDefault(s => s.Id == orderItem.Order.Id);
        if (localOrder != null)
        {
            orderItem.Order = localOrder;
        }
        else
        {
            _context.Attach(orderItem.Order);
        }

        _context.OrderItems.Add(orderItem);
        _context.SaveChanges();
        return orderItem;
    }

    public OrderItem Delete(long id)
    {
        var orderItem = _context.OrderItems.Find(id);
        if (orderItem != null)
        {
            _context.OrderItems.Remove(orderItem);
            _context.SaveChanges();
        }
        return orderItem;
    }

    public OrderItem Update(OrderItem orderItem)
    {
        _context.OrderItems.Update(orderItem);
        _context.SaveChanges();
        return orderItem;
    }
}