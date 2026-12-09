namespace Badger;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

[Table("sessions")]
public class SessionEntity : IOrmObject
{
    public int Id { get; set; }
    [MaxLength(64), NotNull] public required string SessionToken { get; set; }
    [NotNull] public required DateTime LoginTimestamp { get; set; }
    public required DateTime LogoutTimestamp { get; set; }
    [NotNull]
    [ForeignKey("User.Id"), NotNull] public required int UserId { get; set; }
}