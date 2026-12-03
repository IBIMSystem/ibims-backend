using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Badger;

[Table("User")]
public class UserEntity : IOrmObject
{
    public int Id { get; set; }
    [MaxLength(127)] public required string Name { get; set; }
    [MaxLength(256)] public required string Email { get; set; }
    [MaxLength(256)] public required string PW_Hash { get; set; }
    public required Role Role { get; set; }
    [ForeignKey("Department.Id")] public required int DepartmentId { get; set; }
}