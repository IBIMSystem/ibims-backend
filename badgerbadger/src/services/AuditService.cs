
using Microsoft.AspNetCore.Mvc;

namespace Badger;
public class AuditService
{
    private AuditRepo auditRepo;

    public AuditService([FromServices] AuditRepo repo)
    {
        auditRepo = repo;
    }

    public static AuditResponse MapAuditToResponse(AuditEntity audit)
    {
        return new AuditResponse
        {
            Id=audit.Id,
            Action=audit.Action,
            ItemId=audit.ItemId,
            UserId=audit.UserId,
            TargetId=audit.TargetId,
            TargetValue=audit.TargetValue,
            Timestamp=audit.Timestamp
        };
    }
    public async Task<AuditResponse?> GetAuditResponseAsync(int id)
    {
        var repo = await auditRepo.GetAsync(id);
        if (repo != null)
        {
            return MapAuditToResponse(repo);
        }
        return null;
        
    }
    public async Task<AuditResponse?> CreateAuditAsync(
        DateTime Timestamp,
        RequestAction Action,
        int TargetId,
        string TargetValue,
        int UserId,
        int ItemId
    )
    {
        var created = await auditRepo.CreateAsync(new AuditEntity()
        {
            Action=Action,
            Timestamp=Timestamp,
            TargetId=TargetId,
            TargetValue=TargetValue,
            UserId=UserId,
            ItemId=ItemId
        });
        return MapAuditToResponse(created);
    }
}