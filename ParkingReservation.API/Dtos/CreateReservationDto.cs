namespace ParkingReservation.API.Dtos
{
    public class CreateReservationDto
    {
        public int ParkingSpotId { get; set; }
        public DateTimeOffset StartTime { get; set; }
        public DateTimeOffset EndTime { get; set; }
        public string Requester { get; set; } = string.Empty;
    }
}
