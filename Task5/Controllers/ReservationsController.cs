using Microsoft.AspNetCore.Mvc;
using Task5.Data;
using Task5.Models;

namespace Task5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Reservation>> GetAll(
        [FromQuery] DateOnly? date,
        [FromQuery] string? status,
        [FromQuery] int? roomId)
    {
        IEnumerable<Reservation> reservations = InMemoryDataStore.Reservations;

        if (date.HasValue)
        {
            reservations = reservations.Where(r => r.Date == date.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            reservations = reservations.Where(r => string.Equals(r.Status, status, StringComparison.OrdinalIgnoreCase));
        }

        if (roomId.HasValue)
        {
            reservations = reservations.Where(r => r.RoomId == roomId.Value);
        }

        return Ok(reservations);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Reservation> GetById(int id)
    {
        var reservation = InMemoryDataStore.Reservations.FirstOrDefault(r => r.Id == id);
        return reservation is null ? NotFound() : Ok(reservation);
    }

    [HttpPost]
    public ActionResult<Reservation> Create([FromBody] Reservation reservation)
    {
        var roomValidationResult = ValidateRoomAvailability(reservation.RoomId);
        if (roomValidationResult is not null)
        {
            return roomValidationResult;
        }

        if (HasOverlap(reservation))
        {
            return Conflict(new { message = "Reservation overlaps with an existing reservation for this room." });
        }

        var nextId = InMemoryDataStore.Reservations.Count == 0 ? 1 : InMemoryDataStore.Reservations.Max(r => r.Id) + 1;
        reservation.Id = nextId;

        InMemoryDataStore.Reservations.Add(reservation);

        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id:int}")]
    public ActionResult<Reservation> Update(int id, [FromBody] Reservation updatedReservation)
    {
        var existingReservation = InMemoryDataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (existingReservation is null)
        {
            return NotFound();
        }

        var roomValidationResult = ValidateRoomAvailability(updatedReservation.RoomId);
        if (roomValidationResult is not null)
        {
            return roomValidationResult;
        }

        updatedReservation.Id = id;
        if (HasOverlap(updatedReservation, id))
        {
            return Conflict(new { message = "Reservation overlaps with an existing reservation for this room." });
        }

        existingReservation.RoomId = updatedReservation.RoomId;
        existingReservation.OrganizerName = updatedReservation.OrganizerName;
        existingReservation.Topic = updatedReservation.Topic;
        existingReservation.Date = updatedReservation.Date;
        existingReservation.StartTime = updatedReservation.StartTime;
        existingReservation.EndTime = updatedReservation.EndTime;
        existingReservation.Status = updatedReservation.Status;

        return Ok(existingReservation);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var reservation = InMemoryDataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation is null)
        {
            return NotFound();
        }

        InMemoryDataStore.Reservations.Remove(reservation);
        return NoContent();
    }

    private ActionResult? ValidateRoomAvailability(int roomId)
    {
        var room = InMemoryDataStore.Rooms.FirstOrDefault(r => r.Id == roomId);
        if (room is null)
        {
            return NotFound(new { message = "Room does not exist." });
        }

        if (!room.IsActive)
        {
            return Conflict(new { message = "Reservation cannot be created for an inactive room." });
        }

        return null;
    }

    private static bool HasOverlap(Reservation reservation, int? reservationIdToIgnore = null)
    {
        return InMemoryDataStore.Reservations.Any(existing =>
            existing.Id != reservationIdToIgnore &&
            existing.RoomId == reservation.RoomId &&
            existing.Date == reservation.Date &&
            reservation.StartTime < existing.EndTime &&
            existing.StartTime < reservation.EndTime);
    }
}
