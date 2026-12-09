
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Badger;

public abstract class IService<TEntity> where TEntity : IOrmObject
{

    protected MockDb db;
    public IService(MockDb db)
    {
        this.db = db;
        
    }

    public async virtual Task<TEntity> CreateAsync(TEntity obj)
    {
        //var db = new MockDb();
        
        db.Add(obj);
        await db.SaveChangesAsync();
        return obj;
    }
    public async virtual Task<bool> Contains(TEntity obj)
    {
        return await Query().SingleOrDefaultAsync(u => u.Id == obj.Id) != null;
    }
    
    public async virtual Task<bool> Contains(int id)
    {
        return await Query().SingleOrDefaultAsync(u => u.Id == id) != null;
    }

    public async virtual Task<bool> UpdateAsync(TEntity obj)
    {
        db.Update(obj);
        await db.SaveChangesAsync();
        return true;
    }

    public async virtual Task<bool> DeleteAsync(int id)
    {
        //var db = new MockDb();
        var obj = await Query().SingleAsync(
            u => u.Id == id
        );
        if (obj == null)
        {
            return false;
        }
        db.Remove(obj);
        await db.SaveChangesAsync();
        return true;
    }
    public IQueryable<TEntity> Query()
    {
        return db.Set<TEntity>().AsQueryable(); ;
    }
    public async virtual Task<bool> DeleteAsync(TEntity obj)
    {
        try
        {
            db.Remove(obj);
            await db.SaveChangesAsync();
            return true;

        }
        catch (Exception ex)
        {
            Console.WriteLine(new System.Diagnostics.StackTrace().ToString());
            Console.WriteLine($"Error deleting object {ex}");
            return false;
        }
    }

    public async virtual Task<TEntity?> GetAsync(int id)
    {
        var result = await Query().FirstOrDefaultAsync(
            u => u.Id == id
        );
        if (result != null)
        {
            return (TEntity)result;
        }
        return null;
    }

}