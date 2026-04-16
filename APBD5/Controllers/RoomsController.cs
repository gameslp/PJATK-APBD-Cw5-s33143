using APBD5.Data;
using APBD5.DTOs;
using APBD5.Models;
using Microsoft.AspNetCore.Mvc;

namespace APBD5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetRooms(
        [FromQuery] int? minCapacity,
        [FromQuery] bool? hasProjector,
        [FromQuery] bool? activeOnly)
    {
        var result = DataStore.Rooms.AsEnumerable();

        if (minCapacity is not null) result = result.Where(r => r.Capacity >= minCapacity);
        if (hasProjector is not null) result = result.Where(r => r.HasProjector == hasProjector);
        if (activeOnly == true) result = result.Where(r => r.IsActive);

        var dtos = result.Select(MapToDto).ToList();
        return Ok(dtos);
    }
    
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (room is null) return NotFound($"Room with id {id} not found.");

        return Ok(MapToDto(room));
    }
    
    [HttpGet("building/{buildingCode}")]
    public IActionResult GetRoomsByBuilding(string buildingCode)
    {
        var dtos = DataStore.Rooms
            .Where(r => r.BuildingCode.Equals(buildingCode, StringComparison.OrdinalIgnoreCase))
            .Select(MapToDto)
            .ToList();

        return Ok(dtos);
    }
    
    [HttpPost]
    public IActionResult CreateRoom([FromBody] CreateRoomDto dto)
    {
        var room = new Room
        {
            Id           = DataStore.Rooms.Count > 0 ? DataStore.Rooms.Max(r => r.Id) + 1 : 1,
            Name         = dto.Name,
            BuildingCode = dto.BuildingCode,
            Floor        = dto.Floor,
            Capacity     = dto.Capacity,
            HasProjector = dto.HasProjector,
            IsActive     = dto.IsActive
        };

        DataStore.Rooms.Add(room);
        return CreatedAtAction(nameof(GetById), new { id = room.Id }, MapToDto(room));
    }
    
    [HttpPut("{id:int}")]
    public IActionResult UpdateRoom(int id, [FromBody] UpdateRoomDto dto)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (room is null) return NotFound($"Room with id {id} not found.");

        room.Name         = dto.Name;
        room.BuildingCode = dto.BuildingCode;
        room.Floor        = dto.Floor;
        room.Capacity     = dto.Capacity;
        room.HasProjector = dto.HasProjector;
        room.IsActive     = dto.IsActive;

        return Ok(MapToDto(room));
    }
    
    [HttpDelete("{id:int}")]
    public IActionResult DeleteRoom(int id)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (room is null) return NotFound($"Room with id {id} not found.");

        var today = DateOnly.FromDateTime(DateTime.Today);
        var hasFutureReservations = DataStore.Reservations
            .Any(r => r.RoomId == id && r.Date >= today);

        if (hasFutureReservations) return Conflict("Cannot delete room with existing future reservations.");

        DataStore.Rooms.Remove(room);
        return NoContent();
    }

    private static RoomDto MapToDto(Room room) => new()
    {
        Id           = room.Id,
        Name         = room.Name,
        BuildingCode = room.BuildingCode,
        Floor        = room.Floor,
        Capacity     = room.Capacity,
        HasProjector = room.HasProjector,
        IsActive     = room.IsActive
    };
}
