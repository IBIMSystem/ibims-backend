using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace IBIMS.Domain;

[Table("items")]
public class Item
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
    [Column(Order = 3, TypeName = "varchar(100)")]
    public string ProductNumber { get; set; }

    [Column(Order = 4, TypeName = "varchar(30)")]
    public string RoomNumber { get; set; }

    [Column(Order = 5, TypeName = "varchar(30)")]
    public string PlaceNumber { get; set; }

    [NotNull]
    [Required]
    [Column(Order = 6, TypeName = "date")]
    public DateTime ObtainingDate { get; set; }

    [NotNull]
    [Required]
    [Column(Order = 7, TypeName = "enum('Broken', 'InStock', 'NotToBeFound', 'NotAvailable')")]
    public StateEnum State { get; set; } = StateEnum.InStock;

    [NotNull]
    [Required]
    [Column(Order = 8, TypeName = "boolean")]
    public bool IsDeleted { get; set; } = false;
    
    [NotNull]
    [Required]
    [Column(Order = 9, TypeName = "int")]
    public Department? Department { get; set; }

    [NotNull]
    [Required]
    [Column(Order = 10, TypeName = "int")]
    public Category? Category { get; set; }

    [NotNull]
    [Required]
    [Column(Order = 11, TypeName = "int")]
    public Picture? Picture { get; set; }
}

public record ItemDto(int id, string name, string product_number, string? room_number, string? place_number, DateTime obtaining_date, StateEnum state, DepartmentDto? department, CategoryDto? category, PictureDto? picture);