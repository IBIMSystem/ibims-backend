using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Badger;

[Table("otps")]
public class OTPEntity : IOrmObject
{
    public required int Id { get; set; }
    public required DateTime Timestamp { get; set; }
    [MaxLength(256)] public required string Token { get; set; }
    [ForeignKey("User.Id")] public required int UserId { get; set; }
}