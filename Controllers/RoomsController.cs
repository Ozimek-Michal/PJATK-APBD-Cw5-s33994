using Microsoft.AspNetCore.Mvc;
using train.Models;
using train.Data;

namespace train.Controllers;

[ApiController]
[Route("api/[controller]")]

public class RoomsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll([FromQuery] int? minCapacity, [FromQuery] bool? hasProjector, [FromQuery] bool? activeOnly)
    {
        var query = MockDB.Rooms.AsQueryable();

        if (minCapacity.HasValue) query = query.Where(r => r.Capacity >= minCapacity);
        if (hasProjector.HasValue) query = query.Where(r => r.HasProjector == hasProjector);
        if (activeOnly.HasValue && activeOnly.Value) query = query.Where(r => r.IsActive);

        return Ok(query.ToList());
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var room = MockDB.Rooms.FirstOrDefault(x => x.Id == id);
        
        if (room is null)
        {
            return NotFound($"Sala o id: {id} nie istnieje");
        }
        
        return Ok(room);
    }

    [HttpGet("building/{buildingCode}")]
    public IActionResult GetByBuildingCode(string buildingCode)
    {
        var rooms = MockDB.Rooms.Where(r => r.BuildingCode.ToLower() == buildingCode.ToLower());
        return Ok(rooms.ToList());
    }

    [HttpPost]
    public IActionResult Post([FromBody] Room room)
    {
        room.Id = MockDB.Rooms.Any() ? MockDB.Rooms.Max(e => e.Id) + 1 : 1;
        MockDB.Rooms.Add(room);
        
        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] Room updatedRoom)
    {
        var room = MockDB.Rooms.FirstOrDefault(x => x.Id == id);
        
        if (room is null)
        {
            return NotFound($"Sala o id {id} nie istnieje");
        }

        room.Name = updatedRoom.Name;
        room.BuildingCode = updatedRoom.BuildingCode;
        room.Floor = updatedRoom.Floor;
        room.Capacity = updatedRoom.Capacity;
        room.HasProjector = updatedRoom.HasProjector;
        room.IsActive = updatedRoom.IsActive;

        return Ok(room);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var room = MockDB.Rooms.FirstOrDefault(x => x.Id == id);
        
        if (room is null)
        {
            return NotFound($"Sala o id {id} nie istnieje");
        }

        bool hasReservations = MockDB.Reservations.Any(r => r.RoomId == id);
        if (hasReservations)
        {
            return Conflict($"Sala o id  {id} posiada rezerwacje i nie może zostać usunięta");
        }

        MockDB.Rooms.Remove(room);
        return NoContent();
    }
    
    
}