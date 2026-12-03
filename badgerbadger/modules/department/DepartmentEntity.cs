using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Badger;
[Table("Department")]
public class DepartmentEntity : IOrmObject
{
    public int Id { get; set; }
    [MaxLength(127)] public required string Name { get; set; }
}