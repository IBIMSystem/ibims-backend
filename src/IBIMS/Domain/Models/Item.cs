using System;

namespace IBIMS.Domain;

public class Item
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string ProductNumber { get; set; }
    public string RoomNumber { get; set; }
    public string PlaceNumber { get; set; }
    public DateTime ObtainingDate { get; set; }
    public StateEnum State { get; set; } = StateEnum.InStock;
    public bool IsDeleted { get; set; } = false;
    
    public Department? Department { get; set; }
    public Category? Category { get; set; }
    public Picture? Picture { get; set; }
}