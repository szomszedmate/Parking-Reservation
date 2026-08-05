using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkingReservation.API.Data;
using ParkingReservation.API.Dtos;

namespace ParkingReservation.API.Controllers
{
    [ApiController]
    [Route("api/parking-spots")]
    public class ParkingSpotsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ParkingSpotsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var spots = await _db.ParkingSpots
                .Include(s => s.AuthorizedRequesters)
                .ToListAsync();

            return Ok(spots.Select(ToDto));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var spot = await _db.ParkingSpots
                .Include(s => s.AuthorizedRequesters)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (spot is null)
                return NotFound();

            return Ok(ToDto(spot));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateParkingSpotDto dto)
        {
            var spot = new ParkingSpot(0, dto.Code, dto.Type);
            _db.ParkingSpots.Add(spot);
            await _db.SaveChangesAsync();

            foreach (var name in dto.AuthorizedRequesterNames)
                _db.AuthorizedRequesters.Add(new AuthorizedRequester(spot.Id, name));

            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = spot.Id }, ToDto(spot));
        }

        [HttpGet("{id}/reservations")]
        public async Task<IActionResult> GetReservations(int id, [FromQuery] ReservationStatus? status)
        {
            var query = _db.Reservations.Where(r => r.ParkingSpotId == id);
            if (status.HasValue)
                query = query.Where(r => r.Status == status.Value);

            return Ok(await query.ToListAsync());
        }

        private static ParkingSpotDto ToDto(ParkingSpot spot) => new()
        {
            Id = spot.Id,
            Code = spot.Code,
            Type = spot.Type,
            AuthorizedRequesterNames = spot.AuthorizedRequesters.Select(a => a.RequesterName).ToList()
        };
    }
}