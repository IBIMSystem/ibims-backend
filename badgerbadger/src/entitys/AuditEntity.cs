using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;

namespace Badger;

[Table("audits")]
public class AuditEntity : IOrmObject
{
    public int Id { get; set; }
    public required DateTime Timestamp { get; set; }
    [NotNull]
    public required RequestAction Action { get; set; }
    public required int TargetId { get; set; }
    public required string TargetValue { get; set; }
    [ForeignKey("User.Id")] public required int UserId { get; set; }
    [ForeignKey("Item.Id")] public required int ItemId { get; set; }


    public static AuditEntity Create(
        DateTime Timestamp,
        RequestAction Action,
        int TargetId,
        string TargetValue,
        int User_id,
        int Item_id,
        DbContext database
        )
    {
        var audit = new AuditEntity()
        {
            Timestamp=Timestamp,
            Action=Action,
            TargetId=TargetId,
            TargetValue=TargetValue,
            UserId=User_id,
            ItemId=Item_id
        };
        database.Add(audit);
        database.Update(audit);
        return audit;
    }

}