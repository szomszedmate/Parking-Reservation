using Microsoft.EntityFrameworkCore;

namespace ParkingReservation.API.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(AppDbContext db)
        {
            if (await db.ParkingSpots.AnyAsync())
                return;

            var normalSpots = new[]
            {
                new ParkingSpot(0, "A-01", SpotType.NORMAL),
                new ParkingSpot(0, "A-02", SpotType.NORMAL),
                new ParkingSpot(0, "A-03", SpotType.NORMAL),
            };

            var restrictedSpots = new[]
            {
                new ParkingSpot(0, "B-01", SpotType.RESTRICTED),
                new ParkingSpot(0, "B-02", SpotType.RESTRICTED),
            };

            db.ParkingSpots.AddRange(normalSpots);
            db.ParkingSpots.AddRange(restrictedSpots);
            await db.SaveChangesAsync();

            db.AuthorizedRequesters.AddRange(
                new AuthorizedRequester(restrictedSpots[0].Id, "Kovács Béla"),
                new AuthorizedRequester(restrictedSpots[0].Id, "Nagy Anna"),
                new AuthorizedRequester(restrictedSpots[1].Id, "Szabó Gábor")
            );
            await db.SaveChangesAsync();
        }
    }
}