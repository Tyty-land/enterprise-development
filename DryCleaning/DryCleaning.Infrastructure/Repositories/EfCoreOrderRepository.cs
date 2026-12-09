using DryCleaning.Domain.Models;
using DryCleaning.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DryCleaning.Infrastructure.Repositories;

/// <summary>
/// Реализация репозитория заказов (EFCore)
/// </summary>
/// <param name="context">Контекст базы данных химчистки</param>
public class EfCoreOrderRepository(DryCleaningDbContext context) : IOrderRepository
{
    public IEnumerable<Order> GetAll() => context.Orders
        .Include(o => o.Client)
        .Include(o => o.Item)
        .ThenInclude(i => i.Category)
        .ToList();

    public Order? GetById(int id) => context.Orders
        .Include(o => o.Client)
        .Include(o => o.Item)
        .ThenInclude(i => i.Category)
        .FirstOrDefault(o => o.Id == id);

    public void Add(Order entity)
    {
        context.Orders.Add(entity);
        context.SaveChanges();
    }

    public void Update(Order entity)
    {
        context.Orders.Update(entity);
        context.SaveChanges();
    }

    public void Delete(int id)
    {
        var entity = GetById(id);
        if (entity != null)
        {
            context.Orders.Remove(entity);
            context.SaveChanges();
        }
    }
}
