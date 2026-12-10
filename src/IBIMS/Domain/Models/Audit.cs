using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace IBIMS.Domain;

[Table("audits")]
public class Audit
{
    [Key]
    [Column(Order = 1, TypeName = "serial")]
    public int Id { get; set; }

    [NotNull]
    [Required]
    [Column(Order = 2, TypeName = "enum('Created', 'Updated', 'Deleted')")]
    public ActionEnum Action { get; set; }

    [NotNull]
    [Required]
    [ForeignKey("Items.Id")]
    [Column(Order = 3, TypeName = "int")]
    public int Target { get; set; }

    [NotNull]
    [Required]
    [Column(Order = 4, TypeName = "text")]
    public string TargetValues { get; set; }
    
    [NotNull]
    [Required]
    [ForeignKey("Users.Id")]
    [Column(Order = 4, TypeName = "int")]
    public User User { get; set; }
}

public record AuditDto(int id, ActionEnum action, int target, string targetValues, User user, DateTime issuedAt);