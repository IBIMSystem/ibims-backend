using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
namespace Badger;

[Table("loginattempts")]
public class LoginAttemptEntity : IOrmObject
{
    public required int Id { get; set; }
    [NotNull] public required DateTime Timestamp { get; set; }
    [ForeignKey("User.Id"), MaxLength(255), NotNull] public required int UserId { get; set; }
}