namespace ParkingReservation.API
{
    public class AuthorizedRequester
    {
        public int Id { get; private set; }
        public int ParkingSpotId { get; private set; }
        public ParkingSpot ParkingSpot { get; private set; } = null!;
        public string RequesterName { get; private set; }

        public AuthorizedRequester(int parkingSpotId, string requesterName)
        {
            ParkingSpotId = parkingSpotId;
            RequesterName = requesterName;
        }
    }
}
