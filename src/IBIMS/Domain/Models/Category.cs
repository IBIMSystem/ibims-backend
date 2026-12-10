using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace IBIMS.Domain;

[Table("categories")]
public class Category
{
    [Key]
    [Column(Order = 1, TypeName = "serial")]
    public int Id { get; set; }

    [NotNull]
    [Required]
    [Column(Order = 2, TypeName = "varchar(100)")]
    public string Name { get; set; }

    [NotNull]
    [Required]
    [ForeignKey("Departments.Id")]
    [Column(Order = 3, TypeName = "int")]    
    public Department Department { get; set; }
    public List<Item> Items { get; set; } = new();
}

public record CategoryDto(int id, string name, Department Department, List<Item> items);