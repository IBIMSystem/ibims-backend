using System.Collections.Generic;

namespace IBIMS.Domain;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public RoleEnum Role { get; set; } = RoleEnum.User;

    public Department? Department { get; set; }
    public Picture? Picture { get; set; }
    public List<Audit> AuditLog { get; set; } = new();
    public List<Session> SessionLog { get; set; } = new();
    public List<LoginAttempt> LoginAttempts { get; set; } = new();
}