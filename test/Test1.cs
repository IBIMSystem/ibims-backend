namespace test; 
using Badger;


[TestClass]
public class TestDatabase
{

    [TestMethod]
    public void TestDepartmentCreation()
    {
        using var db = new MockDb();
        DepartmentEntity department = new DepartmentEntity(){Id=0,Name="Testname"};
        db.Add(department);
        Console.WriteLine("Ausgeführt");
        Assert.AreEqual(0,department.Id); 
        Assert.AreEqual("Testname",department.Name); 
    }

    [TestMethod]
    public void TestUserCreation()
    {
        using var db = new MockDb();
        DepartmentEntity department = new DepartmentEntity(){Id=0,Name="Testname"};
        db.Add(department);
        UserEntity user = new UserEntity(){Id=0,Name="Testname",Email="test@mail.com",PW_Hash="testhash",Role=Role.User,DepartmentId=0};
        db.Add(user);
        Console.WriteLine("Ausgeführt");
        Assert.AreEqual(0,user.Id); 
        Assert.AreEqual("Testname",user.Name); 
    }
}
