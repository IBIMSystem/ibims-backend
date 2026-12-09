using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
namespace Badger;

[Table("departments")]
public class DepartmentEntity : IOrmObject
{
    public int Id { get; set; }
    [IndexerName(IsUnique=true), MaxLength(50), NotNull, Required] public required string Name { get; set; }
}