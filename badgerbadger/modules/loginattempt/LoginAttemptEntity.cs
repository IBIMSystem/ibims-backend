using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Badger;

[Table("loginattempts")]
public class LoginAttemptEntity : IOrmObject
{
    public required int Id { get; set; }
    public required DateTime Timestamp { get; set; }
    [ForeignKey("User.Id")] public required int UserId { get; set; }
}