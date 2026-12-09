using System.Linq;
using System.Threading.Tasks;
using IBIMS.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

public abstract class IService<TEntity> where TEntity : IOrmObject
{
    protected AppDbContext dbContext;
    public IService(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async virtual Task<TEntity> CreateAsync(TEntity obj)
    {
        dbContext.Add(obj);
        await dbContext.SaveChangesAsync();
        return obj;
    }

    public async virtual Task<bool> Contains(TEntity obj)
    {
        return await Query().SingleOrDefaultAsync(u => u.Id == obj.Id) != null;
    }

    public async virtual Task<bool> UpdateAsync(TEntity obj)
    {
        dbContext.Update(obj);
        await dbContext.SaveChangesAsync();
        return true;
    }

    public async virtual Task<bool> DeleteAsync(int id)
    {
        var obj = await Query().SingleAsync(u => u.Id == id);
        if (obj == null) return false;
        dbContext.Remove(obj);
        await dbContext.SaveChangesAsync();
        return true;
    }

    public async virtual Task<TEntity?> GetAsync(int id)
    {
        var result = await Query().FirstOrDefaultAsync(
            u => u.Id == id
        );
        return result;
    }

    public IQueryable<TEntity> Query()
    {
        return dbContext.Set<TEntity>().AsQueryable();
    }
}