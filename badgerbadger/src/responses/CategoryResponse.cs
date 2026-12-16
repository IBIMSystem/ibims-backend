using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace Badger;

public class CategoryResponse
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required int DepartmentId { get; set; }
}