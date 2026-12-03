using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Badger;

[Table("categorys")]
public class CategoryEntity : IOrmObject
{
    public int Id { get; set; }
    [MaxLength(127)] public required string Name { get; set; }
    [ForeignKey("Department.Id")] public required int DepartmentId { get; set; }
}