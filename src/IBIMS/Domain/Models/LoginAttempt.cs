using System;

namespace IBIMS.Domain;

public class LoginAttempt
{
    public int Id { get; set; }
    public DateTime AttemptTime { get; set; }
    public User? User { get; set; }
}