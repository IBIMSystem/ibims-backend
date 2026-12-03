


using Badger;
using Microsoft.EntityFrameworkCore;

public class DepartmentService : IService<DepartmentEntity>
{
    public DepartmentService(MockDb db) : base(db)
    {
        this.db=db;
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
        using var db = new MockDb();
        db.Add(obj);
        await db.SaveChangesAsync();
        return obj;
    }

    public async override Task<bool> UpdateAsync(DepartmentEntity obj)
    {
        throw new NotImplementedException();
    }

    public async override Task<bool> DeleteAsync(int id)
    {
        using var db = new MockDb();
        var depart = await db.Departments.SingleAsync(
            d => d.Id == id
        );
        if (depart == null)
        {
            return false;
        }
        db.Remove(depart);
        return true;
    }

    public async override Task<DepartmentEntity> GetAsync(int id)
    {
        using var db = new MockDb();
        var depart = await db.Departments.SingleAsync(
            d => d.Id == id
        );
        return depart;
    }

    


   
}