
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Badger;

[Table("items")]
public class ItemEntity : IOrmObject
{
    public required int Id { get; set; }
    [MaxLength(127)] public required string Name { get; set; }
    [MaxLength(64)] public required string ProductNumber { get; set; }
    [MaxLength(32)] public string? RoomNumber { get; set; }
    [MaxLength(32)] public string? PlaceNumber { get; set; }
    public DateTime? DateOfPurchase { get; set; }
    public required Condition Condition { get; set; }
    public required bool IsDeleted { get; set; }
    //public Bilder Bilder { get; set; }
    [ForeignKey("Pictures.Id")] public int? PictureId { get; set; }
    [ForeignKey("Department.Id")] public required int DepartmentId { get; set; }
    [ForeignKey("Category.Id")] public required int CategoryId { get; set; }
}