namespace FacilitiesApi.Models;

public class Lender : BaseModel
{
    public string Name { get; set; } = string.Empty;
    // EF Core will create a NOT NULL column in the database
    // You’re giving it a default value so the compiler doesn’t complain

    public List<Facility> Facilities { get; set; } = [];
}
