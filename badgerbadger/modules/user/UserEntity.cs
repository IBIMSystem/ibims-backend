using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
namespace Badger;

[Table("user")]
public class UserEntity : IOrmObject
{
    public int Id { get; set; }
    [MaxLength(80), NotNull] public required string Name { get; set; }
    [MaxLength(100), NotNull] public required string Email { get; set; }
    [MaxLength(255), NotNull] public required string PW_Hash { get; set; }
    public required Role Role { get; set; }
    [ForeignKey("Department.Id")] public int? DepartmentId { get; set; }
}