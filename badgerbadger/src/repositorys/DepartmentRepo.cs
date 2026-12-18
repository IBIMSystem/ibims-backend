


using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Badger;

public class DepartmentRepo : IRepository<DepartmentEntity>
{
    public DepartmentRepo([FromServices] MockDb db) : base(db)
    {
        
    }

    public async Task<DepartmentEntity> CreateAsync(string Name)
    {
        var depart = new DepartmentEntity()
        {
            Name = Name
        };
        return await CreateAsync(depart);
    }
    public async override Task<DepartmentEntity> CreateAsync(DepartmentEntity obj)
    {
        
        db.Add(obj);
        await db.SaveChangesAsync();
        return obj;
    }


    public async override Task<bool> DeleteAsync(int id)
    {
        
        var depart = await db.Departments.SingleOrDefaultAsync(
            d => d.Id == id
        );
        if (depart == null)
        {
            return false;
        }
        db.Remove(depart);
        return true;
    }

    public async override Task<DepartmentEntity?> GetAsync(int id)
    {
        
        var depart = await db.Departments.SingleOrDefaultAsync(
            d => d.Id == id
        );
        return depart;
    }

    


   
}