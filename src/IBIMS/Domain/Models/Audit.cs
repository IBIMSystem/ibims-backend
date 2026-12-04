namespace IBIMS.Domain;

public class Audit
{
    public int Id { get; set; }
    public ActionEnum Action { get; set; }
    public int Target { get; set; }
    public string TargetValues { get; set; }
    
    public Item Item { get; set; }
    public User User { get; set; }
}