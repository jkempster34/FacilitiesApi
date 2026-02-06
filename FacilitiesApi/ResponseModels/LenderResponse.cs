namespace FacilitiesApi.ResponseModels;

public class LenderResponse
{
    public int Id { get; set; }
    public string Name { get; set; }
    public List<FacilityResponse> Facilities { get; set; } = new();
}
