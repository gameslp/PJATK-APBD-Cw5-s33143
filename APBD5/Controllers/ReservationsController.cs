using APBD5.Data;
using APBD5.DTOs;
using APBD5.Models;
using Microsoft.AspNetCore.Mvc;

namespace APBD5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetReservations(
        [FromQuery] DateOnly? date,
        [FromQuery] ReservationStatus? status,
        [FromQuery] int? roomId)
    {
        var result = DataStore.Reservations.AsEnumerable();

        if (date is not null) result = result.Where(r => r.Date == date);
        if (status is not null) result = result.Where(r => r.Status == status);
        if (roomId is not null) result = result.Where(r => r.RoomId == roomId);

        var dtos = result.Select(MapToDto).ToList();
        return Ok(dtos);
    }
    
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var reservation = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation is null) return NotFound($"Reservation with id {id} not found.");

        return Ok(MapToDto(reservation));
    }
    
    [HttpPost]
    public IActionResult CreateReservation([FromBody] CreateReservationDto dto)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == dto.RoomId);
        if (room is null) return NotFound($"Room with id {dto.RoomId} not found.");

        if (!room.IsActive) return BadRequest($"Room with id {dto.RoomId} is not active.");

        var hasConflict = DataStore.Reservations.Any(r =>
            r.RoomId == dto.RoomId &&
            r.Date == dto.Date &&
            r.Status != ReservationStatus.Cancelled &&
            r.StartTime < dto.EndTime &&
            r.EndTime > dto.StartTime);

        if (hasConflict) return Conflict("The room is already reserved for the selected time slot.");

        var reservation = new Reservation
        {
            Id            = DataStore.Reservations.Count > 0 ? DataStore.Reservations.Max(r => r.Id) + 1 : 1,
            RoomId        = dto.RoomId,
            OrganizerName = dto.OrganizerName,
            Topic         = dto.Topic,
            Date          = dto.Date,
            StartTime     = dto.StartTime,
            EndTime       = dto.EndTime,
            Status        = dto.Status
        };

        DataStore.Reservations.Add(reservation);
        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, MapToDto(reservation));
    }
    
    [HttpPut("{id:int}")]
    public IActionResult UpdateReservation(int id, [FromBody] UpdateReservationDto dto)
    {
        var reservation = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation is null) return NotFound($"Reservation with id {id} not found.");

        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == dto.RoomId);
        if (room is null) return NotFound($"Room with id {dto.RoomId} not found.");

        if (!room.IsActive) return BadRequest($"Room with id {dto.RoomId} is not active.");

        var hasConflict = DataStore.Reservations.Any(r =>
            r.Id != id &&
            r.RoomId == dto.RoomId &&
            r.Date == dto.Date &&
            r.Status != ReservationStatus.Cancelled &&
            r.StartTime < dto.EndTime &&
            r.EndTime > dto.StartTime);

        if (hasConflict) return Conflict("The room is already reserved for the selected time slot.");

        reservation.RoomId        = dto.RoomId;
        reservation.OrganizerName = dto.OrganizerName;
        reservation.Topic         = dto.Topic;
        reservation.Date          = dto.Date;
        reservation.StartTime     = dto.StartTime;
        reservation.EndTime       = dto.EndTime;
        reservation.Status        = dto.Status;

        return Ok(MapToDto(reservation));
    }
    
    [HttpDelete("{id:int}")]
    public IActionResult DeleteReservation(int id)
    {
        var reservation = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation is null) return NotFound($"Reservation with id {id} not found.");

        DataStore.Reservations.Remove(reservation);
        return NoContent();
    }

    private static ReservationDto MapToDto(Reservation r) => new()
    {
        Id            = r.Id,
        RoomId        = r.RoomId,
        OrganizerName = r.OrganizerName,
        Topic         = r.Topic,
        Date          = r.Date,
        StartTime     = r.StartTime,
        EndTime       = r.EndTime,
        Status        = r.Status
    };
}
