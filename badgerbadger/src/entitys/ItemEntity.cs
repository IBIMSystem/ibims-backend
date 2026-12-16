
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
namespace Badger;

[Table("items")]
public class ItemEntity : IOrmObject
{
    public required int Id { get; set; }
    [MaxLength(150), NotNull] public required string Name { get; set; }
    [MaxLength(100)] public required string ProductNumber { get; set; }
    [MaxLength(30)] public string? RoomNumber { get; set; }
    [MaxLength(100)] public string? PlaceNumber { get; set; }
    public DateTime? DateOfPurchase { get; set; }
    [NotNull]
    public required Condition Condition { get; set; }
    [NotNull]
    public required bool IsDeleted { get; set; } = false;
    //public Bilder Bilder { get; set; }
    [ForeignKey("Pictures.Id")] public int? PictureId { get; set; }
    [ForeignKey("Department.Id")] public required int DepartmentId { get; set; }
    [ForeignKey("Category.Id")] public required int CategoryId { get; set; }
}