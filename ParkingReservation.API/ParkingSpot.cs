using System.Collections.ObjectModel;

namespace ParkingReservation.API
{
    public class ParkingSpot
    {
        public int Id { get; private set; }
        public string Code { get; private set; }
        public SpotType Type { get; private set; }
        public Collection<Reservation> Reservations { get; private set; } = new();
        public Collection<AuthorizedRequester> AuthorizedRequesters { get; private set; } = new();

        public ParkingSpot(int id, string code, SpotType type)
        {
            Id = id;
            Code = code;
            Type = type;
        }

        public void Reserve(DateTimeOffset startTime, DateTimeOffset endTime, string user)
        {
            Reservation reservation;
            if (IsAvailableAt(startTime, endTime))
            {
                reservation = new Reservation(this.Id, startTime, endTime, user, ReservationStatus.ACCEPTED, null);
            }
            else
            {
                reservation = new Reservation(this.Id, startTime, endTime, user, ReservationStatus.REJECTED, "Parking spot occupied");
            }

            Reservations.Add(reservation);
        }

        private bool IsAvailableAt(DateTimeOffset startTime, DateTimeOffset endTime)
        {
            bool available = true;
            foreach (Reservation reservation in Reservations)
            {
                if (reservation.StartTime < endTime && startTime < reservation.EndTime && reservation.Status == ReservationStatus.ACCEPTED)
                {
                    available = false;
                    break;
                } 
            }

            return available;
        }
    }
}
