using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkingReservation.API.Data;
using ParkingReservation.API.Dtos;

namespace ParkingReservation.API.Controllers
{
    [ApiController]
    [Route("api/reservations")]
    public class ReservationsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ReservationsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateReservationDto dto)
        {
            var spot = await _db.ParkingSpots
                .Include(s => s.Reservations)
                .Include(s => s.AuthorizedRequesters)
                .FirstOrDefaultAsync(s => s.Id == dto.ParkingSpotId);

            if (spot is null)
                return NotFound($"Parking spot {dto.ParkingSpotId} not found.");

            spot.Reserve(dto.StartTime, dto.EndTime, dto.Requester);
            await _db.SaveChangesAsync();

            var reservation = spot.Reservations[^1];
            var result = new ReservationDto
            {
                Id = reservation.Id,
                ParkingSpotId = reservation.ParkingSpotId,
                StartTime = reservation.StartTime,
                EndTime = reservation.EndTime,
                Requester = reservation.Requester,
                Status = reservation.Status,
                RejectionReason = reservation.RejectionReason
            };

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var reservation = await _db.Reservations.FindAsync(id);
            if (reservation is null)
                return NotFound();

            return Ok(reservation);
        }

        [HttpPost("{id}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            var reservation = await _db.Reservations.FindAsync(id);
            if (reservation is null)
                return NotFound();

            if (!reservation.Cancel())
                return BadRequest($"Reservation {id} cannot be cancelled (current status: {reservation.Status}).");

            await _db.SaveChangesAsync();
            return Ok(reservation);
        }
    }
}