namespace test;
using Badger;


public static class UserTestData
{
    public static string Name = "Gustav";
    public static string Email = "test@gmail.com";
    public static string Password = "VerySecurePassword123!!";
    public static HttpClient Client => new HttpClient()
    {
        BaseAddress=new Uri("http://127.0.0.1:5000")
    };
    public static UserRegistrationRequest registrationRequest => new UserRegistrationRequest() { Email = Email, Password = Password ,Role = Role.User,Name=Name};
    public static UserEntity userEntity => new UserEntity()
    {
        Name = Name,
        Email = Email,
        PW_Hash = new VerySecure().HashPassword(Email, Password),
        Role = Role.User,
        Id = 0
    };
    public static UserUpdateRequest UserUpdateRequest => new UserUpdateRequest(){Email=Email,Name=Name,Role=Role.Admin};
    public static UserLoginRequest UserLoginRequest => new UserLoginRequest(){Email=Email,Password=Password};
}