using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
namespace Badger;

[Table("pictures")]
public class PictureEntity : IOrmObject
{
    [MaxLength(50), NotNull] public required string StorageLocation { get; set; }
}