using System.ComponentModel.DataAnnotations;
namespace Badger;
public class PictureEntity : IOrmObject
{
    public required int Id { get; set; }
    [MaxLength(256)] public required string StorageLocation { get; set; }
}