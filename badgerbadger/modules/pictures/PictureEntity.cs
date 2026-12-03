using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Badger;

[Table("pictures")]
public class PictureEntity : IOrmObject
{
    public required int Id { get; set; }
    [MaxLength(256)] public required string StorageLocation { get; set; }
}