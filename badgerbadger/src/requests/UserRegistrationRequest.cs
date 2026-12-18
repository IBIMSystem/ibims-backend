namespace Badger;

public class UserRegistrationRequest
{
    public string Email { get; set; }
    public string Name { get; set; }
    public string Password { get; set; }
    public Role Role { get; set; }
    public int? DepartmentId { get; set; } = null;
}