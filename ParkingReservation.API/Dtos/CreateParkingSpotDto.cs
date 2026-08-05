namespace ParkingReservation.API.Dtos
{
    public class CreateParkingSpotDto
    {
        public string Code { get; set; } = string.Empty;
        public SpotType Type { get; set; }
        public List<string> AuthorizedRequesterNames { get; set; } = new();
    }
}
