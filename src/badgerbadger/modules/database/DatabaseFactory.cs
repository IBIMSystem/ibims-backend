
using Badger;

public static class DataBaseFactory
{
    
    public static MockDb GetMockDb()
    {
        return new MockDb();
    }
}