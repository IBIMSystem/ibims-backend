public class UserResponse : BaseResponse
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required Role Role { get; set; }
    public int? DepartmentId { get; set; }
}