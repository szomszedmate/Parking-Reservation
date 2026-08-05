namespace ParkingReservation.API.Dtos
{
    public class ParkingSpotDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public SpotType Type { get; set; }
        public List<string> AuthorizedRequesterNames { get; set; } = new();
    }
}
