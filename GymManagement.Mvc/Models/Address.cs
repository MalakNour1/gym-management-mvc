namespace GymManagement.Mvc.Models;

public class Address // complex/composite attribute
{
    public string BuildingNumber { get; set; } = null!;
    public string Street { get; set; } = null!;
    public string City { get; set; } = null!;
}