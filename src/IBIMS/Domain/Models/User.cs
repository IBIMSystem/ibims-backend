using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace IBIMS.Domain;

[Table("users")]
public class User
{
    [Key]
    [Column(Order = 1, TypeName = "serial")]
    public int Id { get; set; }

    [NotNull]
    [Required]
    [Column(Order = 2, TypeName = "varchar(80)")]
    public string Name { get; set; }

    [NotNull]
    [Required]
    [Column(Order = 3, TypeName = "varchar(100)")]
    public string Email { get; set; }

    [NotNull]
    [Required]
    [Column(Order = 4, TypeName = "varchar(255)")]
    public string PasswordHash { get; set; }

    [NotNull]
    [Required]
    [Column(Order = 5, TypeName = "enum('Administrator', 'User')")]
    public RoleEnum Role { get; set; } = RoleEnum.User;

    [Column(Order = 6, TypeName = "int")]
    public Department? Department { get; set; }

    [Column(Order = 7, TypeName = "int")]
    public Picture? Picture { get; set; }
    public List<Audit> AuditLog { get; set; } = new();
    public List<Session> SessionLog { get; set; } = new();
    public List<LoginAttempt> LoginAttempts { get; set; } = new();
}

public record UserDto(int id, string name, string email, RoleEnum role, DepartmentDto department, PictureDto picture, List<Audit> audit_log);