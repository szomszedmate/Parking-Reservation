namespace ParkingReservation.API.Dtos
{
    public class ReservationDto
    {
        public int Id { get; set; }
        public int ParkingSpotId { get; set; }
        public DateTimeOffset StartTime { get; set; }
        public DateTimeOffset EndTime { get; set; }
        public string Requester { get; set; } = string.Empty;
        public ReservationStatus Status { get; set; }
        public string? RejectionReason { get; set; }
    }
}
