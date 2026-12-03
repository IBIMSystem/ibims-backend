namespace Badger;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


[Table("sessions")]
public class SessionEntity : IOrmObject
{
    public int Id { get; set; }
    [MaxLength(256)] public required string SessionToken { get; set; }
    public required DateTime LoginTimestamp { get; set; }
    public required DateTime LogoutTimestamp { get; set; }
    [ForeignKey("User.Id")] public required int UserId { get; set; }
}