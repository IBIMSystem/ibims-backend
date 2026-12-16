using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
namespace Badger;

[Table("otps")]
public class OTPEntity : IOrmObject
{
    public required int Id { get; set; }
    [NotNull] public required DateTime Timestamp { get; set; }
    [MaxLength(64), NotNull] public required string Token { get; set; }
    [ForeignKey("User.Id")] public required int UserId { get; set; }
}