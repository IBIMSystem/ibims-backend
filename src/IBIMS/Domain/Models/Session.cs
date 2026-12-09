using System;

namespace IBIMS.Domain;

public class Session
{
    public int Id { get; set; }
    public string Token { get; set; }
    public DateTime LoginTime { get; set; }
    public DateTime LogoutTime { get; set; }
    
    public User User { get; set; }
}