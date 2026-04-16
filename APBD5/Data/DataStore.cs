using APBD5.Models;

namespace APBD5.Data;

public static class DataStore
{
    public static List<Room> Rooms { get; } = new()
    {
        new Room { Id = 1, Name = "Aula A", BuildingCode = "A", Floor = 0, Capacity = 100, HasProjector = true,  IsActive = true  },
        new Room { Id = 2, Name = "Sala B201", BuildingCode = "B", Floor = 2, Capacity = 30,  HasProjector = true,  IsActive = true  },
        new Room { Id = 3, Name = "Sala A359", BuildingCode = "A", Floor = 3, Capacity = 20,  HasProjector = false, IsActive = true  },
        new Room { Id = 4, Name = "Sala H100", BuildingCode = "H", Floor = 1, Capacity = 15,  HasProjector = true,  IsActive = false },
        new Room { Id = 5, Name = "Sala D200", BuildingCode = "D", Floor = 2, Capacity = 50, HasProjector = true, IsActive = true },
    };

    public static List<Reservation> Reservations { get; } = new()
    {
        new Reservation
        {
            Id = 1, RoomId = 1, OrganizerName = "Józef Jakobs", Topic = "Mi Bombo",
            Date = new DateOnly(2026, 5, 5),  StartTime = new TimeOnly(9, 0),  EndTime = new TimeOnly(11, 0),
            Status = ReservationStatus.Confirmed
        },
        new Reservation
        {
            Id = 2, RoomId = 2, OrganizerName = "Al Paczino", Topic = "Warsztaty z C#",
            Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(13, 0), EndTime = new TimeOnly(15, 0),
            Status = ReservationStatus.Planned
        },
        new Reservation
        {
            Id = 3, RoomId = 2, OrganizerName = "Jarosław Psikuta", Topic = "Fryzjer",
            Date = new DateOnly(2026, 5, 12), StartTime = new TimeOnly(10, 0), EndTime = new TimeOnly(11, 30),
            Status = ReservationStatus.Planned
        },
        new Reservation
        {
            Id = 4, RoomId = 3, OrganizerName = "Piotr Pedros", Topic = "PPY",
            Date = new DateOnly(2026, 5, 8),  StartTime = new TimeOnly(8, 0),  EndTime = new TimeOnly(9, 0),
            Status = ReservationStatus.Confirmed
        },
        new Reservation
        {
            Id = 5, RoomId = 1, OrganizerName = "Anna Wesołowska", Topic = "Bungee",
            Date = new DateOnly(2026, 6, 1),  StartTime = new TimeOnly(14, 0), EndTime = new TimeOnly(16, 0),
            Status = ReservationStatus.Planned
        },
    };
}