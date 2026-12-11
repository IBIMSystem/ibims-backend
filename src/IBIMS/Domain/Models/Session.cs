using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace IBIMS.Domain;

[Table("sessions")]
public class Session
{
    [Key]
    [Column(Order = 1, TypeName = "serial")]
    public int Id { get; set; }

    [NotNull]
    [Required]
    [Column(Order = 2, TypeName = "char(64)")]
    public string Token { get; set; }

    [NotNull]
    [Required]
    [Column(Order = 3, TypeName = "datetime")]
    public DateTime LoginTime { get; set; }

    [Column(Order = 4, TypeName = "datetime")]
    public DateTime LogoutTime { get; set; }

    [NotNull]
    [Required]
    [Column(Order = 5, TypeName = "int")]    
    public User User { get; set; }
}

public record SessionDto(int id, string token, DateTime login_time, DateTime logout_time, UserDto user);