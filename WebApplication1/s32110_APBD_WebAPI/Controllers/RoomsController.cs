using Microsoft.AspNetCore.Mvc;
using s32110_APBD_WebAPI.Data;
using s32110_APBD_WebAPI.Models;

namespace s32110_APBD_WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]

public class RoomsController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Room>> GetRooms(
        [FromQuery] int? minCapacity,
        [FromQuery] bool? hasProjector,
        [FromQuery] bool? activeOnly)
    {
        var rooms = Memory.Rooms.AsEnumerable();

        if (minCapacity.HasValue)
            rooms = rooms.Where(r => r.Capacity >= minCapacity.Value);

        if (hasProjector.HasValue)
            rooms = rooms.Where(r => r.HasProjector == hasProjector.Value);

        if (activeOnly == true)
            rooms = rooms.Where(r => r.IsActive);

        return Ok(rooms);
    }
    
    [HttpGet("{id}")]
    public ActionResult<Room> GetById([FromRoute] int id)
    {
        var room = Memory.Rooms.FirstOrDefault(r => r.Id == id);

        if (room is null)
            return NotFound("Room not found");

        return Ok(room);
    }
    
    [HttpGet("building/{buildingCode}")]
    public ActionResult<IEnumerable<Room>> GetByBuilding([FromRoute] string buildingCode)
    {
        var rooms = Memory.Rooms
            .Where(r => r.BuildingCode.Equals(buildingCode, StringComparison.OrdinalIgnoreCase))
            .ToList();
        
        if (!rooms.Any())
        {
            return NotFound("No rooms found for building id " + buildingCode);
        }

        return Ok(rooms);
    }
    
    [HttpPost]
    public ActionResult<Room> CreateNewRoom([FromBody] Room room)
    {
        room.Id = Memory.Rooms.Max(r => r.Id) + 1;
        Memory.Rooms.Add(room);
        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateRoom([FromRoute] int id, [FromBody] Room updatedRoom)
    {
        var room = Memory.Rooms.FirstOrDefault(r => r.Id == id);

        if (room is null)
            return NotFound();

        room.Name = updatedRoom.Name;
        room.BuildingCode = updatedRoom.BuildingCode;
        room.Floor = updatedRoom.Floor;
        room.Capacity = updatedRoom.Capacity;
        room.HasProjector = updatedRoom.HasProjector;
        room.IsActive = updatedRoom.IsActive;

        return Ok(room);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteRoom([FromRoute] int id)
    {
        var room = Memory.Rooms.FirstOrDefault(r => r.Id == id);

        if (room is null)
            return NotFound();

        var hasReservations = Memory.Reservations.Any(r => r.RoomId == id);

        if (hasReservations)
            return Conflict("Cannot delete - this room has related reservations");

        Memory.Rooms.Remove(room);

        return NoContent();
    }
    
}