namespace IBIMS.Domain;

using System.Collections.Generic;

public class Department
{
    public int Id { get; set; }
    public string Name { get; set; }
    
    public List<Category> Categories { get; set; } = new();
    public List<Item> Items { get; set; } = new();
}