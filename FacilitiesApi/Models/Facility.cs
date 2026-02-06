using System.Text.Json.Serialization;

namespace FacilitiesApi.Models;

public class Facility : BaseModel
{
    public int Amount { get; set; }
    public int LenderId { get; set; }
    
    [JsonIgnore]
    public Lender Lender { get; set; } = null!;
    // = null! is null-forgiving.
    // I know this property is non‑nullable,
    // but I’m intentionally not initializing it here.
    // EF Core will set it later.
}
