using ParkingReservation.API;
using Xunit;

namespace ParkingReservation.API.Tests
{
    public class ReservationTests
    {
        [Fact]
        public void Reserve_AcceptsWhenSpotIsFree()
        {
            var spot = new ParkingSpot(1, "A-00", SpotType.NORMAL);
            spot.Reserve(
                DateTimeOffset.Parse("2026-08-05T10:00:00Z"),
                DateTimeOffset.Parse("2026-08-05T12:00:00Z"),
                "John Smith"
                );

            Assert.Single(spot.Reservations);
            Assert.Equal(ReservationStatus.ACCEPTED, spot.Reservations[0].Status);
        }
    }
}