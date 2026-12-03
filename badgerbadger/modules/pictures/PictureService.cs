

using Badger;

public class PictureService : IService<PictureEntity>
{
    public PictureService(MockDb db) : base(db)
    {
        this.db=db;
    }

    
}