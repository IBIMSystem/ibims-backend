using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace IBIMS.Domain;

[Table("login_attempts")]
public class LoginAttempt
{
    [Key]
    [Column(Order = 1, TypeName = "serial")]
    public int Id { get; set; }

    [NotNull]
    [Required]
    [Column(Order = 2, TypeName = "datetime")]
    public DateTime AttemptTime { get; set; }
    
    [NotNull]
    [Required]
    [Column(Order = 3, TypeName = "int")]
    public User? User { get; set; }
}

public record LoginAttemptDto(int id, DateTime attempt_time, UserDto user);