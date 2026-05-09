using Microsoft.AspNetCore.Mvc;
using s32110_APBD_WebAPI.Data;
using s32110_APBD_WebAPI.Models;

namespace s32110_APBD_WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]

public class ReservationsController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Reservation>> GetReservations(
        [FromQuery] DateOnly? date,
        [FromQuery] string? status,
        [FromQuery] int? roomId)
    {
        var reservations = Memory.Reservations.AsEnumerable();
        
        if (date.HasValue)
            reservations = reservations.Where(r => r.Date == date.Value);

        if (!string.IsNullOrWhiteSpace(status))
            reservations = reservations.Where(r => r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));

        if (roomId.HasValue)
            reservations = reservations.Where(r => r.RoomId == roomId.Value);
        
        return Ok(reservations);
    }
    
    [HttpGet("{id}")]
    public ActionResult<Reservation> GetById([FromRoute] int id)
    {
        var reservation = Memory.Reservations.FirstOrDefault(r => r.Id == id);

        if (reservation is null)
            return NotFound("Reservation not found");

        return Ok(reservation);
    }

    [HttpPost]
    public ActionResult<Reservation> CreateNewReservation([FromBody] Reservation reservation)
    {
        var room = Memory.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
        
        if(room is null)
            return BadRequest("No room with such Id");
        
        if (!room.IsActive)
            return BadRequest("Inactive room");
        
        bool conflict = Memory.Reservations.Any(r =>
            r.RoomId == reservation.RoomId &&
            r.Date == reservation.Date &&
            r.Status != "cancelled" &&
            r.StartTime < reservation.EndTime &&
            reservation.StartTime > r.EndTime 
            );
        
        if (conflict) 
            return Conflict("Reservation conflict");
        
        reservation.Id = Memory.Reservations.Max(r => r.Id) + 1;
        Memory.Reservations.Add(reservation);
        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id}")]
    public ActionResult<Reservation> UpdateReservation(
        [FromRoute] int id,
        [FromBody] Reservation updateReservation)
    {
        var reservation = Memory.Reservations.FirstOrDefault(r => r.Id == id);
        
        if (reservation is null)
            return NotFound("Reservation with id " + id + "not found");
        
        var room = Memory.Rooms.FirstOrDefault(r => r.Id == updateReservation.RoomId);
        
        if (room is null)
            return BadRequest("Room with id" + updateReservation.RoomId + "dose not exist");
        
        if (!room.IsActive)
            return BadRequest("Inactive room");

        bool conflict = Memory.Reservations.Any(r =>
            r.Id != id &&
            r.RoomId == updateReservation.RoomId &&
            r.Date == updateReservation.Date &&
            updateReservation.Status != "cancelled" &&
            r.Status != "cancelled" &&
            r.StartTime < updateReservation.EndTime &&
            updateReservation.StartTime < r.EndTime
        );

        if (conflict)
            return Conflict("Reservation conflict");
        
        reservation.RoomId = updateReservation.RoomId;
        reservation.OrganizerName = updateReservation.OrganizerName;
        reservation.Topic = updateReservation.Topic;
        reservation.Date = updateReservation.Date;
        reservation.StartTime = updateReservation.StartTime;
        reservation.EndTime = updateReservation.EndTime;
        reservation.Status = updateReservation.Status;

        return Ok(reservation);
    }
    
    [HttpDelete("{id}")]
    public IActionResult DeleteReservation([FromRoute] int id)
    {
        var reservation = Memory.Reservations.FirstOrDefault(r => r.Id == id);

        if (reservation is null)
            return NotFound("Reservation with id" + id + "was not found");

        Memory.Reservations.Remove(reservation);
        return NoContent();
    }

}