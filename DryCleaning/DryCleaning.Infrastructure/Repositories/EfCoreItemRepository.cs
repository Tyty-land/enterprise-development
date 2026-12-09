using DryCleaning.Domain.Models;
using DryCleaning.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DryCleaning.Infrastructure.Repositories;

/// <summary>
/// Реализация репозитория изделий (EFCore)
/// </summary>
/// <param name="context">Контекст базы данных химчистки</param>
public class EfCoreItemRepository(DryCleaningDbContext context) : IItemRepository
{
    public IEnumerable<Item> GetAll() => context.Items.Include(i => i.Category).ToList();

    public Item? GetById(int id) => context.Items.Include(i => i.Category).FirstOrDefault(i => i.Id == id);

    public void Add(Item entity)
    {
        context.Items.Add(entity);
        context.SaveChanges();
    }

    public void Update(Item entity)
    {
        context.Items.Update(entity);
        context.SaveChanges();
    }

    public void Delete(int id)
    {
        var entity = GetById(id);
        if (entity != null)
        {
            context.Items.Remove(entity);
            context.SaveChanges();
        }
    }
}
