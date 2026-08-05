namespace ParkingReservation.API
{
    public class Reservation
    {
        public int Id { get; private set; }
        public int ParkingSpotId { get; private set; }
        public ParkingSpot ParkingSpot { get; private set; } = null!;
        public DateTimeOffset StartTime { get; private set; }
        public DateTimeOffset EndTime { get; private set; }
        public string Requester { get; private set; }
        public ReservationStatus Status { get; private set; }
        public string? RejectionReason { get; private set; }

        public Reservation(int parkingSpotId, DateTimeOffset startTime, DateTimeOffset endTime, string requester, ReservationStatus status, string? rejectionReason)
        {
            ParkingSpotId = parkingSpotId;
            StartTime = startTime;
            EndTime = endTime;
            Requester = requester;
            Status = status;
            RejectionReason = rejectionReason;
        }

        public bool Cancel()
        {
            if (Status != ReservationStatus.ACCEPTED)
                return false;

            Status = ReservationStatus.CANCELLED;
            return true;
        }
    }
}
