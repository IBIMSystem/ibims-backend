namespace IBIMS.Domain;

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

[Table("departments")]
public class Department
{
    [Key]
    [Column(Order = 1, TypeName = "serial")]
    public int Id { get; set; }

    [NotNull]
    [Required]
    [Column(Order = 2, TypeName = "varchar(100)")]
    public string Name { get; set; }
    
    public List<Category> Categories { get; set; } = new();
    public List<Item> Items { get; set; } = new();
}

public record DepartmentDto(int id, string name, List<Category>? categories, List<Item>? items);
