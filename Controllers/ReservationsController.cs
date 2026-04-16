using train.Data;
using train.Models;
using Microsoft.AspNetCore.Mvc;

namespace train.Controllers;


[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll([FromQuery] DateOnly? date, [FromQuery] string? status, [FromQuery] int? roomId)
    {
        var query = MockDB.Reservations.AsQueryable();

        if (date.HasValue) query = query.Where(r => r.Date == date.Value);
        if (!string.IsNullOrEmpty(status)) query = query.Where(r => r.Status.ToLower() == status.ToLower());
        if (roomId.HasValue) query = query.Where(r => r.RoomId == roomId.Value);

        return Ok(query.ToList());
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var reservation = MockDB.Reservations.FirstOrDefault(x => x.Id == id);
        
        if (reservation is null)
        {
            return NotFound($"Rezerwacja o id: {id} nie istnieje");
        }
        
        return Ok(reservation);
    }

    [HttpPost]
    public IActionResult Post([FromBody] Reservation reservation)
    {
        if (reservation.EndTime <= reservation.StartTime)
        {
            ModelState.AddModelError(nameof(reservation.EndTime), "Czas zakończenia musi być późniejszy niż czas rozpoczęcia.");
            return ValidationProblem(ModelState);
        }

        var room = MockDB.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
        if (room is null) return BadRequest($"Sala o id: {reservation.RoomId} nie istnieje");
        if (!room.IsActive) return BadRequest("Wybrana sala jest oznaczona jako nieaktywna");

        bool isConflict = MockDB.Reservations.Any(r =>
            r.RoomId == reservation.RoomId &&
            r.Date == reservation.Date &&
            r.Status != "cancelled" &&
            reservation.StartTime < r.EndTime && reservation.EndTime > r.StartTime);

        if (isConflict) return Conflict("Wybrana sala jest już zarezerwowana w tym czasie.");

        reservation.Id = MockDB.Reservations.Any() ? MockDB.Reservations.Max(e => e.Id) + 1 : 1;
        MockDB.Reservations.Add(reservation);
        
        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] Reservation updatedReservation)
    {
        if (updatedReservation.EndTime <= updatedReservation.StartTime)
        {
            ModelState.AddModelError(nameof(updatedReservation.EndTime), "Czas zakończenia musi być późniejszy niż czas rozpoczęcia.");
            return ValidationProblem(ModelState);
        }

        var reservation = MockDB.Reservations.FirstOrDefault(x => x.Id == id);
        if (reservation is null) return NotFound($"Rezerwacja o id: {id} nie istnieje");

        var room = MockDB.Rooms.FirstOrDefault(r => r.Id == updatedReservation.RoomId);
        if (room is null) return BadRequest($"Sala o id: {updatedReservation.RoomId} nie istnieje");

        bool isConflict = MockDB.Reservations.Any(r =>
            r.Id != id &&
            r.RoomId == updatedReservation.RoomId &&
            r.Date == updatedReservation.Date &&
            r.Status != "cancelled" &&
            updatedReservation.StartTime < r.EndTime && updatedReservation.EndTime > r.StartTime);

        if (isConflict) return Conflict("Wybrana sala jest już zarezerwowana w tym czasie.");

        reservation.RoomId = updatedReservation.RoomId;
        reservation.OrganizerName = updatedReservation.OrganizerName;
        reservation.Topic = updatedReservation.Topic;
        reservation.Date = updatedReservation.Date;
        reservation.StartTime = updatedReservation.StartTime;
        reservation.EndTime = updatedReservation.EndTime;
        reservation.Status = updatedReservation.Status;

        return Ok(reservation);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var reservation = MockDB.Reservations.FirstOrDefault(x => x.Id == id);
        
        if (reservation is null)
        {
            return NotFound($"Rezerwacja o id: {id} nie istnieje");
        }

        MockDB.Reservations.Remove(reservation);
        return NoContent();
    }
    
}