using s32110_APBD_WebAPI.Models;

namespace s32110_APBD_WebAPI.Data;

public class Memory
{
    public static List<Room> Rooms { get; } = new()
    {
        new Room { Id = 1, Name = "Room Warsaw", BuildingCode = "A", Floor = 1, Capacity = 20, HasProjector = true, IsActive = true },
        new Room { Id = 2, Name = "Room Oslo", BuildingCode = "B", Floor = 2, Capacity = 24, HasProjector = true, IsActive = true },
        new Room { Id = 3, Name = "Room Prague", BuildingCode = "A", Floor = 3, Capacity = 12, HasProjector = false, IsActive = true },
        new Room { Id = 4, Name = "Lab 010", BuildingCode = "C", Floor = 0, Capacity = 15, HasProjector = true, IsActive = false },
        new Room { Id = 5, Name = "Lab 002", BuildingCode = "B", Floor = 2, Capacity = 20, HasProjector = false, IsActive = true }
    };

    public static List<Reservation> Reservations { get; } = new()
    {
        new Reservation { Id = 1, RoomId = 1, OrganizerName = "Jan Nowak", Topic = "Programming Consultation", Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(11, 0), Status = "confirmed" },
        new Reservation { Id = 2, RoomId = 2, OrganizerName = "Anna Kowalska", Topic = "HTTP & REST", Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(10, 0), EndTime = new TimeOnly(12, 30), Status = "confirmed" },
        new Reservation { Id = 3, RoomId = 3, OrganizerName = "Piotr Zieliński", Topic = "Web API Introduction", Date = new DateOnly(2026, 5, 11), StartTime = new TimeOnly(13, 0), EndTime = new TimeOnly(14, 0), Status = "planned" },
        new Reservation { Id = 4, RoomId = 5, OrganizerName = "Maria Wiśniewska", Topic = "SQL Workshop", Date = new DateOnly(2026, 5, 12), StartTime = new TimeOnly(8, 30), EndTime = new TimeOnly(10, 0), Status = "cancelled" }
    }; 
}