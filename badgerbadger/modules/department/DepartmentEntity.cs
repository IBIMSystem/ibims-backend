using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
namespace Badger;

[Table("departments")]
[Index(nameof(Name), IsUnique = true)]
public class DepartmentEntity : IOrmObject
{
    [Key]
    public int Id { get; set; }
    [MaxLength(50), NotNull, Required] public required string Name { get; set; }
}