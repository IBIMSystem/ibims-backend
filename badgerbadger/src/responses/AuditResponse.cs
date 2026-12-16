
public class AuditResponse
{
    public required int Id { get; set; }
    public required DateTime Timestamp { get; set; }
    public required RequestAction Action { get; set; }
    public required int TargetId { get; set; }
    public required string TargetValue { get; set; }
    public required int UserId { get; set; }
    public required int ItemId { get; set; }
}