using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace Badger;

[Table("categorys")]
public class CategoryEntity : IOrmObject
{    [MaxLength(100), NotNull] public required string Name { get; set; }
    [ForeignKey("Department.Id")] public required int DepartmentId { get; set; }
}